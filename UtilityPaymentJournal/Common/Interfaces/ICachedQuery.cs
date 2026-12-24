using MediatR;

namespace UtilityPaymentJournal.Common.Interfaces
{
    /// <summary>
    /// Маркерный интерфейс для запросов (Query), который сообщает конвейеру MediatR (Pipeline),
    /// что результат этого запроса нужно перехватить и сохранить в Redis.
    /// Наследуется от <see cref="IRequest{TResponse}"/>, поэтому заменяет его в сигнатуре Query.
    /// </summary>
    /// <typeparam name="TResponse">Тип возвращаемого ответа.</typeparam>
    public interface ICachedQuery<TResponse> : IRequest<TResponse>
    {
        /// <summary>
        /// Шаблон ключа для Redis без привязки к пользователю (например, "residences:all").
        /// Идентификатор текущего пользователя добавится автоматически внутри <c>CachingBehavior</c>.
        /// </summary>
        string CacheKey { get; }

        /// <summary>
        /// Индивидуальное время жизни записи в Redis (TTL). 
        /// Если не переопределено (null), конвейер MediatR применит стандартные 10 минут.
        /// </summary>
        TimeSpan? Expiration => null;
    }
}
