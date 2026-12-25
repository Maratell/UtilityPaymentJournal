using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityPaymentJournal.Worker.Consumers
{
    public partial class ComplaintStatusHistoryConsumer
    {
        [LoggerMessage(
            EventId = 3201, 
            Level = LogLevel.Information,
            Message = "Записана история перемещения жалобы ID: {complaintId} ({oldStatus} -> {newStatus})")]
        private static partial void LogHistoryRecorded(
            ILogger<ComplaintStatusHistoryConsumer> logger, long complaintId, object oldStatus, object newStatus);
    }
}
