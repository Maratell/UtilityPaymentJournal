namespace UtilityPaymentJournal.Common.Interfaces
{
    /// <summary>
    /// Маркерный интерфейс для команд (Command), который сообщает конвейеру MediatR,
    /// что после успешного выполнения этой команды необходимо очистить указанные ключи в Redis.
    /// </summary>
    public interface ICacheInvalidatorCommand
    {
        /// <summary>
        /// Список ключей кэша (без префикса пользователя), которые станут неактуальными 
        /// после выполнения команды и должны быть удалены из Redis.
        /// </summary>
        string[] CacheKeys { get; }
    }
}
