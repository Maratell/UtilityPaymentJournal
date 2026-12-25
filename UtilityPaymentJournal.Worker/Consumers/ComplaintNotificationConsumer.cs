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
    /// Второй независимый подписчик на событие смены статуса жалобы (демонстрация Pub/Sub в RabbitMQ).
    /// Формирует пользовательское уведомление для автора обращения на основе данных карточки.
    /// </summary>
    public partial class ComplaintNotificationConsumer(
        IApplicationDbContext dbContext,
        ILogger<ComplaintNotificationConsumer> logger) : IConsumer<ComplaintStatusChangedEvent>
    {
        public async Task Consume(ConsumeContext<ComplaintStatusChangedEvent> context)
        {
            ComplaintStatusChangedEvent message = context.Message;

            ComplaintNotification notification = new()
            {
                UserId = message.UserId,
                ComplaintId = message.ComplaintId,
                Title = $"Обновлён статус жалобы #{message.ComplaintId}",
                Message = $"Статус вашей заявки «{message.ComplaintTitle}» изменён на {message.NewStatus}.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            dbContext.ComplaintNotifications.Add(notification);
            await dbContext.SaveChangesAsync(context.CancellationToken);

            LogNotificationCreated(logger, message.ComplaintId, message.UserId);
        }
    }
}
