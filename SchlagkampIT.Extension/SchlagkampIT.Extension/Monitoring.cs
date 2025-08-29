using System.Diagnostics;

namespace SchlagkampIT.Extension;

public static class Monitoring
{
    public static TimeSpan MeasureExecutionTime(Action action, string name = "")
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        action();
        stopwatch.Stop();
        Debug.WriteLine($"[Monitoring] Execution time {name}: {stopwatch.ElapsedMilliseconds} ms");
        return stopwatch.Elapsed;
    }
}
