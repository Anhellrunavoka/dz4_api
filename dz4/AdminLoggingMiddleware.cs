public class AdminLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public AdminLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("[ADMIN] Admin area accessed.");
        await _next(context);
    }
}
