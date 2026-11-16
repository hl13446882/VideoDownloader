using VideoDownloader.Core.Models;
using VideoDownloader.Infrastructure.Detection;

namespace VideoDownloader.Infrastructure.Download;

/// <summary>
/// Library identity checks used before enqueue and during idle cleanup:
/// same file name, or same reference (page) URL.
/// </summary>
internal static class LibraryDocumentMatcher
{
    public static bool SamePageUrl(Uri? left, Uri? right)
    {
        if (left is null || right is null)
            return false;

        return string.Equals(
            MediaUrlNormalizer.Normalize(left),
            MediaUrlNormalizer.Normalize(right),
            StringComparison.OrdinalIgnoreCase);
    }

    public static bool SameFileName(DownloadJob job, string stem, string extension)
    {
        if (string.IsNullOrWhiteSpace(stem))
            return false;

        var expectedName = stem + (extension ?? string.Empty);
        if (string.Equals(job.DisplayName, stem, StringComparison.OrdinalIgnoreCase))
            return true;

        var jobName = ResolveFileName(job);
        if (string.IsNullOrWhiteSpace(jobName))
            return false;

        if (string.Equals(jobName, expectedName, StringComparison.OrdinalIgnoreCase))
            return true;

        return string.Equals(
            Path.GetFileNameWithoutExtension(jobName),
            stem,
            StringComparison.OrdinalIgnoreCase);
    }

    public static string? FileNameKey(DownloadJob job)
    {
        var name = ResolveFileName(job);
        return string.IsNullOrWhiteSpace(name) ? null : name.ToLowerInvariant();
    }

    public static string? PageUrlKey(DownloadJob job)
    {
        if (job.PageUrl is null)
            return null;
        return MediaUrlNormalizer.Normalize(job.PageUrl).ToLowerInvariant();
    }

    private static string? ResolveFileName(DownloadJob job)
    {
        if (!string.IsNullOrWhiteSpace(job.OriginalFilename))
            return Path.GetFileName(job.OriginalFilename);

        if (!string.IsNullOrWhiteSpace(job.TargetPath))
            return Path.GetFileName(job.TargetPath);

        return string.IsNullOrWhiteSpace(job.DisplayName) ? null : job.DisplayName;
    }
}
