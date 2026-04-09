using FluentAssertions;
using Microsoft.Extensions.Logging;
using MusicPlayer.Core;
using MusicPlayer.Core.Tests.TestFixture;
using NSubstitute;
using Xunit;

namespace MusicPlayer.Core.Tests;

public sealed class MusicPlaybackManagerTests
{
    private readonly ILogger<MusicPlaybackManager> _logger =
        TestLoggerFactory.CreateNullLogger<MusicPlaybackManager>();

    [Fact]
    public void Constructor_WithLogger_AcceptsNonNullLogger()
    {
        var logger = Substitute.For<ILogger<MusicPlaybackManager>>();
        using var manager = new MusicPlaybackManager(logger);
        manager.State.Should().Be(PlaybackState.Idle);
    }

    [Fact]
    public void Constructor_WithNullLogger_ThrowsArgumentNullException()
    {
        var act = () => new MusicPlaybackManager(null!);
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("logger");
    }

    [Fact]
    public void Parameterless_Constructor_Succeeds()
    {
        using var manager = new MusicPlaybackManager();
        manager.State.Should().Be(PlaybackState.Idle);
    }

    [Fact]
    public void Load_WithNullPath_ThrowsArgumentException()
    {
        using var manager = new MusicPlaybackManager(_logger);
        var act = () => manager.Load(null!);
        act.Should().Throw<ArgumentException>()
            .WithParameterName("filePath")
            .WithMessage("*文件路径不能为空*");
    }

    [Fact]
    public void Load_WithEmptyPath_ThrowsArgumentException()
    {
        using var manager = new MusicPlaybackManager(_logger);
        var act = () => manager.Load("");
        act.Should().Throw<ArgumentException>()
            .WithParameterName("filePath");
    }

    [Fact]
    public void Load_WithWhitespacePath_ThrowsArgumentException()
    {
        using var manager = new MusicPlaybackManager(_logger);
        var act = () => manager.Load("   ");
        act.Should().Throw<ArgumentException>()
            .WithParameterName("filePath");
    }

    [Fact]
    public void Load_WithNonExistentFile_ThrowsFileNotFoundException()
    {
        using var manager = new MusicPlaybackManager(_logger);
        var path = Path.Combine(Path.GetTempPath(), $"nonexistent.{Guid.NewGuid():N}.mp3");
        var act = () => manager.Load(path);
        act.Should().Throw<FileNotFoundException>()
            .WithMessage("*找不到音频文件*");
    }

    [Fact]
    public void Play_WithoutLoad_ThrowsInvalidOperationException()
    {
        using var manager = new MusicPlaybackManager(_logger);
        var act = () => manager.Play();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*请先调用 Load*");
    }

    [Fact]
    public void Dispose_ThenLoad_ThrowsObjectDisposedException()
    {
        var manager = new MusicPlaybackManager(_logger);
        manager.Dispose();
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            var act = () => manager.Load(path);
            act.Should().Throw<ObjectDisposedException>();
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Dispose_ThenPlay_ThrowsObjectDisposedException()
    {
        var manager = new MusicPlaybackManager(_logger);
        manager.Dispose();
        var act = () => manager.Play();
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void Dispose_ThenPause_ThrowsObjectDisposedException()
    {
        var manager = new MusicPlaybackManager(_logger);
        manager.Dispose();
        var act = () => manager.Pause();
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void Dispose_ThenStop_ThrowsObjectDisposedException()
    {
        var manager = new MusicPlaybackManager(_logger);
        manager.Dispose();
        var act = () => manager.Stop();
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void Dispose_ThenSeek_ThrowsObjectDisposedException()
    {
        var manager = new MusicPlaybackManager(_logger);
        manager.Dispose();
        var act = () => manager.Seek(TimeSpan.Zero);
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void Volume_Default_IsOne()
    {
        using var manager = new MusicPlaybackManager(_logger);
        manager.Volume.Should().Be(1.0f);
    }

    [Theory]
    [InlineData(0.0f)]
    [InlineData(0.5f)]
    [InlineData(1.0f)]
    public void Volume_SetValidValue_ReflectedInGetter(float value)
    {
        using var manager = new MusicPlaybackManager(_logger);
        manager.Volume = value;
        manager.Volume.Should().Be(value);
    }

    [Fact]
    public void Volume_SetBelowZero_ClampedToZero()
    {
        using var manager = new MusicPlaybackManager(_logger);
        manager.Volume = -0.5f;
        manager.Volume.Should().Be(0.0f);
    }

    [Fact]
    public void Volume_SetAboveOne_ClampedToOne()
    {
        using var manager = new MusicPlaybackManager(_logger);
        manager.Volume = 1.5f;
        manager.Volume.Should().Be(1.0f);
    }

    [Fact]
    public void CurrentPosition_WithoutLoad_IsZero()
    {
        using var manager = new MusicPlaybackManager(_logger);
        manager.CurrentPosition.Should().Be(TimeSpan.Zero);
    }

    [Fact]
    public void TotalDuration_WithoutLoad_IsZero()
    {
        using var manager = new MusicPlaybackManager(_logger);
        manager.TotalDuration.Should().Be(TimeSpan.Zero);
    }

    [Fact]
    public void CurrentFilePath_WithoutLoad_IsNull()
    {
        using var manager = new MusicPlaybackManager(_logger);
        manager.CurrentFilePath.Should().BeNull();
    }

    [Fact]
    public void Pause_WithoutLoad_DoesNotThrow()
    {
        using var manager = new MusicPlaybackManager(_logger);
        var act = () => manager.Pause();
        act.Should().NotThrow();
    }

    [Fact]
    public void Stop_WithoutLoad_DoesNotThrow()
    {
        using var manager = new MusicPlaybackManager(_logger);
        var act = () => manager.Stop();
        act.Should().NotThrow();
    }

    [Fact]
    public void Seek_WithoutLoad_DoesNotThrow()
    {
        using var manager = new MusicPlaybackManager(_logger);
        var act = () => manager.Seek(TimeSpan.FromSeconds(5));
        act.Should().NotThrow();
    }

    [Fact]
    public void Dispose_CanBeCalledMultipleTimes_DoesNotThrow()
    {
        var manager = new MusicPlaybackManager(_logger);
        var act = () =>
        {
            manager.Dispose();
            manager.Dispose();
        };
        act.Should().NotThrow();
    }

    [Fact]
    [Trait("Category", "RequiresWindowsAudio")]
    public void StateChanged_IsRaised_OnLoad()
    {
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager(_logger);
            var states = new List<PlaybackState>();
            manager.StateChanged += (_, s) => states.Add(s);

            manager.Load(path);

            states.Should().Contain(PlaybackState.Stopped);
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>
    /// 调用 Play/Pause，需要音频输出设备。CI 可用 --filter "Category!=RequiresAudioDevice" 排除。
    /// </summary>
    [Fact]
    [Trait("Category", "RequiresAudioDevice")]
    public void StateChanged_IsRaised_WhenStateChanges()
    {
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager(_logger);
            var states = new List<PlaybackState>();
            manager.StateChanged += (_, s) => states.Add(s);

            manager.Load(path);
            states.Should().Contain(PlaybackState.Stopped);

            manager.Play();
            states.Should().Contain(PlaybackState.Playing);

            manager.Pause();
            states.Should().Contain(PlaybackState.Paused);

            manager.Play();
            manager.Stop();
            states.Should().Contain(PlaybackState.Stopped);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    [Trait("Category", "RequiresWindowsAudio")]
    public void Load_LogsViaLogger()
    {
        var logger = new CollectingLogger<MusicPlaybackManager>();
        var path = WavFileFixture.CreateTemporaryWav();
        try
        {
            using var manager = new MusicPlaybackManager(logger);
            manager.Load(path);
            logger.HasLevel(LogLevel.Information).Should().BeTrue();
            logger.HasMessageContaining("加载").Should().BeTrue();
        }
        finally
        {
            File.Delete(path);
        }
    }
}
