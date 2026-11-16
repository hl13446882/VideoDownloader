using Microsoft.Extensions.Logging;
using VideoDownloader.Core.Contracts;
using VideoDownloader.Core.Models;

namespace VideoDownloader.Infrastructure.Download;

/// <summary>
/// Silent maintenance: after the download engine stays quiet for one hour, remove
/// failed / missing-file records and older duplicate library documents.
/// </summary>
public sealed class LibraryIdleCleanupService : IAsyncDisposable
{
    internal static readonly TimeSpan IdleThreshold = TimeSpan.FromHours(1);
    private static readonly TimeSpan StartupDelay = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan PollInterval = TimeSpan.FromMinutes(5);

    private readonly IDownloadEngine _engine;
    private readonly ILogger<LibraryIdleCleanupService> _logger;
    private readonly CancellationTokenSource _lifetimeCts = new();
    private readonly TimeSpan _idleThreshold;
    private Task? _loopTask;
    private int _started;
    private DateTimeOffset? _quietSinceUtc;
    private bool _cleanedThisIdlePeriod;

    public LibraryIdleCleanupService(
        IDownloadEngine engine,
        ILogger<LibraryIdleCleanupService> logger)
        : this(engine, logger, IdleThreshold)
    {
    }

    internal LibraryIdleCleanupService(
        IDownloadEngine engine,
        ILogger<LibraryIdleCleanupService> logger,
        TimeSpan idleThreshold)
    {
        _engine = engine;
        _logger = logger;
        _idleThreshold = idleThreshold;
    }

    public void Start()
    {
        if (Interlocked.Exchange(ref _started, 1) != 0)
            return;
        _loopTask = Task.Run(() => RunAsync(_lifetimeCts.Token));
        _logger.LogInformation(
            "Library idle cleanup started (threshold={Hours}h)",
            _idleThreshold.TotalHours);
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(StartupDelay, cancellationToken).ConfigureAwait(false);
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    TickQuietState();
                    if (ShouldRunCleanup())
                    {
                        var removed = await RunSilentCleanupAsync(cancellationToken).ConfigureAwait(false);
                        _cleanedThisIdlePeriod = true;
                        if (removed > 0)
                            _logger.LogInformation("Silent library cleanup removed {Count} document(s)", removed);
                        else
                            _logger.LogDebug("Silent library cleanup found nothing to remove");
                    }
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Silent library cleanup tick failed");
                }

                await Task.Delay(PollInterval, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Library idle cleanup loop failed");
        }
    }

    private void TickQuietState()
    {
        if (HasInFlightWork())
        {
            _quietSinceUtc = null;
            _cleanedThisIdlePeriod = false;
            return;
        }

        _quietSinceUtc ??= DateTimeOffset.UtcNow;
    }

    private bool ShouldRunCleanup() =>
        !_cleanedThisIdlePeriod &&
        _quietSinceUtc is { } since &&
        DateTimeOffset.UtcNow - since >= _idleThreshold;

    private bool HasInFlightWork() =>
        _engine.GetActiveJobs().Any(j => j.Status is
            DownloadStatus.Pending or
            DownloadStatus.Preparing or
            DownloadStatus.Downloading or
            DownloadStatus.Muxing or
            DownloadStatus.Paused);

    /// <summary>Runs one silent cleanup pass. Returns how many records were removed.</summary>
    internal async Task<int> RunSilentCleanupAsync(CancellationToken cancellationToken)
    {
        var jobs = _engine.GetActiveJobs();
        var invalid = LibraryIdleCleanupPlanner.SelectInvalidJobIds(jobs);
        var removed = 0;

        foreach (var id in invalid)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await _engine.RemoveAsync(id, deleteFile: false, cancellationToken).ConfigureAwait(false);
            removed++;
        }

        // Re-read after invalid removals so duplicate selection ignores those rows.
        jobs = _engine.GetActiveJobs();
        var duplicates = LibraryIdleCleanupPlanner.SelectDuplicateJobIdsToRemove(jobs);
        foreach (var id in duplicates)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await _engine.RemoveAsync(id, deleteFile: true, cancellationToken).ConfigureAwait(false);
            removed++;
        }

        return removed;
    }

    public async ValueTask DisposeAsync()
    {
        _lifetimeCts.Cancel();
        if (_loopTask is not null)
        {
            try { await _loopTask.ConfigureAwait(false); }
            catch { /* shutting down */ }
        }

        _lifetimeCts.Dispose();
    }
}
