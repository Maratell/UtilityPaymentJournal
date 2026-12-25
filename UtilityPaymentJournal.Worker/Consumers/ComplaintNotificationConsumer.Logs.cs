using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityPaymentJournal.Worker.Consumers
{
    public partial class ComplaintNotificationConsumer
    {
        [LoggerMessage(
            EventId = 3301, 
            Level = LogLevel.Information,
            Message = "Сформировано уведомление по жалобе ID: {complaintId} для пользователя {userId}")]
        private static partial void LogNotificationCreated(
            ILogger<ComplaintNotificationConsumer> logger, long complaintId, string userId);
    }
}
