using UtilityPaymentJournal.Common.Enumerations;

namespace UtilityPaymentJournal.Features.ComplaintBoard.Events
{
    /// <summary>
    /// Событие, публикуемое в брокер сообщений при перемещении карточки жалобы между колонками канбан-доски.
    /// Обрабатывается по паттерну Pub/Sub сразу несколькими подписчиками (запись истории переходов и уведомление жильца).
    /// </summary>
    /// <param name="ComplaintId">Уникальный идентификатор жалобы.</param>
    /// <param name="UserId">Идентификатор автора жалобы (получателя уведомления).</param>
    /// <param name="ComplaintTitle">Заголовок жалобы для формирования понятного текста уведомления.</param>
    /// <param name="OldStatus">Предыдущий статус (колонка, из которой переместили карточку).</param>
    /// <param name="NewStatus">Новый статус (колонка, в которую переместили карточку).</param>
    /// <param name="ChangedAt">Дата и время изменения статуса (UTC).</param>
    public record ComplaintStatusChangedEvent(
        long ComplaintId,
        string UserId,
        string ComplaintTitle,
        ComplaintStatus OldStatus,
        ComplaintStatus NewStatus,
        DateTime ChangedAt);
}
