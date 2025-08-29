using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace SchlagkampIT.Extensions;

public static class Log
{
    private static ILoggerFactory? _factory;

    /// <summary>
    /// Configure a global logger factory for the library (optional).
    /// If not configured, a no-op NullLoggerFactory will be used.
    /// </summary>
    public static void ConfigureLoggerFactory(ILoggerFactory factory)
    {
        _factory = factory ?? NullLoggerFactory.Instance;
    }

    /// <summary>
    /// Creates an ILogger for the given type using the configured factory or a no-op factory.
    /// </summary>
    public static ILogger<T> CreateLogger<T>()
    {
        var factory = _factory ?? NullLoggerFactory.Instance;
        return factory.CreateLogger<T>();
    }

    /// <summary>
    /// Create a non-generic logger for the given type. Useful when the target is a static type.
    /// </summary>
    public static ILogger CreateLogger(Type type)
    {
        var factory = _factory ?? NullLoggerFactory.Instance;
        var category = type.FullName ?? type.Name;
        return factory.CreateLogger(category);
    }
}
