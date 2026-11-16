using VideoDownloader.Core.Models;
using VideoDownloader.Infrastructure.Download;

namespace VideoDownloader.Infrastructure.Tests;

public class LibraryIdleCleanupPlannerTests
{
    [Fact]
    public void SelectInvalid_IncludesFailedAndMissingCompletedFiles()
    {
        var root = Path.Combine(Path.GetTempPath(), "vd-idle-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var alivePath = Path.Combine(root, "alive.mp4");
            File.WriteAllText(alivePath, "x");

            var failed = Job("fail", DownloadStatus.Failed, Path.Combine(root, "gone.mp4"));
            var missing = Job("miss", DownloadStatus.Completed, Path.Combine(root, "missing.mp4"));
            var alive = Job("ok", DownloadStatus.Completed, alivePath);
            var pending = Job("pend", DownloadStatus.Pending, Path.Combine(root, "p.mp4"));

            var ids = LibraryIdleCleanupPlanner.SelectInvalidJobIds([failed, missing, alive, pending]);

            Assert.Contains(failed.Id, ids);
            Assert.Contains(missing.Id, ids);
            Assert.DoesNotContain(alive.Id, ids);
            Assert.DoesNotContain(pending.Id, ids);
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { /* best effort */ }
        }
    }

    [Fact]
    public void SelectDuplicates_KeepsNewestByFileNameAndPageUrl()
    {
        var root = Path.Combine(Path.GetTempPath(), "vd-idle-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var olderName = Path.Combine(root, "same.mp4");
            var newerName = Path.Combine(root, "other.mp4");
            var newestUrl = Path.Combine(root, "third.mp4");
            File.WriteAllText(olderName, "a");
            File.WriteAllText(newerName, "b");
            File.WriteAllText(newestUrl, "c");

            var pageA = new Uri("https://www.example.com/video/1");
            var pageB = new Uri("https://www.example.com/video/2");
            var t0 = DateTimeOffset.UtcNow.AddHours(-3);
            var t1 = DateTimeOffset.UtcNow.AddHours(-2);
            var t2 = DateTimeOffset.UtcNow.AddHours(-1);

            // Same file name as olderName's DisplayName/path stem group via identical file name key.
            var older = Job("same", DownloadStatus.Completed, olderName, pageA, t0);
            // Different file name, same page URL as older → newer by page URL wins over older.
            var mid = Job("other", DownloadStatus.Completed, newerName, pageA, t1);
            // Same page URL as mid, newest → keep; mid removed.
            var newest = Job("third", DownloadStatus.Completed, newestUrl, pageA, t2);
            var unique = Job("unique", DownloadStatus.Completed, Path.Combine(root, "unique.mp4"), pageB, t2);
            File.WriteAllText(unique.TargetPath, "d");

            // Also a true same-filename pair:
            var nameDupOldPath = Path.Combine(root, "dup", "clip.mp4");
            var nameDupNewPath = Path.Combine(root, "dup2", "clip.mp4");
            Directory.CreateDirectory(Path.GetDirectoryName(nameDupOldPath)!);
            Directory.CreateDirectory(Path.GetDirectoryName(nameDupNewPath)!);
            File.WriteAllText(nameDupOldPath, "e");
            File.WriteAllText(nameDupNewPath, "f");
            var nameDupOld = Job("clip", DownloadStatus.Completed, nameDupOldPath, new Uri("https://a.test/x"), t0);
            var nameDupNew = Job("clip", DownloadStatus.Completed, nameDupNewPath, new Uri("https://a.test/y"), t2);

            var remove = LibraryIdleCleanupPlanner.SelectDuplicateJobIdsToRemove(
                [older, mid, newest, unique, nameDupOld, nameDupNew]);

            Assert.Contains(older.Id, remove);
            Assert.Contains(mid.Id, remove);
            Assert.DoesNotContain(newest.Id, remove);
            Assert.DoesNotContain(unique.Id, remove);
            Assert.Contains(nameDupOld.Id, remove);
            Assert.DoesNotContain(nameDupNew.Id, remove);
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { /* best effort */ }
        }
    }

    private static DownloadJob Job(
        string name,
        DownloadStatus status,
        string path,
        Uri? pageUrl = null,
        DateTimeOffset? completedAt = null)
    {
        var now = completedAt ?? DateTimeOffset.UtcNow;
        return new DownloadJob
        {
            Id = Guid.NewGuid(),
            DisplayName = name,
            TargetPath = path,
            PageUrl = pageUrl,
            Status = status,
            CreatedAt = now,
            UpdatedAt = now,
            CompletedAt = status == DownloadStatus.Completed ? now : null,
            Variant = MediaVariant.FromCombinedTrack(
                "v1",
                new Uri("https://cdn.example/v.mp4"),
                RequestContext.CreateEmpty(),
                container: "mp4",
                contentLength: 1000)
        };
    }
}
