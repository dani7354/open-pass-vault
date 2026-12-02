using Microsoft.AspNetCore.HttpLogging;
using OpenPassVault.API.Shared;

namespace OpenPassVault.API.Middleware;

public class TimestampLoggingInterceptor : IHttpLoggingInterceptor
{
    private const string DateUtcFormat = "o"; // ISO 8601 format
    
    public ValueTask OnRequestAsync(HttpLoggingInterceptorContext logContext)
    {
        logContext.AddParameter(
            Constants.LoggingParameter.TimestampUtc, 
            DateTime.UtcNow.ToString(DateUtcFormat));
        
        return ValueTask.CompletedTask;
    }

    public ValueTask OnResponseAsync(HttpLoggingInterceptorContext logContext) => ValueTask.CompletedTask;
}