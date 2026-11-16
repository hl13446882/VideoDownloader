using VideoDownloader.Core.Models;

namespace VideoDownloader.Infrastructure.Download;

/// <summary>
/// Pure selection of library jobs to drop during silent idle cleanup.
/// Keeps the newest document when file name or page URL collides.
/// </summary>
internal static class LibraryIdleCleanupPlanner
{
    public static IReadOnlyList<Guid> SelectInvalidJobIds(IEnumerable<DownloadJob> jobs)
    {
        var ids = new List<Guid>();
        foreach (var job in jobs)
        {
            if (job.Status == DownloadStatus.Failed)
            {
                ids.Add(job.Id);
                continue;
            }

            if (job.Status != DownloadStatus.Completed)
                continue;

            if (string.IsNullOrWhiteSpace(job.TargetPath) || !File.Exists(job.TargetPath))
                ids.Add(job.Id);
        }

        return ids;
    }

    /// <summary>
    /// Among completed jobs that still have a file, drop older duplicates that share
    /// the same file name or the same reference page URL. Newest (CompletedAt/UpdatedAt) wins.
    /// </summary>
    public static IReadOnlyList<Guid> SelectDuplicateJobIdsToRemove(IEnumerable<DownloadJob> jobs)
    {
        var candidates = jobs
            .Where(j => j.Status == DownloadStatus.Completed &&
                        !string.IsNullOrWhiteSpace(j.TargetPath) &&
                        File.Exists(j.TargetPath))
            .OrderByDescending(j => j.CompletedAt ?? j.UpdatedAt)
            .ThenByDescending(j => j.UpdatedAt)
            .ToArray();

        var keptFileNames = new HashSet<string>(StringComparer.Ordinal);
        var keptPageUrls = new HashSet<string>(StringComparer.Ordinal);
        var remove = new List<Guid>();

        foreach (var job in candidates)
        {
            var fileKey = LibraryDocumentMatcher.FileNameKey(job);
            var pageKey = LibraryDocumentMatcher.PageUrlKey(job);

            var fileConflict = fileKey is not null && keptFileNames.Contains(fileKey);
            var pageConflict = pageKey is not null && keptPageUrls.Contains(pageKey);
            if (fileConflict || pageConflict)
            {
                remove.Add(job.Id);
                continue;
            }

            if (fileKey is not null)
                keptFileNames.Add(fileKey);
            if (pageKey is not null)
                keptPageUrls.Add(pageKey);
        }

        return remove;
    }
}
