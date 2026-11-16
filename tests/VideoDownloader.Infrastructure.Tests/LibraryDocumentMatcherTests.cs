using VideoDownloader.Core.Models;
using VideoDownloader.Infrastructure.Download;

namespace VideoDownloader.Infrastructure.Tests;

public class LibraryDocumentMatcherTests
{
    [Fact]
    public void SamePageUrl_IgnoresFragmentAndVolatileQuery()
    {
        var a = new Uri("https://www.douyin.com/video/123?foo=1#frag");
        var b = new Uri("https://www.douyin.com/video/123?foo=1&x-expires=9");

        Assert.True(LibraryDocumentMatcher.SamePageUrl(a, b));
    }

    [Fact]
    public void SamePageUrl_DifferentPaths_DoNotMatch()
    {
        var a = new Uri("https://www.douyin.com/video/123");
        var b = new Uri("https://www.douyin.com/video/456");

        Assert.False(LibraryDocumentMatcher.SamePageUrl(a, b));
    }

    [Fact]
    public void SameFileName_MatchesStemOrFullName()
    {
        var job = new DownloadJob
        {
            Id = Guid.NewGuid(),
            DisplayName = "标题_3分_1080P_10MB",
            TargetPath = @"D:\videos\标题_3分_1080P_10MB.mp4",
            Status = DownloadStatus.Completed,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
            Variant = MediaVariant.FromCombinedTrack(
                "v1",
                new Uri("https://cdn.example/v.mp4"),
                RequestContext.CreateEmpty(),
                container: "mp4")
        };

        Assert.True(LibraryDocumentMatcher.SameFileName(job, "标题_3分_1080P_10MB", ".mp4"));
        Assert.False(LibraryDocumentMatcher.SameFileName(job, "其他标题", ".mp4"));
    }
}
