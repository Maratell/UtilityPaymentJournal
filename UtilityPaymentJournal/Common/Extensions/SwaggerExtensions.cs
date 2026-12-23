using Microsoft.AspNetCore.Antiforgery;
using Microsoft.OpenApi;
using UtilityPaymentJournal.Infrastructure.Filters;

namespace UtilityPaymentJournal.Common.Extensions
{
    /// <summary>
    /// Методы расширения для настройки генерации OpenAPI/Swagger документации.
    /// </summary>
    public static class SwaggerExtensions
    {
        /// <summary>
        /// Регистрирует генератор Swagger с кастомным фильтром CSRF-токенов, 
        /// уникальными именами схем для вложенных классов и корректным маппингом системных типов.
        /// </summary>
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            // Конфигурация генератора документации Swagger
            services.AddSwaggerGen(options =>
            {
                // Подключаем кастомный фильтр операций. 
                // Он автоматически добавит поле ввода CSRF-токена (AntiforgerySecurityConstants.AntiforgeryHeaderName) для всех защищенных методов.
                options.OperationFilter<SwaggerAntiforgeryFilter>();

                // Решает конфликт одинаковых имен классов из разных пространств имен (например, вложенных классов Item).
                // По умолчанию Swagger использует только имя класса, из-за чего одинаковые имена вызывают ошибку компиляции спецификации.
                // Данная лямбда заменяет имена на полные (FullName), превращая системный разделитель вложенности "+" в читаемый символ "_".
                options.CustomSchemaIds(type => type.FullName?.Replace("+", "_"));

                // Говорим Swagger корректно отображать системный тип CancellationToken как пустой объект,
                // чтобы он не засорял интерфейс Swagger UI внутренними свойствами токена отмены в каждом запросе.
                options.MapType<CancellationToken>(() => new OpenApiSchema
                {
                    Type = JsonSchemaType.Object
                });

                // Явно указываем спецификации Swagger, как отображать DateTime в формате ISO (строка с date-time)
                options.MapType<DateTime>(() => new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Format = "date-time"
                });

                // Аналогично настраиваем отображение для Nullable-типа DateTime?
                options.MapType<DateTime?>(() => new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Format = "date-time",
                });
            });

            return services;
        }

        /// <summary>
        /// Включает Swagger UI, автоматический редирект со страницы <c>/swagger</c> 
        /// и вспомогательный эндпоинт <c>/api/xsrf-token</c> исключительно в среде разработки (Development).
        /// </summary>
        public static WebApplication UseSwaggerDocumentation(this WebApplication app)
        {
            // Данный блок кода выполняется исключительно в режиме отладки и разработки. Полностью вырезается на Production.
            if (app.Environment.IsDevelopment())
            {
                // Включаем генерацию JSON-документации API
                app.UseSwagger();

                // Настраиваем графический интерактивный интерфейс Swagger UI
                app.UseSwaggerUI(options =>
                {
                    // Указываем путь к сгенерированному файлу спецификации OpenAPI
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");

                    // Для удобства разработки: Swagger сохраняет введенные токены авторизации и куки при обновлении страницы (F5)
                    options.EnablePersistAuthorization();
                });

                // Вспомогательный Minimal API эндпоинт для автоматического редиректа: 
                // при вводе в адресную строку просто "/swagger", приложение мгновенно перенаправляет 
                // разработчика на полноценную страницу графического интерфейса "/swagger/index.html".
                // Разрешаем анонимный доступ (.AllowAnonymous), чтобы глобальная FallbackPolicy безопасности не блокировала UI.
                app.MapGet("/swagger", (HttpContext context) =>
                {
                    context.Response.Redirect("/swagger/index.html");
                }).AllowAnonymous();

                // Специальный вспомогательный Minimal API эндпоинт для генерации и получения CSRF-токена безопасности.
                // Из него мы копируем текстовое значение токена и вставляем его в поле RequestVerificationToken в Swagger UI,
                // чтобы успешно тестировать изменяющие данные методы (POST, PUT, DELETE), защищенные фильтром AutoValidate.
                // Доступен анонимно, так как без этого токена невозможно выполнить даже метод входа в систему (SignIn).
                app.MapGet("/api/xsrf-token", (HttpContext context, Microsoft.AspNetCore.Antiforgery.IAntiforgery antiforgery) =>
                {
                    Microsoft.AspNetCore.Antiforgery.AntiforgeryTokenSet tokens = antiforgery.GetAndStoreTokens(context);
                    return Results.Ok(new { token = tokens.RequestToken });
                })
                .WithName("GetXsrfToken")
                .AllowAnonymous();
            }

            return app;
        }
    }
}
