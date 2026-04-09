using NAudio.Wave;

namespace MusicPlayer.Core.Tests.TestFixture;

/// <summary>
/// 测试用 WAV 文件夹具，生成可被 MusicPlaybackManager 加载的临时 WAV。
/// </summary>
public static class WavFileFixture
{
    /// <summary>
    /// 在临时目录创建一段短静音 WAV，返回文件路径。调用方负责删除。
    /// </summary>
    public static string CreateTemporaryWav()
    {
        var path = Path.Combine(Path.GetTempPath(), $"MusicPlayer.Test.{Guid.NewGuid():N}.wav");
        CreateWavAt(path);
        return path;
    }

    /// <summary>
    /// 在指定路径创建一段短静音 WAV。
    /// </summary>
    public static void CreateWavAt(string path)
    {
        var format = new WaveFormat(44100, 16, 1);
        var durationSeconds = 0.5;
        var bytesPerSecond = format.SampleRate * format.Channels * (format.BitsPerSample / 8);
        var totalBytes = (int)(bytesPerSecond * durationSeconds);

        using var writer = new WaveFileWriter(path, format);
        var buffer = new byte[totalBytes];
        writer.Write(buffer, 0, buffer.Length);
    }
}
