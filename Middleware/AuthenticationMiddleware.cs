using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using UserManagementAPI.Services;

namespace UserManagementAPI.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthenticationMiddleware> _logger;
        private readonly ITokenValidator _tokenValidator;

        // List of paths to ignore authentication (public endpoints)
        private static readonly string[] _publicPathsStartsWith = new[]
        {
            "/swagger", "/swagger/index.html", "/swagger/v1/swagger.json", "/health", "/"
        };

        public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger, ITokenValidator tokenValidator)
        {
            _next = next;
            _logger = logger;
            _tokenValidator = tokenValidator;
        }

        public async Task Invoke(HttpContext context)
        {
            // Allow OPTIONS for CORS preflight
            if (HttpMethods.IsOptions(context.Request.Method))
            {
                await _next(context);
                return;
            }

            var path = context.Request.Path.Value ?? string.Empty;

            // If path is public, skip auth
            if (_publicPathsStartsWith.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            {
                await _next(context);
                return;
            }

            // Get Authorization header
            if (!context.Request.Headers.TryGetValue("Authorization", out var auth) || string.IsNullOrWhiteSpace(auth))
            {
                _logger.LogWarning("Missing Authorization header for {Path}", path);
                await ReturnUnauthorized(context, "Missing Authorization header");
                return;
            }

            var header = auth.ToString();
            if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Malformed Authorization header for {Path}", path);
                await ReturnUnauthorized(context, "Malformed Authorization header");
                return;
            }

            var token = header.Substring("Bearer ".Length).Trim();

            // Validate token using token validator service
            if (!_tokenValidator.Validate(token))
            {
                _logger.LogWarning("Invalid token for {Path}", path);
                await ReturnUnauthorized(context, "Invalid or expired token");
                return;
            }

            // If valid, optionally attach claims/principal (omitted here for simplicity)
            await _next(context);
        }

        private static Task ReturnUnauthorized(HttpContext context, string message)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";
            var payload = JsonSerializer.Serialize(new { error = message });
            return context.Response.WriteAsync(payload);
        }
    }

    public static class AuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseAuthenticationMiddleware(this IApplicationBuilder app)
            => app.UseMiddleware<AuthenticationMiddleware>();
    }
}
