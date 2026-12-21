using System.Diagnostics;
using Xunit;

public static class Wait
{
    /// <summary>
    /// Waits until the condition is true. Fails if that takes too long.
    /// </summary>
    public static async Task Until(Func<bool> condition, string message, int timeout = 5000)
    {
        var watch = Stopwatch.StartNew();

        while (!condition())
        {
            Assert.True(watch.ElapsedMilliseconds < timeout, "Timeout: " + message);
            await Task.Delay(5);
        }
    }
}
