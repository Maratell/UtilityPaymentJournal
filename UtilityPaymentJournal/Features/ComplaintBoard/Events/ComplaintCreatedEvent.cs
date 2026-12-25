namespace UtilityPaymentJournal.Features.ComplaintBoard.Events
{
    /// <summary>
    /// Событие, публикуемое в брокер сообщений сразу после создания новой карточки жалобы.
    /// Используется фоновым обработчиком для авто-диспетчеризации в профильную службу и расчёта дедлайна.
    /// </summary>
    /// <param name="ComplaintId">Уникальный идентификатор созданной жалобы.</param>
    /// <param name="UtilityId">Идентификатор коммунальной услуги, к которой относится проблема.</param>
    /// <param name="UserId">Идентификатор жильца, создавшего обращение.</param>
    /// <param name="Title">Заголовок жалобы (анализируется на наличие аварийных ключевых слов).</param>
    /// <param name="Description">Подробное описание проблемы.</param>
    /// <param name="CreatedAt">Дата и время создания карточки (UTC).</param>
    public record ComplaintCreatedEvent(
        long ComplaintId,
        long UtilityId,
        string UserId,
        string Title,
        string Description,
        DateTime CreatedAt);
}
