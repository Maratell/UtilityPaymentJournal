using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilityPaymentJournal.Worker.Consumers;

namespace UtilityPaymentJournal.Worker.Extensions
{
    /// <summary>
    /// Методы расширения для регистрации брокера сообщений RabbitMQ и консьюмеров в фоновом сервисе.
    /// </summary>
    public static class WorkerMessageBrokerExtensions
    {
        /// <summary>
        /// Регистрирует шину сообщений MassTransit поверх RabbitMQ, подключает обработчики событий
        /// и настраивает политику повторных попыток (Retry) при временных сбоях.
        /// </summary>
        /// <param name="services">Коллекция сервисов DI-контейнера.</param>
        /// <param name="configuration">Конфигурация приложения с параметрами подключения к RabbitMQ.</param>
        /// <returns>Обновлённая коллекция сервисов.</returns>
        public static IServiceCollection AddWorkerMessageBroker(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            string host = configuration["RabbitMq:Host"]
                ?? throw new InvalidOperationException("Параметр 'RabbitMq:Host' не найден в конфигурации.");

            string username = configuration["RabbitMq:Username"]
                ?? throw new InvalidOperationException("Параметр 'RabbitMq:Username' не найден в конфигурации.");

            string password = configuration["RabbitMq:Password"]
                ?? throw new InvalidOperationException("Параметр 'RabbitMq:Password' не найден в конфигурации.");

            services.AddMassTransit(busConfigurator =>
            {
                // Именуем очереди в стиле kebab-case (complaint-created, complaint-status-history, complaint-notification)
                busConfigurator.SetKebabCaseEndpointNameFormatter();

                busConfigurator.AddConsumer<ComplaintCreatedConsumer>();
                busConfigurator.AddConsumer<ComplaintStatusHistoryConsumer>();
                busConfigurator.AddConsumer<ComplaintNotificationConsumer>();

                busConfigurator.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(host, "/", h =>
                    {
                        h.Username(username);
                        h.Password(password);
                    });

                    // Повторные попытки при временных ошибках (например, если БД на секунду занята)
                    cfg.UseMessageRetry(r => r.Intervals(
                        TimeSpan.FromSeconds(2),
                        TimeSpan.FromSeconds(5),
                        TimeSpan.FromSeconds(10)));

                    cfg.ConfigureEndpoints(context);
                });
            });

            return services;
        }
    }
}
