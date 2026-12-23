using UtilityPaymentJournal.Infrastructure.Identity;
using UtilityPaymentJournal.Infrastructure.Middlewares;

namespace UtilityPaymentJournal.Common.Extensions
{
    public static class UserContextExtensions
    {
        /// <summary>
        /// Регистрирует доступ к HttpContext, сервис получения данных о текущем авторизованном пользователе 
        /// и middleware для обогащения логов его идентификатором.
        /// </summary>
        public static IServiceCollection AddCurrentUserContext(this IServiceCollection services)
        {
            // Сервис для получения данных о текущем залогиненном пользователе (ID, Имя, Роли) в любом слое приложения
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            // Регистрация кастомного Middleware, которое внедряет ID текущего пользователя в контекст логирования (Serilog + Seq).
            // Зарегистрировано как Scoped, так как оно зависит от HttpContext конкретного входящего запроса.
            services.AddScoped<UserLoggingMiddleware>();

            // Системный сервис ASP.NET Core, позволяющий получать доступ к HttpContext (и Claims пользователя) 
            // внутри обычных классов, сервисов или слоев данных, где HttpContext недоступен напрямую.
            // Метод расширения автоматически регистрирует данный компонент как Singleton в DI-контейнере.
            services.AddHttpContextAccessor();

            return services;
        }
    }
}
