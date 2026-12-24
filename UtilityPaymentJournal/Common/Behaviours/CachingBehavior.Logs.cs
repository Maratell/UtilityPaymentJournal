namespace UtilityPaymentJournal.Common.Behaviours
{
    /// <summary>
    /// Выделенный не-generic класс для Source Generators логирования ([LoggerMessage]),
    /// так как генератор .NET не поддерживает размещение [LoggerMessage] непосредственно внутри generic-типов.
    /// </summary>
    internal static partial class CachingBehaviorLogs
    {
        [LoggerMessage(
            EventId = 9001,
            Level = LogLevel.Information,
            Message = "Redis Cache HIT для запроса {requestName}. Ключ: {cacheKey}")]
        public static partial void LogCacheHit(ILogger logger, string requestName, string cacheKey);

        [LoggerMessage(
            EventId = 9002,
            Level = LogLevel.Information,
            Message = "Redis Cache MISS для запроса {requestName}. Загрузка из БД по ключу: {cacheKey}")]
        public static partial void LogCacheMiss(ILogger logger, string requestName, string cacheKey);

        [LoggerMessage(
            EventId = 9003,
            Level = LogLevel.Warning,
            Message = "Ошибка чтения из Redis по ключу: {cacheKey}. Запрос перенаправлен в БД")]
        public static partial void LogCacheReadError(ILogger logger, Exception ex, string cacheKey);

        [LoggerMessage(
            EventId = 9004,
            Level = LogLevel.Warning,
            Message = "Ошибка записи в Redis по ключу: {cacheKey}")]
        public static partial void LogCacheWriteError(ILogger logger, Exception ex, string cacheKey);
    }
}
