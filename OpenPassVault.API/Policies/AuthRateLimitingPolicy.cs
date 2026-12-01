using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using OpenPassVault.API.Services.Interfaces;
using OpenPassVault.API.Shared;

namespace OpenPassVault.API.Policies;

public class AuthRateLimitingPolicy(IRateLimitingService rateLimitingService) : IRateLimiterPolicy<string>
{
    private const int MaxRequestsPerMinuteUnauthenticated = 5;

    public RateLimitPartition<string> GetPartition(HttpContext httpContext)
    {
        var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? Constants.FallbackValueForIpAddress;
        return RateLimitPartition.GetFixedWindowLimiter(ipAddress,
            _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = MaxRequestsPerMinuteUnauthenticated,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    }

    public Func<OnRejectedContext, CancellationToken, ValueTask>? OnRejected 
        => rateLimitingService.HandleRateLimitingExceeded(Constants.Policy.AuthRateLimitingPolicy);
}