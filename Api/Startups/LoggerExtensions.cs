using System.Globalization;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;

namespace Api.Startups;

public static class LoggerExtensions
{
    public static WebApplicationBuilder ConfigLogger(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, configuration) =>
        {
            IHostEnvironment env = context.HostingEnvironment;

            configuration
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Application", env.ApplicationName)
                .Enrich.WithProperty("Environment", env.EnvironmentName)
                .Enrich.With<ShortSourceContextEnricher>()
                .WriteTo.File(
                    formatProvider: CultureInfo.InvariantCulture,
                    path: "Logs/log-.txt",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7,
                    outputTemplate:
                    "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] ({ShortSource}) {Message:lj}{NewLine}{Exception}")
                .MinimumLevel.Debug()
                .WriteTo.Console(
                    theme: AnsiConsoleTheme.Sixteen,
                    formatProvider: CultureInfo.InvariantCulture,
                    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] ({ShortSource}) {Message:lj}{NewLine}{Exception}"
                );

            if (env.IsProduction() && !Environment.UserInteractive)
            {
                configuration
                    .MinimumLevel.Information()
                    .MinimumLevel.Override("Microsoft.AspNetCore.Server.Kestrel", LogEventLevel.Warning)
                    .MinimumLevel.Override("Microsoft.AspNetCore.Hosting.Diagnostics", LogEventLevel.Information)
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .MinimumLevel.Override("System", LogEventLevel.Warning);
            }
        });

        return builder;
    }
}

public class ShortSourceContextEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        if (!logEvent.Properties.TryGetValue("SourceContext", out LogEventPropertyValue? value) ||
            value is not ScalarValue { Value: string fullName })
        {
            return;
        }

        string shortName = fullName.Split('.')[^1];
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ShortSource", shortName));
    }
}
