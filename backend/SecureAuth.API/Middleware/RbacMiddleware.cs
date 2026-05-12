using System.Security.Claims;

namespace SecureAuth.API.Middleware;

/// <summary>
/// Checks that the authenticated user has the required permission claim
/// (e.g. "claims:write") in addition to role-based auth.
/// Usage: [RequirePermission("claims","write")]
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class RequirePermissionAttribute(string resource, string action) : Attribute
{
    public string Permission => $"{resource}:{action}";
}

public class RbacMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        var attr = endpoint?.Metadata.GetMetadata<RequirePermissionAttribute>();

        if (attr is not null)
        {
            if (context.User.Identity?.IsAuthenticated != true)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            var hasPermission = context.User.Claims
                .Any(c => c.Type == "permission" && c.Value == attr.Permission);

            if (!hasPermission)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = $"Permission required: {attr.Permission}",
                    statusCode = 403
                });
                return;
            }
        }
        await next(context);
    }
}
