using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace MusicPlayer.Core.Tests.TestFixture;

/// <summary>
/// 测试用日志工厂，输出到 <see cref="ITestOutputHelper"/> 或控制台。
/// </summary>
public static class TestLoggerFactory
{
    /// <summary>
    /// 创建将日志输出到控制台的 <see cref="ILogger{T}"/>。
    /// </summary>
    public static ILogger<T> CreateConsoleLogger<T>(LogLevel minLevel = LogLevel.Debug)
    {
        using var factory = LoggerFactory.Create(builder =>
        {
            builder.AddConsole().SetMinimumLevel(minLevel);
        });
        return factory.CreateLogger<T>();
    }

    /// <summary>
    /// 创建不输出任何内容的 <see cref="ILogger{T}"/>（用于不关心日志的测试）。
    /// </summary>
    public static ILogger<T> CreateNullLogger<T>() => NullLogger<T>.Instance;
}
