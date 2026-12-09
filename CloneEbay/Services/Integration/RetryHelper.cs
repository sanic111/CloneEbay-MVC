using Microsoft.Extensions.Logging;

namespace Services.Integration;

/// <summary>Tiny retry helper for unreliable calls (shipping API). Linear back-off, last exception is rethrown.</summary>
public static class RetryHelper
{
    public static T Execute<T>(Func<T> action, int maxAttempts = 3, TimeSpan? delay = null, ILogger? logger = null)
    {
        var wait = delay ?? TimeSpan.FromMilliseconds(300);
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return action();
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                logger?.LogWarning(ex, "Attempt {Attempt}/{Max} failed, retrying", attempt, maxAttempts);
                Thread.Sleep(wait * attempt);
            }
        }
    }
}
