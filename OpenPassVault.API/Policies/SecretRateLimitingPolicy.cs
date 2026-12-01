using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using OpenPassVault.API.Services.Interfaces;
using OpenPassVault.API.Shared;

namespace OpenPassVault.API.Policies;

public class SecretRateLimitingPolicy(IRateLimitingService rateLimitingService) : IRateLimiterPolicy<string>
{
    private const int MaxRequestsPerSecondAuthenticated = 5;
    private const int MaxRequestsPerSecondUnauthenticated = 1;
    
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
                    QueueLimit = 0
                });
        }

        return RateLimitPartition.GetFixedWindowLimiter(httpContext.Connection.RemoteIpAddress?.ToString() 
                                                        ?? Constants.FallbackValueForIpAddress,
            _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = MaxRequestsPerSecondUnauthenticated,
                Window = TimeSpan.FromSeconds(1),
                QueueLimit = 0
            });
    }

    public Func<OnRejectedContext, CancellationToken, ValueTask>? OnRejected 
        => rateLimitingService.HandleRateLimitingExceeded(Constants.Policy.SecretRateLimitPolicy);
}
