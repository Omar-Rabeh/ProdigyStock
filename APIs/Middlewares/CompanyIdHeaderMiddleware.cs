namespace APIs.Middlewares;

public class CompanyIdHeaderMiddleware
{
    private readonly RequestDelegate _next;

    public CompanyIdHeaderMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var companyId = context.Request.Headers["X-Company-Id"].FirstOrDefault();
        if (string.IsNullOrEmpty(companyId))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("Missing or empty X-Company-Id header.");
            return;
        }

        // Optionally validate CompanyId (e.g., check against database or user permissions)
        // Example: var isValid = await ValidateCompanyIdAsync(companyId);
        // if (!isValid) { context.Response.StatusCode = 403; await context.Response.WriteAsync("Invalid CompanyId."); return; }

        await _next(context);
    }
}