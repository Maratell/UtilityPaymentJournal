using Serilog;
using System.Security.Claims;
using UtilityPaymentJournal.Common.Constants;

namespace UtilityPaymentJournal.Common.Extensions
{
    /// <summary>
    /// Методы расширения для настройки системного логирования приложения (Serilog).
    /// </summary>
    public static class LoggingExtensions
    {
        /// <summary>
        /// Подключает Serilog в качестве основного провайдера логирования 
        /// с автоматическим чтением конфигурации (уровни, Sinks, пути) из <c>appsettings.json</c>.
        /// </summary>
        public static IHostBuilder AddCustomLogging(this IHostBuilder host)
        {
            // Метод ReadFrom.Configuration заставляет логер автоматически считывать уровни логирования,
            // пути к файлам и настройки вывода (Sinks) напрямую из файла конфигурации appsettings.json.
            host.UseSerilog((context, configuration) =>
                configuration.ReadFrom.Configuration(context.Configuration));

            return host;
        }

        /// <summary>
        /// Подключает middleware структурированного логирования HTTP-запросов Serilog 
        /// и обогащает диагностический контекст идентификатором текущего пользователя (<c>UserId</c>).
        /// </summary>
        public static WebApplication UseCustomRequestLogging(this WebApplication app)
        {
            // Перехватывает каждый входящий запрос и собирает все данные о нем в один структурированный JSON-объект.
            // Автоматически фиксирует HTTP-метод, URL, статус-код ответа и точную скорость его выполнения в миллисекундах.
            app.UseSerilogRequestLogging(options =>
            {
                // Обогащает системный лог завершения запроса данными пользователя - UserId.
                // Это критически важно, так как стандартные логи Kestrel записываются на самом выходе из конвейера, 
                // где наше кастомное Scoped-middleware (UserLoggingMiddleware) уже уничтожено.
                options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
                {
                    // Ищем уникальный идентификатор пользователя (ID) в его Claims (утверждениях)
                    string? userId = httpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    if (!string.IsNullOrEmpty(userId))
                    {
                        // Добавляем ID пользователя как отдельное индексируемое поле для удобного поиска в Seq
                        diagnosticContext.Set(LogPropertyConstants.UserId, userId);
                    }
                };
            });

            return app;
        }
    }
}
