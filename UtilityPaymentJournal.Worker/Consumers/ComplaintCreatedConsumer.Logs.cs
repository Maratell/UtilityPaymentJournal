using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityPaymentJournal.Worker.Consumers
{
    public partial class ComplaintCreatedConsumer
    {
        [LoggerMessage(
            EventId = 3101, 
            Level = LogLevel.Information,
            Message = "Получено событие ComplaintCreatedEvent для жалобы ID: {complaintId}")]
        private static partial void LogEventReceived(ILogger<ComplaintCreatedConsumer> logger, long complaintId);

        [LoggerMessage(
            EventId = 3102, 
            Level = LogLevel.Warning,
            Message = "Назначение для жалобы ID: {complaintId} уже существует. Пропуск дубликата.")]
        private static partial void LogAlreadyAssigned(ILogger<ComplaintCreatedConsumer> logger, long complaintId);

        [LoggerMessage(
            EventId = 3103, 
            Level = LogLevel.Information,
            Message = "Создано назначение по умолчанию для жалобы ID: {complaintId} (дедлайн: {deadlineAt:u})")]
        private static partial void LogAssignmentSaved(
            ILogger<ComplaintCreatedConsumer> logger, long complaintId, DateTime deadlineAt);
    }
}
