using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpLogging;
using OpenPassVault.API.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenPassVault.API.Data.DataContext;
using OpenPassVault.API.Data.Interfaces;
using OpenPassVault.API.Data.Repository;
using OpenPassVault.API.Helpers;
using OpenPassVault.API.Middleware;
using OpenPassVault.API.Policies;
using OpenPassVault.API.Services;
using OpenPassVault.API.Services.Interfaces;
using OpenPassVault.Shared.Crypto;
using OpenPassVault.Shared.Crypto.Interfaces;
using OpenPassVault.Shared.Services;
using OpenPassVault.Shared.Services.Interfaces;
using Constants = OpenPassVault.API.Shared.Constants;

namespace OpenPassVault.API;

public class Startup
{
    public IConfiguration Configuration { get; }

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services, IWebHostBuilder webHostBuilder)
    {
        webHostBuilder.ConfigureKestrel(options =>
        {
            options.AddServerHeader = false;
            options.ConfigureHttpsDefaults(httpsOptions =>
            {
                httpsOptions.SslProtocols = System.Security.Authentication.SslProtocols.Tls12 |
                                            System.Security.Authentication.SslProtocols.Tls13;
            });
        });
        
        services.AddOpenApi();
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddHttpContextAccessor();
       
        EnvironmentHelper.LoadVariablesFromEnvFile();
        var dbConnectionString = EnvironmentHelper.GetConnectionString();
        services.AddDbContext<ApplicationDatabaseContext>(
            options => options.UseMySql(dbConnectionString, ServerVersion.AutoDetect(dbConnectionString)));

        services.AddScoped<ISecretRepository, SecretRepository>();
        services.AddScoped<ISecretService, SecretService>();
        
        ConfigureHttpLogging(services);
        ConfigureWebSecurityServices(services);
        ConfigureAuthentication(services);
        ConfigureRateLimiting(services);
    }
    
    private void ConfigureHttpLogging(IServiceCollection services)
    {
        services.AddHttpLogging(options =>
        {   
            options.LoggingFields = HttpLoggingFields.RequestPropertiesAndHeaders 
                                    | HttpLoggingFields.ResponsePropertiesAndHeaders;
            
            options.RequestHeaders.Clear();
            options.RequestHeaders.Add(Constants.LoggingParameter.Protocol);
            options.RequestHeaders.Add(Constants.LoggingParameter.UserAgent);
            options.RequestHeaders.Add(Constants.LoggingParameter.Method);
            options.RequestHeaders.Add(Constants.LoggingParameter.Scheme);
            options.RequestHeaders.Add(Constants.LoggingParameter.Path);
            options.RequestHeaders.Add(Constants.LoggingParameter.AcceptLanguage);
            options.RequestHeaders.Add(Constants.LoggingParameter.Accept);
            options.RequestHeaders.Add(Constants.LoggingParameter.Host);
            
            options.ResponseHeaders.Clear();
            options.ResponseHeaders.Add(Constants.LoggingParameter.ContentType);
            options.ResponseHeaders.Add(Constants.LoggingParameter.StatusCode);
        });
        
        services.AddHttpLoggingInterceptor<ClientIpLoggingInterceptor>();
        services.AddHttpLoggingInterceptor<TimestampLoggingInterceptor>();
    }

    private void ConfigureWebSecurityServices(IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(p =>
                p.WithOrigins(EnvironmentHelper.GetCorsAllowedOrigins())
                    .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                    .AllowAnyHeader()
                    .AllowCredentials());
        });
        
        var csrfTokenKey = EnvironmentHelper.GetCsrfTokenKey();
        services.AddScoped<IHmacService, HmacService>(_ => new HmacService(csrfTokenKey));
        services.AddScoped<ICaptchaService, CaptchaService>();
        services.AddScoped<ICsrfTokenService, CsrfTokenService>();
        services.AddScoped<CsrfProtection>();
        services.AddSingleton<SecurityHeaders>();
        services.AddSingleton<IRateLimitingService, RateLimitingService>();
    }

    private void ConfigureAuthentication(IServiceCollection services)
    {
        var signingToken = EnvironmentHelper.GetJwtSigningKey();
        var tokenIssuer = EnvironmentHelper.GetJwtIssuer();
        var tokenAudience = EnvironmentHelper.GetJwtAudience();
        services.AddScoped<IAccessTokenService, AccessTokenService>(
            _ => new AccessTokenService(signingToken, tokenAudience, tokenIssuer));

        services.AddIdentityCore<ApiUser>(o =>
        {
            o.Password.RequireDigit = false;
            o.Password.RequireLowercase = false;
            o.Password.RequireUppercase = false;
            o.Password.RequireNonAlphanumeric = false;
            o.Password.RequiredLength = 16;
        }).AddEntityFrameworkStores<ApplicationDatabaseContext>().AddSignInManager();

        services.AddAuthentication(o =>
        {
            o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            o.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(o =>
        {
            o.RequireHttpsMetadata = false;
            o.SaveToken = true;
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidAudience = tokenAudience,
                ValidIssuer = tokenIssuer,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(signingToken),
                ValidateIssuer = true,
                ValidateAudience = false,
                RequireExpirationTime = true,
                ValidateLifetime = true
            };
        });
    }
    
    private void ConfigureRateLimiting(IServiceCollection services)
    {
        services.AddSingleton<SecretRateLimitingPolicy>();
        services.AddSingleton<AuthRateLimitingPolicy>();
        services.AddRateLimiter(options =>
        {
            options.AddPolicy<string, SecretRateLimitingPolicy>(Constants.Policy.SecretRateLimitPolicy);
            options.AddPolicy<string, AuthRateLimitingPolicy>(Constants.Policy.AuthRateLimitingPolicy);
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseHttpLogging();
        app.UseSecurityHeaders();
        app.UseCsrfProtection();
        app.UseCors();
        app.UseRouting();
        app.UseAuthentication();
        
        if (env.IsProduction())
            app.UseRateLimiter();
        
        app.UseAuthorization();
        
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            if (env.IsDevelopment())
                endpoints.MapOpenApi();
        });
    }
}
