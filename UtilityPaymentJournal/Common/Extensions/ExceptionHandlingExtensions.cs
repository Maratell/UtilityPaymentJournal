using UtilityPaymentJournal.Infrastructure.ExceptionHandling;

namespace UtilityPaymentJournal.Common.Extensions
{
    public static class ExceptionHandlingExtensions
    {
        /// <summary>
        /// Регистрирует стандартизированные ответы об ошибках (ProblemDetails) 
        /// и цепочку глобальных обработчиков исключений от узких к общему.
        /// </summary>
        public static IServiceCollection AddCustomExceptionHandling(this IServiceCollection services)
        {
            services.AddProblemDetails();

            // РЕГИСТРАЦИЯ ОБРАБОТЧИКОВ ИСКЛЮЧЕНИЙ (IExceptionHandler)
            // Порядок регистрации критически важен! Конвейер перехвата ошибок работает по принципу цепочки:
            // запрос идет сверху вниз. Как только один из хендлеров вернет true, обработка завершается.
            // Поэтому специфичные (узкие) ошибки ловим первыми, а универсальный GlobalExceptionHandler ВСЕГДА идет самым последним.
            services.AddExceptionHandler<IdentityValidationExceptionHandler>();  // Ошибки валидации ASP.NET Core Identity
            services.AddExceptionHandler<NotFoundExceptionHandler>(); // Ошибки отсутствия ресурсов (404)
            services.AddExceptionHandler<DatabaseExceptionHandler>(); // Сбои и исключения при работе с базой данных
            services.AddExceptionHandler<ValidationExceptionHandler>(); // Общие ошибки валидации моделей (FluentValidation и т.д.)
            services.AddExceptionHandler<GlobalExceptionHandler>(); // Корневой «улавливатель» для всех непредвиденных системных сбоев (500)

            return services;
        }
    }
}
