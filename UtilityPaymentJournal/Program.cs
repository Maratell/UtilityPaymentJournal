using UtilityPaymentJournal.Common.Extensions;
using UtilityPaymentJournal.Infrastructure.EF.Extensions;
using UtilityPaymentJournal.Infrastructure.Middlewares;

// Инициализируем базовый сборщик (Builder) веб-приложения.
// Он отвечает за загрузку файлов конфигурации (appsettings.json), настройку логирования,
// параметров веб-сервера Kestrel и регистрацию всех зависимостей (Dependency Injection).
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddCustomLocalization()
    .AddTelemetry()
    .AddCustomExceptionHandling()
    .AddWebPresentation()
    .AddApplicationPipeline()
    .AddCurrentUserContext()
    .AddDatabase(builder.Configuration)
    .AddRedisCaching(builder.Configuration)
    .AddMessageBroker(builder.Configuration)
    .AddCustomAuth()
    .AddSwaggerDocumentation()
    .AddFeatureModules(builder.Configuration);

builder.Host.AddCustomLogging();

WebApplication app = builder.Build();

// Перехватывает необработанные исключения из всего конвейера и преобразует их в ProblemDetails через цепочку IExceptionHandler
app.UseExceptionHandler();

// Логирует итоговый HTTP-запрос, время выполнения и финальный статус-код (с привязкой к UserId) в Serilog/Seq
app.UseCustomRequestLogging();

// Данный блок настроек безопасности активируется только при работе приложения на реальном сервере (Production)
if (!app.Environment.IsDevelopment())
{
    // Активирует протокол безопасности HTTP Strict Transport Security (HSTS).
    // Принудительно заставляет браузеры клиентов взаимодействовать с нашим сайтом исключительно по защищенному протоколу HTTPS,
    // защищая от атак типа Man-in-the-Middle (MITM) и перехвата незашифрованного трафика.
    app.UseHsts();
}

// Подключает Swagger UI, редирект /swagger и dev-эндпоинт /api/xsrf-token (только в режиме Development)
app.UseSwaggerDocumentation();

// Применяем настройки локализации (наша инвариантная точка '.' в числах будет работать для всех входящих запросов)
app.UseRequestLocalization();

// Автоматически перенаправляет все незащищенные HTTP-запросы на безопасный протокол HTTPS
//app.UseHttpsRedirection();

// Разрешаем раздачу статических файлов (CSS, JS, картинки) из папки wwwroot для Razor-страниц
app.UseStaticFiles();

// Включаем сопоставление маршрутов (Routing) — соотносит URL запроса с конкретным эндпоинтом приложения
app.UseRouting();

// СИСТЕМА БЕЗОПАСНОСТИ (Identity Pipeline)
// Важно: Порядок вызовов строго зафиксирован!
app.UseAuthentication(); // 1. Аутентификация: Проверяем куки/токены и определяем, КЕМ является пользователь
app.UseAuthorization();  // 2. Авторизация: Проверяем, КАКИЕ права и роли есть у этого распознанного пользователя

// Создаем эндпоинт, по которому Swagger UI скачивает файл разметки (swagger.json).
// Метод .AllowAnonymous() строго необходим, чтобы этот файл открывался без ввода логина и пароля.
// Если его не написать, наша глобальная защита заблокирует этот JSON, и сам интерфейс Swagger просто не загрузится.
app.MapSwagger("/swagger/{documentName}/swagger.json").AllowAnonymous();

// Открывает адрес /metrics для сбора данных Prometheus
app.MapPrometheusScrapingEndpoint().AllowAnonymous();

// МОНИТОРИНГ И ЛОГИРОВАНИЕ
// Подключаем наше кастомное Middleware для обогащения логов.
// Оно стоит ПОСЛЕ авторизации, поэтому система Identity уже расшифровала куку и мы можем достать ID пользователя.
app.UseMiddleware<UserLoggingMiddleware>();

// Маппим API-контроллеры: это позволяет атрибутам [Route(...)] и [HttpPost]/[HttpGet] на эндпоинтах работать на 100% правильно
app.MapControllers();

// Настраиваем классический шаблон маршрутизации по умолчанию для Razor-страниц (MVC UI).
// Если пользователь откроет корень сайта, его автоматически направит на AccountController и эндпоинт Index.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Index}/{id?}");

// Применяет неприменённые миграции EF Core к базе данных и заполняет её начальными данными при старте приложения
await app.ApplyMigrationsAndSeedAsync();

// Главный терминальный компонент приложения. Запускает веб-сервер Kestrel, 
// открывает сетевые порты и переводит приложение в режим бесконечного ожидания 
// и обработки входящих HTTP-запросов только после успешного наката миграций.
// Полностью блокирует дальнейший поток выполнения.
await app.RunAsync();

#region ТЕСТИРОВАНИЕ: Доступ к сборке для интеграционных тестов

namespace UtilityPaymentJournal
{
    // По умолчанию компилятор делает класс Program внутренним (internal).
    // Данный partial-класс принудительно делает его публичным (public).
    // Это строго необходимо, чтобы тестовый проект (xUnit/NUnit) мог увидеть сборку приложения 
    // через WebApplicationFactory<Program> и запускать полноценные интеграционные тесты.
    public partial class Program { }
}

#endregion



