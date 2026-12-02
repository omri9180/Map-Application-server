namespace MapApplication.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ArgumentException ex)
            when (!context.Response.HasStarted)
        {
            context.Response.Clear();
            context.Response.StatusCode = 400;

            await context.Response.WriteAsJsonAsync(new
            {
                status = 400,
                message = ex.Message
            });
        }
        catch (Exception ex)
            when (ex is not OperationCanceledException &&
                  !context.Response.HasStarted)
        {
            _logger.LogError(ex, "Unhandled exception");

            context.Response.Clear();
            context.Response.StatusCode = 500;

            await context.Response.WriteAsJsonAsync(new
            {
                status = 500,
                message = "An unexpected error occurred."
            });
        }
    }
}