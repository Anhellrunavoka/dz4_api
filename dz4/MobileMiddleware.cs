public class MobileMiddleware
{
    private readonly RequestDelegate _next;

    public MobileMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("[MOBILE] Mobile device detected.");
        await _next(context);
    }
}
