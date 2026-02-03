namespace SimpleStore.Web.Middleware;

public class RequestLoggerMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggerMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine($"[LOG] Request received at {DateTime.Now}");
        await _next(context);
        Console.WriteLine($"[LOG] Response sent for {context.Request.Path}");
    }
}