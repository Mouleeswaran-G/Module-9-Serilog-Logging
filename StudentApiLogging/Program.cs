using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: "logs/student-api-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14,
        shared: true)
    .CreateLogger();

builder.Host.UseSerilog();
builder.Services.AddControllers();

try
{
    Log.Information("Starting Student API");
    var app = builder.Build();

    app.UseSerilogRequestLogging();
    app.MapControllers();

    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Student API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
