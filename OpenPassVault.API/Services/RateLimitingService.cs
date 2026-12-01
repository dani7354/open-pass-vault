using Microsoft.AspNetCore.RateLimiting;
using OpenPassVault.API.Services.Interfaces;
using OpenPassVault.API.Shared;

namespace OpenPassVault.API.Services;

public class RateLimitingService : IRateLimitingService
{
    public Func<OnRejectedContext, CancellationToken, ValueTask>? HandleRateLimitingExceeded(string policyName)
    {
        return (context, _) =>
        {
            var logger = context.HttpContext.RequestServices.GetService<ILogger<RateLimitingService>>();
            var ipAddress = context.HttpContext.Connection.RemoteIpAddress?.ToString() ??
                            Constants.FallbackValueForIpAddress;
            var authenticatedUser = context.HttpContext.User.Identity?.Name ?? null;

            var logMessage = $"{policyName} Rate limit exceeded for IP: {ipAddress}";
            if (authenticatedUser is not null)
                logMessage += $" (user {authenticatedUser})";

            logger?.LogWarning(logMessage);

            context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

            return new ValueTask();
        };
    }
}