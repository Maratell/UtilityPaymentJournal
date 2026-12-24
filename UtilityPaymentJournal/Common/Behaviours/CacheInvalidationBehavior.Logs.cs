namespace UtilityPaymentJournal.Common.Behaviours
{
    /// <summary>
    /// Выделенный не-generic класс для Source Generators логирования ([LoggerMessage]) при сбросе кэша,
    /// так как генератор .NET не поддерживает размещение [LoggerMessage] непосредственно внутри generic-типов.
    /// </summary>
    internal static partial class CacheInvalidationBehaviorLogs
    {
        [LoggerMessage(
            EventId = 9003,
            Level = LogLevel.Information,
            Message = "Redis Cache INVALIDATED после команды {requestName}. Удален ключ: {cacheKey}")]
        public static partial void LogCacheInvalidated(ILogger logger, string requestName, string cacheKey);
    }
}
