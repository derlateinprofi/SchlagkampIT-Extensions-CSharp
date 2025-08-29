using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace SchlagkampIT.Extensions;

public static class Monitoring
{
    public static TimeSpan MeasureExecutionTime(Action action, string name = "")
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        action();
        stopwatch.Stop();
        Log.CreateLogger(typeof(Monitoring)).LogDebug("[Monitoring] Execution time {Name}: {ElapsedMilliseconds} ms", name, stopwatch.ElapsedMilliseconds);
        return stopwatch.Elapsed;
    }
}
