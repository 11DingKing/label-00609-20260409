using Microsoft.Extensions.Logging;

namespace MusicPlayer.Core.Tests.TestFixture;

/// <summary>
/// 收集日志条目的测试用 <see cref="ILogger"/>，便于断言。
/// </summary>
public sealed class CollectingLogger<T> : ILogger<T>
{
    private readonly List<LogEntry> _entries = new();

    public IReadOnlyList<LogEntry> Entries => _entries;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        lock (_entries)
        {
            _entries.Add(new LogEntry(
                logLevel,
                formatter(state, exception),
                exception));
        }
    }

    public void Clear()
    {
        lock (_entries) _entries.Clear();
    }

    public bool HasLevel(LogLevel level) => _entries.Any(e => e.LogLevel == level);

    public bool HasMessageContaining(string fragment) =>
        _entries.Any(e => e.Message.Contains(fragment, StringComparison.OrdinalIgnoreCase));

    public record LogEntry(LogLevel LogLevel, string Message, Exception? Exception);
}
