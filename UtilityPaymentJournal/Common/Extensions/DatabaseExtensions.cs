using Microsoft.EntityFrameworkCore;
using UtilityPaymentJournal.Common.Interfaces;
using UtilityPaymentJournal.Infrastructure.EF.Context;

namespace UtilityPaymentJournal.Common.Extensions
{
    /// <summary>
    /// Методы расширения для настройки подключения к базе данных и регистрации контекста EF Core.
    /// </summary>
    public static class PersistenceExtensions
    {
        /// <summary>
        /// Регистрирует <see cref="ApplicationDbContext"/> с провайдером PostgreSQL (Npgsql) 
        /// и связывает <see cref="IApplicationDbContext"/> с тем же Scoped-экземпляром в рамках HTTP-запроса.
        /// </summary>
        public static IServiceCollection AddDatabase(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Глобальная настройка для драйвера базы данных PostgreSQL (Npgsql).
            // Отключаем старое (Legacy) поведение работы с датами. Это принудительно заставляет .NET помечать все даты, 
            // выгружаемые из колонок типа 'timestamp with time zone' (timestamptz), как DateTimeKind.Utc.
            // Исключает появление опасного типа 'DateTimeKind.Unspecified', который часто приводит к сдвигу времени на продакшене.
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", false);

            // Извлекаем строку подключения из файла конфигурации (appsettings.json)
            string? connectionString = configuration.GetConnectionString("DefaultConnection");

            // Регистрируем контекст базы данных Entity Framework Core в DI-контейнере.
            // По умолчанию AddDbContext регистрирует контекст как Scoped (один экземпляр на один HTTP-запрос).
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString));

            // Связываем интерфейс IApplicationDbContext с реальной реализацией ApplicationDbContext.
            // Используем фабричный метод фабрики, чтобы возвращать ТОТ ЖЕ самый экземпляр контекста (Scoped), 
            // который уже был создан выше (через AddDbContext), предотвращая создание дублирующих подключений в рамках одного запроса.
            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

            return services;
        }
    }
}
