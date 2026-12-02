namespace OpenPassVault.API.Shared;

public static class Constants
{
    public const string AspNetCodeEnvironment = "ASPNETCORE_ENVIRONMENT";

    public const string DevelopmentEnvironment = "Development";
    public const string ProductionEnvironment = "Production";
    
    public const string FallbackValueForIpAddress = "unknown";

    public static class Cookies
    {
        public const string CsrfToken = "csrf_token";
    }

    public static class Headers
    {
        public const string CsrfToken = "X-CSRF-Token";
    }

    public static class LoggingParameter
    {
        public const string ClientIp = "ClientIp";
        public const string TimestampUtc = "TimestampUtc";
        
        public const string Protocol = "Protocol";
        public const string Method = "Method";
        public const string Scheme = "Scheme";
        public const string Path = "Path";
        public const string StatusCode = "StatusCode";
        public const string UserAgent = "User-Agent";
        public const string AcceptLanguage = "Accept-Language";
        public const string ContentType = "Content-Type";
        public const string Host = "Host";
        public const string Accept = "Accept";
    }

    public static class Policy
    {
        public const string SecretRateLimitPolicy = "SecretRateLimitPolicy";
        public const string AuthRateLimitingPolicy = "AuthRateLimitingPolicy";
    }
}