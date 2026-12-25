
using UtilityPaymentJournal.Common.Enumerations;

namespace UtilityPaymentJournal.Features.ComplaintBoard.ChangeStatus
{
    public partial class ChangeComplaintStatusHandler
    {
        [LoggerMessage(
            EventId = 2503,
            Level = LogLevel.Information,
            Message = "Запрос на точечное изменение статуса жалобы в БД. ID записи: {id}. Целевой статус: {newStatus}")]
        private static partial void LogComplaintStatusChangeRequested(ILogger<ChangeComplaintStatusHandler> logger, long id, ComplaintStatus newStatus);

        [LoggerMessage(
            EventId = 2511,
            Level = LogLevel.Warning,
            Message = "Операция прервана: жалоба с ID: {id} отсутствует в БД")]
        private static partial void LogComplaintNotFoundInDb(ILogger<ChangeComplaintStatusHandler> logger, long id);

        [LoggerMessage(
            EventId = 2507,
            Level = LogLevel.Information,
            Message = "Статус жалобы с ID: {id} успешно изменен в БД на {newStatus}")]
        private static partial void LogComplaintStatusChangedInDb(ILogger<ChangeComplaintStatusHandler> logger, long id, ComplaintStatus newStatus);

        [LoggerMessage(
        EventId = 2508,
        Level = LogLevel.Information,
        Message = "Событие ComplaintStatusChangedEvent ({oldStatus} -> {newStatus}) отправлено в очередь для жалобы ID: {id}")]
        private static partial void LogComplaintStatusChangedEventPublished(ILogger<ChangeComplaintStatusHandler> logger, long id, ComplaintStatus oldStatus, ComplaintStatus newStatus);
    }
}
