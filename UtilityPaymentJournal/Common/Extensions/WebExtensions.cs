using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UtilityPaymentJournal.Common.Constants;
using UtilityPaymentJournal.Common.Interfaces;
using UtilityPaymentJournal.Infrastructure.JsonConverters;

namespace UtilityPaymentJournal.Common.Extensions
{
    public static class WebExtensions
    {
        /// <summary>
        /// Регистрирует веб-слой приложения: контроллеры и Views, JSON-конвертеры,
        /// EndpointsApiExplorer и глобальную защиту от CSRF.
        /// </summary>
        public static IServiceCollection AddWebPresentation(this IServiceCollection services)
        {
            services
                .AddMvcWithJson()
                .AddAntiforgeryProtection()
                .AddEndpointsApiExplorer();

            return services;
        }

        /// <summary>
        /// Настраивает MVC-контроллеры, Razor-представления с глобальным фильтром CSRF-защиты 
        /// и кастомные UTC-конвертеры сериализации JSON.
        /// </summary>
        private static IServiceCollection AddMvcWithJson(this IServiceCollection services)
        {
            // Подключаем поддержку контроллеров и Razor-страниц (Views) с глобальной конфигурацией фильтров
            services.AddControllersWithViews(options =>
            {
                // Глобальный фильтр автоматической проверки CSRF / Antiforgery токенов.
                // Он автоматически защищает все изменяющие методы (POST, PUT, PATCH, DELETE) во всем проекте,
                // избавляя от необходимости вручную расставлять [ValidateAntiForgeryToken] над каждым эндпоинтом.
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            // Локальная функция для единой настройки конвертеров дат
            static void ConfigureCustomConverters(JsonSerializerOptions options)
            {
                options.Converters.Add(new UtcDateTimeJsonConverter());
                options.Converters.Add(new NullableUtcDateTimeJsonConverter());
            }

            // 1. Настраиваем JSON для кэша (Redis)
            var cacheJsonOptions = new CacheJsonOptions();
            ConfigureCustomConverters(cacheJsonOptions.SerializerOptions);
            services.AddSingleton(cacheJsonOptions);

            // 2. Настраиваем JSON для контроллеров API
            services.AddControllers()
                .AddJsonOptions(options => ConfigureCustomConverters(options.JsonSerializerOptions));

            return services;
        }

        /// <summary>
        /// Настраивает заголовок проверки Antiforgery-токена для защиты от CSRF-атак.
        /// </summary>
        private static IServiceCollection AddAntiforgeryProtection(this IServiceCollection services)
        {
            // Настраиваем глобальный механизм защиты от межсайтовой подделки запросов (CSRF)
            services.AddAntiforgery(options =>
            {
                // Сервер строго завязан на развернутую константу безопасности.
                // Имя заголовка (AntiforgerySecurityConstants.AntiforgeryHeaderName)
                // полностью синхронизировано со Swagger-фильтром и фронтендом.
                options.HeaderName = AntiforgerySecurityConstants.AntiforgeryHeaderName;
            });

            return services;
        }
    }
}
