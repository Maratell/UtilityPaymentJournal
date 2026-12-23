using Microsoft.AspNetCore.Localization;
using System.Globalization;

namespace UtilityPaymentJournal.Common.Extensions
{
    public static class LocalizationExtensions
    {
        /// <summary>
        // Настройка локализации приложения (для корректной работы чисел с плавающей точкой)
        // Мы принудительно заставляем сервер использовать точку '.' вместо запятой ',' как разделитель в дробных числах.
        // Это критически важно для работы API, чтобы JSON-запросы с децимал/флоат значениями (например, 10.5) не падали с ошибками парсинга.
        /// </summary>
        public static IServiceCollection AddCustomLocalization(this IServiceCollection services)
        {
            services.Configure<RequestLocalizationOptions>(options =>
            {
                CultureInfo[] supportedCultures = new[] { new CultureInfo("ru-RU") };

                // Говорим серверу: форматы дат и строк оставляем русскими, 
                // но парсинг чисел (NumberFormat) делаем инвариантным (всегда с точкой '.')
                foreach (CultureInfo culture in supportedCultures)
                {
                    culture.NumberFormat.NumberDecimalSeparator = ".";
                    culture.NumberFormat.CurrencyDecimalSeparator = ".";
                }

                options.DefaultRequestCulture = new RequestCulture("ru-RU");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });

            return services;
        }
    }
}
