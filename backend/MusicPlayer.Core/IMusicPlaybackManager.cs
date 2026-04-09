namespace MusicPlayer.Core;

/// <summary>
/// 音乐播放管理器接口，便于测试与扩展
/// </summary>
public interface IMusicPlaybackManager : IDisposable
{
    /// <summary>当前播放状态</summary>
    PlaybackState State { get; }

    /// <summary>当前曲目路径，未加载时为 null</summary>
    string? CurrentFilePath { get; }

    /// <summary>当前播放位置</summary>
    TimeSpan CurrentPosition { get; }

    /// <summary>当前曲目总时长</summary>
    TimeSpan TotalDuration { get; }

    /// <summary>音量，范围 0.0～1.0</summary>
    float Volume { get; set; }

    /// <summary>加载并准备播放指定音频文件</summary>
    /// <param name="filePath">音频文件路径（支持 WAV、MP3 等）</param>
    void Load(string filePath);

    /// <summary>开始或恢复播放</summary>
    void Play();

    /// <summary>暂停播放</summary>
    void Pause();

    /// <summary>停止播放</summary>
    void Stop();

    /// <summary>跳转到指定位置</summary>
    /// <param name="position">目标位置</param>
    void Seek(TimeSpan position);

    /// <summary>播放状态变化时触发</summary>
    event EventHandler<PlaybackState>? StateChanged;

    /// <summary>播放自然结束时触发</summary>
    event EventHandler? PlaybackCompleted;

    /// <summary>播放出错时触发（如设备断开等）</summary>
    event EventHandler<Exception>? ErrorOccurred;
}
