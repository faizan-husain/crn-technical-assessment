using Microsoft.Extensions.Configuration;
using Serilog;
using System;

namespace ProductsApi.Infrastructure.Logging
{
    public static class SerilogConfig
    {
        public static LoggerConfiguration CreateLoggerConfiguration(IConfiguration configuration)
        {
            return new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File(
                    path: "logs/products-api-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7,
                    outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                );
        }
    }
}
