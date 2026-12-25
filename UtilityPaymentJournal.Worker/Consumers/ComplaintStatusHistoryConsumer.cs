using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilityPaymentJournal.Common.Interfaces;
using UtilityPaymentJournal.Features.ComplaintBoard.Events;
using UtilityPaymentJournal.Infrastructure.EF.Context;
using UtilityPaymentJournal.Infrastructure.EF.Entity.ComplaintBoard;

namespace UtilityPaymentJournal.Worker.Consumers
{
    /// <summary>
    /// Подписчик на событие смены статуса жалобы: фиксирует каждый переход карточки между колонками канбан-доски.
    /// </summary>
    public partial class ComplaintStatusHistoryConsumer(
        IApplicationDbContext dbContext,
        ILogger<ComplaintStatusHistoryConsumer> logger) : IConsumer<ComplaintStatusChangedEvent>
    {
        public async Task Consume(ConsumeContext<ComplaintStatusChangedEvent> context)
        {
            ComplaintStatusChangedEvent message = context.Message;

            ComplaintStatusHistory historyEntry = new()
            {
                ComplaintId = message.ComplaintId,
                FromStatus = message.OldStatus,
                ToStatus = message.NewStatus,
                Note = $"Карточка перемещена: {message.OldStatus} -> {message.NewStatus}",
                ChangedAt = message.ChangedAt
            };

            dbContext.ComplaintStatusHistories.Add(historyEntry);
            await dbContext.SaveChangesAsync(context.CancellationToken);

            LogHistoryRecorded(logger, message.ComplaintId, message.OldStatus, message.NewStatus);
        }
    }
}
