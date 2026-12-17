using NLog;
using NLog.Extensions.Logging;
using NLog.Web;
using Microsoft.EntityFrameworkCore;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Services;
using MalyshenkoAndreyKt4123.Middlewares;

var logger = LogManager.GetCurrentClassLogger();
try
{
    var builder = WebApplication.CreateBuilder(args);
    LogManager.Setup().LoadConfigurationFromSection(builder.Configuration);
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    builder.Services.AddControllers();
    builder.Services.AddDbContext<StudentDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("StudentDbV15")));
    builder.Services.AddStudentServices();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();
    app.UseMiddleware<ExceptionHandlerMiddleware>();
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapGet("/diagnostics/error", () =>
            Task.FromException<IResult>(new InvalidOperationException("Test exception for lab 5.")))
            .WithName("TestException");
    }

    app.UseAuthorization();
    app.MapControllers();
    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Stopped program because of exception");
    throw;
}
finally
{
    LogManager.Shutdown();
}
