using Microsoft.AspNetCore.RateLimiting;

namespace OpenPassVault.API.Services.Interfaces;

public interface IRateLimitingService
{
    Func<OnRejectedContext, CancellationToken, ValueTask>? HandleRateLimitingExceeded(string policyName);
}