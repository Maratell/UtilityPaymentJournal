using System.Text.Json;

namespace UtilityPaymentJournal.Common.Interfaces
{
    /// <summary>
    /// Обертка над настройками JsonSerializerOptions для слоя кэширования,
    /// чтобы Redis использовал те же кастомные конвертеры дат, что и Web API.
    /// </summary>
    public sealed class CacheJsonOptions
    {
        public JsonSerializerOptions SerializerOptions { get; } = new(JsonSerializerDefaults.Web);
    }
}
