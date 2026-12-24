using FluentValidation;
using UtilityPaymentJournal.Common.Behaviours;

namespace UtilityPaymentJournal.Common.Extensions
{
    /// <summary>
    /// Методы расширения для регистрации прикладного слоя (Application) и настройки сквозного конвейера (Pipeline) MediatR.
    /// </summary>
    public static class MediatorExtensions
    {
        /// <summary>
        /// Регистрирует валидаторы FluentValidation, обработчики команд/запросов MediatR 
        /// и встраивает сквозные компоненты (Pipeline Behaviors) в конвейер обработки запросов.
        /// </summary>
        /// <remarks>
        /// Pipeline Behaviors работают по принципу Middleware: каждый запрос (<c>mediator.Send</c>) последовательно 
        /// проходит через зарегистрированные компоненты ДО и ПОСЛЕ вызова основного хэндлера (Handler).
        /// Порядок регистрации критически важен, так как он определяет цепочку выполнения:
        /// <list type="number">
        /// <item><description><see cref="ValidationBehavior{TRequest, TResponse}"/> — отсекает некорректные входные данные на входе.</description></item>
        /// <item><description><see cref="CachingBehavior{TRequest, TResponse}"/> — проверяет наличие готового ответа в Redis (Cache-Aside) до обращения к БД.</description></item>
        /// <item><description><see cref="CacheInvalidationBehavior{TRequest, TResponse}"/> — очищает устаревшие ключи в Redis после успешного выполнения команды в БД.</description></item>
        /// </list>
        /// </remarks>
        /// <param name="services">Коллекция сервисов DI-контейнера.</param>
        /// <returns>Обновленная коллекция сервисов.</returns>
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

                // 1. Сначала валидация: отсекаем некорректные запросы до похода в Redis и БД.
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));

                // 2. Затем чтение из кэша (Cache-Aside): перехватывает ICachedQuery и отдает данные из Redis при наличии.
                cfg.AddOpenBehavior(typeof(CachingBehavior<,>));

                // 3. Сброс кэша (Invalidation): перехватывает ICacheInvalidatorCommand и чистит ключи после записи в БД.
                cfg.AddOpenBehavior(typeof(CacheInvalidationBehavior<,>));
            });

            return services;
        }
    }
}
