namespace MusicPlayer.Core;

/// <summary>
/// 播放状态枚举
/// </summary>
public enum PlaybackState
{
    /// <summary>空闲，未加载或已释放</summary>
    Idle,

    /// <summary>正在播放</summary>
    Playing,

    /// <summary>已暂停</summary>
    Paused,

    /// <summary>已停止</summary>
    Stopped
}
