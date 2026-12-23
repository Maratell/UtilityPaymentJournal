using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Net;
using UtilityPaymentJournal.Infrastructure.EF.Context;
using UtilityPaymentJournal.Infrastructure.EF.Entity.Authentication;
using UtilityPaymentJournal.Infrastructure.Identity;

namespace UtilityPaymentJournal.Common.Extensions
{
    /// <summary>
    /// Методы расширения для настройки аутентификации (ASP.NET Core Identity) и политик авторизации.
    /// </summary>
    public static class AuthExtensions
    {
        /// <summary>
        /// Регистрирует систему ASP.NET Core Identity, настраивает параметры безопасности Cookie-сессий
        /// и включает глобальную политику защиты по умолчанию (Secure by Default).
        /// </summary>
        public static IServiceCollection AddCustomAuth(this IServiceCollection services)
        {
            services
                .AddIdentityCoreConfiguration()
                .ConfigureCustomApplicationCookie()
                .AddFallbackAuthorizationPolicy();

            return services;
        }

        /// <summary>
        /// Регистрирует ASP.NET Core Identity: требования к паролям, защиту от брутфорса,
        /// хранилище EF Core, провайдеры токенов и фабрику утверждений (Claims).
        /// </summary>
        private static IServiceCollection AddIdentityCoreConfiguration(this IServiceCollection services)
        {
            // Внедряем систему ASP.NET Core Identity для управления пользователями, ролями и сессиями
            services.AddIdentity<User, Role>(options =>
            {
                // НАСТРОЙКИ СЛОЖНОСТИ ПАРОЛЯ (Password Requirements)
                // Облегченные настройки для удобства локальной разработки и тестирования
                options.Password.RequiredLength = 4;             // Минимальная длина пароля — 4 символа
                options.Password.RequireDigit = false;           // Отключаем обязательные цифры
                options.Password.RequireLowercase = false;       // Отключаем обязательные строчные буквы
                options.Password.RequireUppercase = false;       // Отключаем обязательные заглавные буквы
                options.Password.RequireNonAlphanumeric = false; // Отключаем спецсимволы
                options.Password.RequiredUniqueChars = 1;        // Минимальное количество уникальных символов в пароле

                // НАСТРОЙКИ БЛОКИРОВКИ АККАУНТА (User Lockout)
                // Защита от перебора паролей (Brute-Force атак)
                options.Lockout.AllowedForNewUsers = true;      // Включать блокировку для всех новых аккаунтов
                options.Lockout.MaxFailedAccessAttempts = 5;    // Блокировать учетную запись после 5 неудачных попыток входа
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15); // Время блокировки — 15 минут
            })
                // Указываем Identity использовать наш Entity Framework контекст для хранения таблиц пользователей и ролей
                .AddEntityFrameworkStores<ApplicationDbContext>()
                // Подключаем стандартные провайдеры токенов (нужны для генерации кодов сброса пароля, подтверждения Email и т.д.)
                .AddDefaultTokenProviders()
                // Подключаем кастомную фабрику утверждений (Claims). Она обогащает объект пользователя (ClaimsPrincipal) 
                // дополнительными данными при авторизации, которые затем доступны во всем приложении через HttpContext.
                .AddClaimsPrincipalFactory<UserProfileClaimsPrincipalFactory>();

            return services;
        }

        /// <summary>
        /// Настраивает параметры Cookie-сессии Identity: флаги безопасности (HttpOnly, SameSite, SecurePolicy),
        /// время жизни сессии и возврат честных HTTP-статусов 401/403 для API и Swagger вместо редиректов.
        /// </summary>
        private static IServiceCollection ConfigureCustomApplicationCookie(this IServiceCollection services)
        {
            // Настройка параметров Cookie-сессии, создаваемой системой Identity
            services.ConfigureApplicationCookie(options =>
            {
                // НАСТРОЙКИ СВОЙСТВ COOKIE (Cookie Policies & Security)
                options.LoginPath = "/account"; // Адрес перенаправления, если неавторизованный пользователь пытается открыть защищенную страницу
                options.Cookie.HttpOnly = true; // Флаг защиты от XSS-атак (Cross-Site Scripting): запрещает чтение куки через JavaScript скрипты
                options.Cookie.SameSite = SameSiteMode.Lax; // Защита от CSRF (Cross-Site Request Forgery): запрещает отправку куки при скрытых запросах со сторонних сайтов
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;// Подстраивает режим передачи куки под текущий запрос: если сайт открыт по http — кука идет без шифрования, если по https — с шифрованием

                // НАСТРОЙКИ ВРЕМЕНИ ЖИЗНИ СЕССИИ (Session Lifetime)
                options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // Срок действия сессии пользователя при его полной неактивности
                options.SlidingExpiration = true; // Автоматически продлевает сессию еще на 60 минут при каждом новом действии пользователя

                // ПЕРЕХВАТ СОБЫТИЙ КОНВЕЙЕРА БЕЗОПАСНОСТИ (Security Events & API Handlers)
                // Изменение поведения при ошибке 401 Unauthorized (Пользователь не залогинен)
                options.Events.OnRedirectToLogin = context =>
                {
                    // Разделяем поведение для классического фронтенда и API/Swagger.
                    // Если запрос идет на REST API или документацию, редирект не имеет смысла.
                    if (context.Request.Path.StartsWithSegments("/api") ||
                        context.Request.Path.StartsWithSegments("/swagger") ||
                        context.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        // Возвращаем честный HTTP-статус 401 Unauthorized, понятный для Swagger UI и AJAX-запросов
                        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    }
                    else
                    {
                        // Для обычных пользователей, переходящих по ссылкам в браузере, оставляем стандартный редирект на форму входа
                        context.Response.Redirect(context.RedirectUri);
                    }
                    return Task.CompletedTask;
                };

                // Изменение поведения при ошибке 403 Forbidden (Пользователь залогинен, но у него нет нужной роли/прав)
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api") ||
                        context.Request.Path.StartsWithSegments("/swagger"))
                    {
                        // Вместо редиректа возвращаем честный REST-статус 403 Forbidden
                        context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                    }
                    else
                    {
                        context.Response.Redirect(context.RedirectUri);
                    }
                    return Task.CompletedTask;
                };
            });

            return services;
        }

        /// <summary>
        /// Включает глобальную политику авторизации по умолчанию (Secure by Default),
        /// требующую аутентификации для всех эндпоинтов без атрибута [AllowAnonymous].
        /// </summary>
        private static IServiceCollection AddFallbackAuthorizationPolicy(this IServiceCollection services)
        {
            // Настройка политик авторизации
            services.AddAuthorization(options =>
            {
                // Включаем строгую глобальную политику защиты (Secure by Default).
                // Если над контроллером или эндпоинтом НЕ стоит атрибут [AllowAnonymous], 
                // система автоматически потребует от пользователя быть авторизованным для любого действия.
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            });

            return services;
        }
    }
}
