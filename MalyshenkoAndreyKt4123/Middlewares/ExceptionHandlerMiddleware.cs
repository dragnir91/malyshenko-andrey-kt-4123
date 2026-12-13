using System.Net;

namespace MalyshenkoAndreyKt4123.Middlewares;

public class ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger, IWebHostEnvironment environment)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception in {Method} {Path}", context.Request.Method, context.Request.Path);
            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            var model = new ResponseModel<object>
            {
                Succeeded = false,
                Message = environment.IsDevelopment() ? exception.Message : "Internal server error.",
                Errors = environment.IsDevelopment() && exception.InnerException is not null
                    ? new List<string> { exception.InnerException.Message }
                    : new List<string>()
            };
            await context.Response.WriteAsJsonAsync(model);
        }
    }
}

public class ResponseModel<T>
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }
    public List<string> Errors { get; set; } = new();
    public T? Data { get; set; }

    public ResponseModel() { }

    public ResponseModel(T data, string? message = null)
    {
        Succeeded = true;
        Message = message;
        Data = data;
    }

    public ResponseModel(string message)
    {
        Succeeded = true;
        Message = message;
    }
}
