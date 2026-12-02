using Microsoft.AspNetCore.HttpLogging;
using OpenPassVault.API.Shared;

namespace OpenPassVault.API.Middleware;

public class ClientIpLoggingInterceptor : IHttpLoggingInterceptor
{
    public ValueTask OnRequestAsync(HttpLoggingInterceptorContext logContext)
    {
        logContext.AddParameter(
            Constants.LoggingParameter.ClientIp, 
            logContext.HttpContext.Connection.RemoteIpAddress?.ToString());
        return ValueTask.CompletedTask;
    }

    public ValueTask OnResponseAsync(HttpLoggingInterceptorContext logContext) => ValueTask.CompletedTask;
}