namespace UtilityPaymentJournal.Common.Extensions
{
    /// <summary>
    /// Методы расширения для регистрации и настройки распределенного кэширования (Redis).
    /// </summary>
    public static class CachingExtensions
    {
        /// <summary>
        /// Регистрирует клиент Redis как реализацию распределенного кэша (<see cref="Microsoft.Extensions.Caching.Distributed.IDistributedCache"/>).
        /// </summary>
        /// <param name="services">Коллекция сервисов DI-контейнера.</param>
        /// <param name="configuration">Конфигурация приложения для извлечения строки подключения.</param>
        /// <returns>Обновленная коллекция сервисов.</returns>
        /// <exception cref="InvalidOperationException">Выбрасывается, если в конфигурации отсутствует строка подключения "Redis".</exception>
        public static IServiceCollection AddRedisCaching(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var redisConnectionString = configuration.GetConnectionString("Redis")
                ?? throw new InvalidOperationException("Строка подключения 'Redis' не найдена в конфигурации.");

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;

                // Общий префикс приложения для всех ключей в Redis.
                // Защищает от коллизий ключей, если один сервер Redis используется несколькими проектами.
                options.InstanceName = "UtilityJournal:";
            });

            return services;
        }
    }
}
