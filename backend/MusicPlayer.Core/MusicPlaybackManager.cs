using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace MusicPlayer.Core;

/// <summary>
/// 基于 NAudio 的音乐播放管理器，适用于后端/服务端场景。
/// 使用 WaveOutEvent，可在控制台、Windows 服务等环境中使用。
/// </summary>
public sealed class MusicPlaybackManager : IMusicPlaybackManager
{
    private readonly ILogger<MusicPlaybackManager> _logger;
    private WaveOutEvent? _waveOut;
    private AudioFileReader? _audioReader;
    private VolumeSampleProvider? _volumeProvider;
    private PlaybackState _state = PlaybackState.Idle;
    private string? _currentFilePath;
    private float _volume = 1.0f;
    private bool _disposed;
    private bool _userRequestedStop;

    /// <summary>
    /// 使用空日志创建实例（无日志输出）。仅建议在简单场景使用。
    /// </summary>
    public MusicPlaybackManager()
        : this(NullLogger<MusicPlaybackManager>.Instance)
    {
    }

    /// <summary>
    /// 使用指定的 <see cref="ILogger{MusicPlaybackManager}"/> 创建实例。
    /// </summary>
    /// <param name="logger">日志记录器，通常通过依赖注入传入</param>
    public MusicPlaybackManager(ILogger<MusicPlaybackManager> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    /// <inheritdoc />
    public PlaybackState State
    {
        get => _state;
        private set
        {
            if (_state == value) return;
            var previous = _state;
            _state = value;
            _logger.LogDebug("播放状态变更: {Previous} -> {Current}", previous, value);
            StateChanged?.Invoke(this, value);
        }
    }

    /// <inheritdoc />
    public string? CurrentFilePath => _currentFilePath;

    /// <inheritdoc />
    public TimeSpan CurrentPosition =>
        _audioReader?.CurrentTime ?? TimeSpan.Zero;

    /// <inheritdoc />
    public TimeSpan TotalDuration =>
        _audioReader?.TotalTime ?? TimeSpan.Zero;

    /// <inheritdoc />
    public float Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0f, 1f);
            if (_volumeProvider != null)
                _volumeProvider.Volume = _volume;
        }
    }

    /// <inheritdoc />
    public event EventHandler<PlaybackState>? StateChanged;

    /// <inheritdoc />
    public event EventHandler? PlaybackCompleted;

    /// <inheritdoc />
    public event EventHandler<Exception>? ErrorOccurred;

    /// <inheritdoc />
    public void Load(string filePath)
    {
        ThrowIfDisposed();

        if (string.IsNullOrWhiteSpace(filePath))
        {
            _logger.LogWarning("Load 失败: 文件路径为空");
            throw new ArgumentException("文件路径不能为空。", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("Load 失败: 文件不存在 [{Path}]", filePath);
            throw new FileNotFoundException("找不到音频文件。", filePath);
        }

        _logger.LogInformation("正在加载音频: {Path}", filePath);
        StopAndCleanup();

        try
        {
            _audioReader = new AudioFileReader(filePath);
            _volumeProvider = new VolumeSampleProvider(_audioReader.ToSampleProvider())
            {
                Volume = _volume
            };

            _waveOut = new WaveOutEvent();
            _waveOut.Init(_volumeProvider);
            _waveOut.PlaybackStopped += OnPlaybackStopped;

            _currentFilePath = filePath;
            State = PlaybackState.Stopped;
            _logger.LogInformation("音频加载成功: {Path}, 时长 {Duration}", filePath, _audioReader.TotalTime);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加载音频失败: {Path}", filePath);
            StopAndCleanup();
            throw;
        }
    }

    /// <inheritdoc />
    public void Play()
    {
        ThrowIfDisposed();

        if (_waveOut == null || _audioReader == null)
        {
            _logger.LogWarning("Play 失败: 未加载音频");
            throw new InvalidOperationException("请先调用 Load 加载音频文件。");
        }

        _waveOut.Play();
        State = PlaybackState.Playing;
        _logger.LogDebug("开始播放: {Path}, 当前位置 {Position}", _currentFilePath, CurrentPosition);
    }

    /// <inheritdoc />
    public void Pause()
    {
        ThrowIfDisposed();

        if (_waveOut == null)
        {
            _logger.LogDebug("Pause 忽略: 未加载音频");
            return;
        }

        _waveOut.Pause();
        State = PlaybackState.Paused;
        _logger.LogDebug("已暂停: {Path}, 位置 {Position}", _currentFilePath, CurrentPosition);
    }

    /// <inheritdoc />
    public void Stop()
    {
        ThrowIfDisposed();

        if (_waveOut == null)
        {
            _logger.LogDebug("Stop 忽略: 未加载音频");
            return;
        }

        _userRequestedStop = true;
        _waveOut.Stop();
        State = PlaybackState.Stopped;
        _logger.LogDebug("已停止: {Path}", _currentFilePath);
    }

    /// <inheritdoc />
    public void Seek(TimeSpan position)
    {
        ThrowIfDisposed();

        if (_audioReader == null)
        {
            _logger.LogDebug("Seek 忽略: 未加载音频");
            return;
        }

        var total = _audioReader.TotalTime;
        if (position < TimeSpan.Zero || position > total)
        {
            throw new ArgumentOutOfRangeException(nameof(position), $"position must be between 00:00:00 and {total}");
        }

        _audioReader.CurrentTime = position;
        _logger.LogDebug("Seek 到 {Position} / {Total}", position, total);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed) return;
        _logger.LogDebug("释放 MusicPlaybackManager");
        StopAndCleanup();
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        State = PlaybackState.Stopped;

        if (e.Exception != null)
        {
            _logger.LogError(e.Exception, "播放过程中发生错误: {Path}", _currentFilePath);
            ErrorOccurred?.Invoke(this, e.Exception);
        }
        else if (!_userRequestedStop && _audioReader != null)
        {
            try
            {
                var remaining = _audioReader.TotalTime - _audioReader.CurrentTime;
                if (remaining <= TimeSpan.FromMilliseconds(200))
                {
                    _logger.LogInformation("播放自然结束: {Path}", _currentFilePath);
                    PlaybackCompleted?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (ObjectDisposedException)
            {
                _logger.LogDebug("音频读取器已被释放，无法判断播放是否自然结束");
            }
        }

        _userRequestedStop = false;
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }

    private void SafeDisposeWaveOut()
    {
        if (_waveOut != null)
        {
            try
            {
                _waveOut.PlaybackStopped -= OnPlaybackStopped;
                _waveOut.Stop();
                _waveOut.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "释放音频输出设备时发生异常，已忽略");
            }

            _waveOut = null;
        }
    }

    private void StopAndCleanup()
    {
        SafeDisposeWaveOut();

        _audioReader?.Dispose();
        _audioReader = null;
        _volumeProvider = null;
        _currentFilePath = null;
        State = PlaybackState.Idle;
    }
}
