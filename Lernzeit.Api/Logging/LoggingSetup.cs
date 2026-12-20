using Serilog;

namespace Lernzeit.Api.Logging;

/// <summary>
/// Sets up Serilog, which writes the log to the console and to one file per day.
/// </summary>
public static class LoggingSetup
{
    private const string OutputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j} {TraceId}{NewLine}{Exception}";

    private const int RetainedDays = 14;

    /// <summary>
    /// Registers Serilog as the logger of the application. The log levels comes from the Serilog section
    /// of the configuration. Every entry is written to the file right away, so the file can be read
    /// while the API is running. Only the files of the last RetainedDays days are kept. 
    /// </summary>
    /// <param name="services">The services of the application</param>
    /// <param name="configuration">The configuration with the serilog section</param>
    /// <returns>The same services, so further calls can be chained</returns>
    public static IServiceCollection AddLernzeitLogging(this IServiceCollection services, IConfiguration configuration)
    {
        var logFile = Path.Combine(AppContext.BaseDirectory, "logs", "lernzeit-.log");
        services.AddSerilog(logger => logger
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console(outputTemplate: OutputTemplate)
            .WriteTo.File(logFile, outputTemplate: OutputTemplate,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: RetainedDays,
                buffered: false), //Every entry is written to the file right away, so the file can be read!
                preserveStaticLogger: true);

        return services;
    }

    /// <summary>
    /// Writes one log entry per request with method, path, status code, and duration.
    /// If the user is signed in, the entry also contains the object ID and the role of the user.
    /// </summary>
    /// <param name="app">The application</param>
    /// <returns>The same application, so further calls can be chained</returns>
    public static IApplicationBuilder UseLernzeitLogging(this IApplicationBuilder app)
    {
        return app.UseSerilogRequestLogging(options =>
        {
            options.Logger = app.ApplicationServices.GetRequiredService<Serilog.ILogger>();
            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                if (httpContext.User.Identity?.IsAuthenticated != true)
                {
                    return;
                }

                diagnosticContext.Set("UserObjectId", httpContext.User.FindFirst("oid")?.Value);
                diagnosticContext.Set("Role", httpContext.User.FindFirst("role")?.Value);
            };
        });
    }
}