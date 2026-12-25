using MassTransit;

namespace UtilityPaymentJournal.Common.Extensions
{
    /// <summary>
    /// Методы расширения для регистрации брокера сообщений RabbitMQ через MassTransit.
    /// </summary>
    public static class MessageBrokerExtensions
    {
        /// <summary>
        /// Регистрирует шину сообщений MassTransit поверх RabbitMQ (в режиме отправителя событий из API).
        /// </summary>
        /// <param name="services">Коллекция сервисов DI-контейнера.</param>
        /// <param name="configuration">Конфигурация приложения с параметрами подключения к RabbitMQ.</param>
        /// <returns>Обновлённая коллекция сервисов.</returns>
        public static IServiceCollection AddMessageBroker(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            string host = configuration["RabbitMq:Host"]
                ?? throw new InvalidOperationException("Параметр 'RabbitMq:Host' не найден в конфигурации.");

            string username = configuration["RabbitMq:Username"]
                ?? throw new InvalidOperationException("Параметр 'RabbitMq:Username' не найден в конфигурации.");

            string password = configuration["RabbitMq:Password"]
                ?? throw new InvalidOperationException("Параметр 'RabbitMq:Password' не найден в конфигурации.");

            // Читаем порт из конфигурации, если он задан (нужно для Testcontainers), иначе берем стандартный 5672
            ushort port = ushort.TryParse(configuration["RabbitMq:Port"], out var parsedPort)
                ? parsedPort
                : (ushort)5672;

            services.AddMassTransit(busConfigurator =>
            {
                // Именуем конечные точки в стиле kebab-case (например, complaint-created)
                busConfigurator.SetKebabCaseEndpointNameFormatter();

                busConfigurator.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(host, port, "/", h =>
                    {
                        h.Username(username);
                        h.Password(password);
                    });

                    cfg.ConfigureEndpoints(context);
                });
            });

            return services;
        }
    }
}
