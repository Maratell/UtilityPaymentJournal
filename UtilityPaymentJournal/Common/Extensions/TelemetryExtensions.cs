using OpenTelemetry.Metrics;

namespace UtilityPaymentJournal.Common.Extensions
{
    public static class TelemetryExtensions
    {
        public static IServiceCollection AddTelemetry(this IServiceCollection services)
        {
            services.AddOpenTelemetry()
                .WithMetrics(metrics => metrics
                    .AddRuntimeInstrumentation() // Метрики GC, памяти кучи, потоков и исключений
                    .AddMeter("Npgsql")   // Метрики запросов и пула подключений PostgreSQL
                    .AddPrometheusExporter());   // Подготовка эндпоинта /metrics для Prometheus

            return services;
        }
    }
}
