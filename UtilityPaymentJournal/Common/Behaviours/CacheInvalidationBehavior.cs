using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using UtilityPaymentJournal.Common.Interfaces;
using UtilityPaymentJournal.Infrastructure.Identity;

namespace UtilityPaymentJournal.Common.Behaviours
{
    /// <summary>
    /// Встраивается в конвейер обработки команд MediatR (Pipeline Behavior).
    /// Перехватывает команды с <see cref="ICacheInvalidatorCommand"/> и очищает устаревшие ключи в Redis после записи в БД.
    /// </summary>
    public sealed class CacheInvalidationBehavior<TRequest, TResponse>(
        IDistributedCache cache,
        ICurrentUserService currentUserService,
        ILogger<CacheInvalidationBehavior<TRequest, TResponse>> logger)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : ICacheInvalidatorCommand
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            // ШАГ 1: Сначала выполняем команду в PostgreSQL.
            // Если возникнет ошибка, исключение прервет метод и валидный кэш не удалится.
            var response = await next();

            // ШАГ 2: После успешного сохранения в БД удаляем устаревшие ключи текущего пользователя из Redis
            var userId = currentUserService.UserId;
            if (!string.IsNullOrEmpty(userId))
            {
                var requestName = typeof(TRequest).Name;

                foreach (var key in request.CacheKeys)
                {
                    var fullCacheKey = $"u:{userId}:{key}";
                    await cache.RemoveAsync(fullCacheKey, cancellationToken);
                    CacheInvalidationBehaviorLogs.LogCacheInvalidated(logger, requestName, fullCacheKey);
                }
            }

            return response;
        }
    }
}
