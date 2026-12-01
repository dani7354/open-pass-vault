using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace OpenPassVault.API.Policies;

public class SecretRateLimitingPolicy : IRateLimiterPolicy<string>
{
    private const int MaxRequestsPerSecondAuthenticated = 10;
    private const int MaxRequestsPerSecondUnauthenticated = 1;
    
    private const string DefaultIpAddress = "unknown";
    
    public RateLimitPartition<string> GetPartition(HttpContext httpContext)
    {
        if (httpContext.User.Identity?.IsAuthenticated == true)
        {
            return RateLimitPartition.GetFixedWindowLimiter(httpContext.User.Identity.Name!,
                _ => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = MaxRequestsPerSecondAuthenticated,
                    Window = TimeSpan.FromSeconds(1),
                });
        }

        return RateLimitPartition.GetFixedWindowLimiter(httpContext.Connection.RemoteIpAddress?.ToString() 
                                                        ?? DefaultIpAddress,
            _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = MaxRequestsPerSecondUnauthenticated,
                Window = TimeSpan.FromSeconds(1),
            });
    }

    public Func<OnRejectedContext, CancellationToken, ValueTask>? OnRejected { get; } =
        (context, _) =>
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            return new ValueTask();
        };
}
