using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using UtilityPaymentJournal.Common.Interfaces;
using UtilityPaymentJournal.Infrastructure.Identity;

namespace UtilityPaymentJournal.Common.Behaviours
{
    /// <summary>
    /// Встраивается в конвейер обработки запросов MediatR (Pipeline Behavior) как промежуточное ПО (Middleware).
    /// Перехватывает запросы, реализующие <see cref="ICachedQuery{TResponse}"/>, и реализует паттерн Cache-Aside.
    /// </summary>
    public sealed class CachingBehavior<TRequest, TResponse>(
        IDistributedCache cache,
        ICurrentUserService currentUserService,
        CacheJsonOptions jsonOptions,
        ILogger<CachingBehavior<TRequest, TResponse>> logger)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : ICachedQuery<TResponse>
    {
        /// <summary>
        /// Стандартное время жизни записи в Redis (TTL), если в конкретном Query не задано другое.
        /// </summary>
        private static readonly TimeSpan DefaultExpiration = TimeSpan.FromMinutes(10);

        /// <summary>
        /// Поведение конвейера MediatR для прозрачного кэширования ответов в Redis с привязкой к текущему пользователю.
        /// Особенности реализации:
        /// 1. Изоляция данных: ключи формируются с префиксом userId (u:{userId}:{CacheKey}), анонимные запросы идут напрямую в БД.
        /// 2. Оптимизация памяти: работа с UTF-8 байтами (GetAsync/SetAsync) вместо строк исключает лишние аллокации в куче, 
        ///    сохраняя при этом стандартный JSON-формат в самом Redis и поддержку кастомных конвертеров (CacheJsonOptions).
        /// 3. Отказоустойчивость (Graceful Degradation): ошибки сети или временная недоступность контейнера Redis перехватываются 
        ///    и логируются, позволяя приложению штатно получить данные из основной БД без падения запроса.
        /// </summary>
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            var userId = currentUserService.UserId;

            // Если запрос анонимный, не используем кэш и сразу передаем управление дальше в БД
            if (string.IsNullOrEmpty(userId))
            {
                return await next();
            }

            // Формируем изолированный ключ для конкретного пользователя (дублируем логику фильтра IUserOwned)
            var fullCacheKey = $"u:{userId}:{request.CacheKey}";
            var requestName = typeof(TRequest).Name;

            // ШАГ 1: Безопасно читаем байты из Redis. При сбое кэша вернется null и выполнится запрос в БД
            var cachedBytes = await GetFromCacheSafeAsync(fullCacheKey, cancellationToken);
            if (cachedBytes is { Length: > 0 })
            {
                CachingBehaviorLogs.LogCacheHit(logger, requestName, fullCacheKey);
                return JsonSerializer.Deserialize<TResponse>(cachedBytes, jsonOptions.SerializerOptions)!;
            }

            // ШАГ 2 (Cache MISS): Передаем управление дальше по конвейеру MediatR в реальный QueryHandler -> PostgreSQL
            CachingBehaviorLogs.LogCacheMiss(logger, requestName, fullCacheKey);
            var response = await next();

            // ШАГ 3: Безопасно сохраняем непустой ответ в Redis в виде UTF-8 байтов
            if (response is not null)
            {
                var bytes = JsonSerializer.SerializeToUtf8Bytes(response, jsonOptions.SerializerOptions);
                var expiration = request.Expiration ?? DefaultExpiration;

                await SetToCacheSafeAsync(fullCacheKey, bytes, expiration, cancellationToken);
            }

            return response;
        }

        /// <summary>
        /// Безопасно извлекает сырые UTF-8 байты из Redis.
        /// При сетевых сбоях или падении контейнера Redis логирует предупреждение и возвращает <c>null</c>, 
        /// позволяя конвейеру продолжить работу через основную БД. Исключения отмены запроса пробрасываются дальше.
        /// </summary>
        private async Task<byte[]?> GetFromCacheSafeAsync(string key, CancellationToken ct)
        {
            try
            {
                return await cache.GetAsync(key, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                CachingBehaviorLogs.LogCacheReadError(logger, ex, key);
                return null;
            }
        }

        /// <summary>
        /// Безопасно сохраняет сериализованные UTF-8 байты в Redis с заданным временем жизни (TTL).
        /// Ошибки записи перехватываются и логируются без прерывания основного запроса, так как данные из БД уже получены.
        /// </summary>
        private async Task SetToCacheSafeAsync(string key, byte[] value, TimeSpan expiration, CancellationToken ct)
        {
            try
            {
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration
                };
                await cache.SetAsync(key, value, options, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                CachingBehaviorLogs.LogCacheWriteError(logger, ex, key);
            }
        }
    }
}

//public async Task<TResponse> Handle(
//    TRequest request,
//    RequestHandlerDelegate<TResponse> next,
//    CancellationToken cancellationToken)
//{
//    var userId = currentUserService.UserId;

//    // Если запрос анонимный, не используем кэш и сразу передаем управление дальше в БД
//    if (string.IsNullOrEmpty(userId))
//    {
//        return await next();
//    }

//    // Формируем изолированный ключ для конкретного пользователя (дублируем логику фильтра IUserOwned)
//    var fullCacheKey = $"u:{userId}:{request.CacheKey}";
//    var requestName = typeof(TRequest).Name;

//    // ШАГ 1: Проверяем наличие готового ответа в Redis
//    var cachedData = await cache.GetStringAsync(fullCacheKey, cancellationToken);
//    if (!string.IsNullOrEmpty(cachedData))
//    {
//        CachingBehaviorLogs.LogCacheHit(logger, requestName, fullCacheKey);
//        return JsonSerializer.Deserialize<TResponse>(cachedData, jsonOptions.SerializerOptions)!;
//    }

//    // ШАГ 2 (Cache MISS): Передаем управление дальше по конвейеру MediatR в реальный QueryHandler -> PostgreSQL
//    CachingBehaviorLogs.LogCacheMiss(logger, requestName, fullCacheKey);
//    var response = await next();

//    // ШАГ 3: Сохраняем полученный из БД ответ в Redis
//    var options = new DistributedCacheEntryOptions
//    {
//        AbsoluteExpirationRelativeToNow = request.Expiration ?? DefaultExpiration
//    };

//    await cache.SetStringAsync(
//        fullCacheKey,
//        JsonSerializer.Serialize(response, jsonOptions.SerializerOptions),
//        options,
//        cancellationToken);

//    return response;
//}
