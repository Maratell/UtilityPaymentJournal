namespace UtilityPaymentJournal.Common.Interfaces
{
    /// <summary>
    /// Контракт модуля бизнес-фичи в рамках Vertical Slice Architecture.
    /// Позволяет каждой фиче изолированно регистрировать свои зависимости и маршруты.
    /// </summary>
    public interface IFeatureModule
    {
        /// <summary>
        /// Регистрирует сервисы, репозитории и настройки, относящиеся только к этой фиче.
        /// Вызывается автоматически при старте приложения через <c>AddFeatureModules()</c>.
        /// </summary>
        static abstract void AddServices(IServiceCollection services, IConfiguration config);
    }
}
