using System.Text.Json;
using MalyshenkoAndreyKt4123.Middlewares;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace MalyshenkoAndreyKt4123.Tests;

public class ExceptionMiddlewareTests
{
    private sealed class TestEnvironment(string name) : IWebHostEnvironment
    {
        public string EnvironmentName { get; set; } = name;
        public string ApplicationName { get; set; } = "Tests";
        public string ContentRootPath { get; set; } = "";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = "";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }

    // Проверяет, что при ошибке возвращается JSON с кодом 500, а в рабочем режиме подробности ошибки скрываются.
    [Theory]
    [InlineData("Development", "test message", 1)]
    [InlineData("Production", "Internal server error.", 0)]
    public async Task Invoke_Exception_ReturnsJson(string environment, string expectedMessage, int errorCount)
    {
        var context = new DefaultHttpContext();
        await using var body = new MemoryStream();
        context.Response.Body = body;
        var middleware = new ExceptionHandlerMiddleware(
            _ => throw new InvalidOperationException("test message", new Exception("inner")),
            NullLogger<ExceptionHandlerMiddleware>.Instance,
            new TestEnvironment(environment));

        await middleware.Invoke(context);

        Assert.Equal(500, context.Response.StatusCode);
        Assert.StartsWith("application/json", context.Response.ContentType);
        body.Position = 0;
        using var json = await JsonDocument.ParseAsync(body);
        Assert.False(json.RootElement.GetProperty("succeeded").GetBoolean());
        Assert.Equal(expectedMessage, json.RootElement.GetProperty("message").GetString());
        Assert.Equal(errorCount, json.RootElement.GetProperty("errors").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("data").ValueKind);
    }

    // Проверяет, что при успешном выполнении запроса обработчик не изменяет ответ.
    [Fact]
    public async Task Invoke_Success_PreservesResponse()
    {
        var context = new DefaultHttpContext();
        var middleware = new ExceptionHandlerMiddleware(
            ctx => { ctx.Response.StatusCode = 204; return Task.CompletedTask; },
            NullLogger<ExceptionHandlerMiddleware>.Instance,
            new TestEnvironment("Development"));
        await middleware.Invoke(context);
        Assert.Equal(204, context.Response.StatusCode);
    }
}
