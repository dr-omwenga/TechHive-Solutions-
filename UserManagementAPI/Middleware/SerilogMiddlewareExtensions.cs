using Serilog;
using Serilog.Filters;

namespace UserManagementAPI.Middleware;

public static class SerilogMiddlewareExtensions {
    public static WebApplicationBuilder AddSerilogLogging(this WebApplicationBuilder builder) {
        builder.Host.UseSerilog((context, services, configuration) => configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.Logger(loggerConfiguration => loggerConfiguration
                .Filter.ByIncludingOnly(Matching.FromSource<LoggingMiddleware>())
                .WriteTo.File(
                    path: "Logs/audit-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    shared: true,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"))
            .WriteTo.Logger(loggerConfiguration => loggerConfiguration
                .Filter.ByExcluding(Matching.FromSource<LoggingMiddleware>())
                .WriteTo.File(
                    path: "Logs/app-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    shared: true,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")));

        return builder;
    }
}