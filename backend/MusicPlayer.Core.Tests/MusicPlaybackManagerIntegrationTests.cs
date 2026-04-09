using FluentAssertions;
using MusicPlayer.Core;
using MusicPlayer.Core.Tests.TestFixture;
using Xunit;

namespace MusicPlayer.Core.Tests;

/// <summary>
/// 集成测试：使用真实 WAV 文件验证加载、进度、 Seek 等。
/// 需要 Windows 音频 API (winmm.dll)，在非 Windows 环境跳过。
/// </summary>
[Trait("Category", "RequiresWindowsAudio")]
public sealed class MusicPlaybackManagerIntegrationTests
{
    [Fact]
    [Trait("Category", "RequiresWindowsAudio")]
    public void Load_WithRealWav_SetsCurrentFilePathAndTotalDuration()
    {
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager();
            manager.Load(path);

            manager.CurrentFilePath.Should().Be(path);
            manager.TotalDuration.Should().BeGreaterThan(TimeSpan.Zero);
            manager.CurrentPosition.Should().Be(TimeSpan.Zero);
            manager.State.Should().Be(PlaybackState.Stopped);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Seek_AfterLoad_UpdatesCurrentPosition()
    {
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager();
            manager.Load(path);
            var total = manager.TotalDuration;
            var target = TimeSpan.FromMilliseconds(
                Math.Min(100, total.TotalMilliseconds * 0.5));

            manager.Seek(target);

            manager.CurrentPosition.Should().BeCloseTo(target, TimeSpan.FromMilliseconds(50));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Seek_ToZero_ResetsPosition()
    {
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager();
            manager.Load(path);
            manager.Seek(TimeSpan.FromMilliseconds(100));
            manager.Seek(TimeSpan.Zero);

            manager.CurrentPosition.Should().Be(TimeSpan.Zero);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Seek_BeyondTotalDuration_ClampedToEnd()
    {
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager();
            manager.Load(path);
            var total = manager.TotalDuration;

            manager.Seek(total + TimeSpan.FromSeconds(10));

            manager.CurrentPosition.Should().Be(total);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Seek_Negative_ClampedToZero()
    {
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager();
            manager.Load(path);
            manager.Seek(TimeSpan.FromMilliseconds(50));
            manager.Seek(TimeSpan.FromSeconds(-1));

            manager.CurrentPosition.Should().Be(TimeSpan.Zero);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_NewFile_ReplacesPrevious()
    {
        var path1 = WavFileFixture.CreateTemporaryWav();
        var path2 = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager();
            manager.Load(path1);
            manager.CurrentFilePath.Should().Be(path1);

            manager.Load(path2);
            manager.CurrentFilePath.Should().Be(path2);
        }
        finally
        {
            File.Delete(path1);
            File.Delete(path2);
        }
    }

    [Fact]
    public void Volume_AfterLoad_AppliesToPlayback()
    {
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager();
            manager.Load(path);
            manager.Volume = 0.5f;
            manager.Volume.Should().Be(0.5f);
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>
    /// 需要音频输出设备。在无设备的 CI 上可能失败，可跳过或仅在本地运行。
    /// </summary>
    [Fact]
    [Trait("Category", "RequiresAudioDevice")]
    public void Play_ThenStop_StateTransitionsCorrectly()
    {
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager();
            manager.Load(path);
            manager.Play();
            manager.State.Should().Be(PlaybackState.Playing);

            manager.Stop();
            manager.State.Should().Be(PlaybackState.Stopped);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
