using Auth.API.Middlewares;

namespace Auth.API.Extensions;

public static class MiddlewaresExtension
{
    public static void UseMiddlewarsConfiguration(this IApplicationBuilder builder)
    {
        builder.UseMiddleware<ErrorHandlingMiddleware>();
        builder.UseMiddleware<RequestTimeLoggingMiddleware>();
    }
}