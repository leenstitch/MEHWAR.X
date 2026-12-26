using System.Threading.RateLimiting;
using MEHWAR.Application.Exceptions;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace MEHWARX.Extensions;

public static class SecurityExtensions
{
    public const string CorsPolicy = "FrontendPolicy";

    public static IServiceCollection AddApiSecurity(this IServiceCollection services, IConfiguration config)
    {
        // Only the listed frontends may call the API with credentials.
        var origins = config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(o => o.AddPolicy(CorsPolicy, p => p
            .WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));

        services.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
                c => PerMinute(Ip(c), 200));
            // Login / register / refresh: per IP
            o.AddPolicy("auth", c => PerMinute(Ip(c), 15));
            // Every AI call costs money: per user
            o.AddPolicy("ai", c => PerMinute(c.User.FindFirst("sub")?.Value ?? Ip(c), 10));
        });

        services.AddHsts(o => o.MaxAge = TimeSpan.FromDays(365));
        return services;
    }

    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
        => app.Use((context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                var h = context.Response.Headers;
                h["X-Content-Type-Options"] = "nosniff";
                h["X-Frame-Options"] = "DENY";
                h["Referrer-Policy"] = "no-referrer";
                h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
                if (!context.Request.Path.StartsWithSegments("/swagger"))
                    h["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
                return Task.CompletedTask;
            });
            return next(context);
        });

    // Never send stack traces or database details to the client.
    public static IApplicationBuilder UseSafeErrors(this WebApplication app)
        => app.Use(async (context, next) =>
        {
            try
            {
                await next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                // The client went away
            }
            catch (Exception ex) when (!context.Response.HasStarted)
            {
                var (status, message) = ex switch
                {
                    AuthException a => (a.StatusCode, a.Message),
                    BadHttpRequestException b => (b.StatusCode, "طلب غير صالح"),
                    DbUpdateException => (409, "تعذر حفظ البيانات، ممكن تكون مستخدمة مسبقاً"),
                    _ => (500, "صار خطأ بالخادم، حاول مرة ثانية")
                };
                if (ex is not AuthException)
                    app.Logger.LogError(ex, "Request failed: {Method} {Path}",
                        context.Request.Method, context.Request.Path.Value?.ReplaceLineEndings(""));

                context.Response.StatusCode = status;
                await context.Response.WriteAsJsonAsync(new { message });
            }
        });

    private static string Ip(HttpContext c) => c.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private static RateLimitPartition<string> PerMinute(string key, int limit)
        => RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = limit,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        });
}
