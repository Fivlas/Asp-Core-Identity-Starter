using Auth.API.Middlewares;

namespace Auth.API.Extensions;

public static class ScopesExtension
{
    public static void AddScopesConfiguration(this IServiceCollection services)
    {
        services.AddScoped<ErrorHandlingMiddleware>();
        services.AddScoped<RequestTimeLoggingMiddleware>();
    }
}