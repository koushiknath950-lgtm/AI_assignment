using Serilog.Context;

namespace DatabaseAssistant.Api.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = Guid.NewGuid().ToString("N")[..12];
        string? conversationId = null;

        if (context.Request.Path.StartsWithSegments("/api/chat") && context.Request.Method == "POST")
        {
            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
            try
            {
                var doc = System.Text.Json.JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("conversationId", out var cid))
                    conversationId = cid.GetString();
            }
            catch { }
        }

        using (LogContext.PushProperty("RequestId", requestId))
        using (LogContext.PushProperty("ConversationId", conversationId ?? "new"))
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Request {Method} {Path}", context.Request.Method, context.Request.Path);
            await _next(context);
            _logger.LogInformation("Response {StatusCode} in {Ms}ms", context.Response.StatusCode, sw.ElapsedMilliseconds);
        }
    }
}
