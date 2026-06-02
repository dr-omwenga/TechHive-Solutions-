namespace UserManagementAPI.Middleware;

public sealed class LoggingMiddleware {
    private readonly RequestDelegate next;
    private readonly ILogger<LoggingMiddleware> logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger) {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context) {
        logger.LogInformation(
            "Incoming request: {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        await next(context);

        logger.LogInformation(
            "Outgoing response: {Method} {Path} -> {StatusCode}",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode);
    }
}
