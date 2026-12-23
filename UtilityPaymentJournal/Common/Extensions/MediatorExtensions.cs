using FluentValidation;
using UtilityPaymentJournal.Common.Behaviours;

namespace UtilityPaymentJournal.Common.Extensions
{
    public static class MediatorExtensions
    {
        /// <summary>
        /// Регистрирует MediatR, все валидаторы FluentValidation из текущей сборки 
        /// и встраивает автоматическую проверку входящих запросов перед запуском обработчиков.
        /// </summary>
        public static IServiceCollection AddApplicationPipeline(this IServiceCollection services)
        {
            var assembly = typeof(Program).Assembly;

            // FluentValidation: Автоматически сканируем текущую сборку (Assembly) 
            // и регистрируем все созданные нами классы валидаторов (наследников AbstractValidator<T>) в DI-контейнере.
            services.AddValidatorsFromAssembly(assembly);

            // НАСТРОЙКА МЕДИАТОРА (Паттерн CQRS / Mediator)
            services.AddMediatR(cfg =>
            {
                // Сканируем текущую сборку для автоматического поиска и регистрации всех Request/Response хэндлеров
                cfg.RegisterServicesFromAssembly(assembly);

                // Встраиваем валидацию в сквозной пайплайн MediatR (Мiddleware-поведение).
                // Этот код гарантирует, что валидация бизнес-правил выполнится ДО того, как запрос попадет в основной хэндлер.
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            return services;
        }
    }
}
