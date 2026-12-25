using MassTransit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilityPaymentJournal.Common.Enumerations;
using UtilityPaymentJournal.Common.Interfaces;
using UtilityPaymentJournal.Features.ComplaintBoard.Events;
using UtilityPaymentJournal.Infrastructure.EF.Entity.ComplaintBoard;

namespace UtilityPaymentJournal.Worker.Consumers
{
    /// <summary>
    /// Обработчик события создания новой жалобы.
    /// Создаёт первичную запись о назначении заявки в общую диспетчерскую службу со стандартным сроком выполнения.
    /// </summary>
    public partial class ComplaintCreatedConsumer(
        IApplicationDbContext dbContext,
        ILogger<ComplaintCreatedConsumer> logger) : IConsumer<ComplaintCreatedEvent>
    {
        /// <summary>
        /// Стандартный нормативный срок обработки новой заявки по умолчанию (24 часа).
        /// </summary>
        private const int DefaultResolutionHours = 24;

        public async Task Consume(ConsumeContext<ComplaintCreatedEvent> context)
        {
            ComplaintCreatedEvent message = context.Message;
            LogEventReceived(logger, message.ComplaintId);

            // Защита от повторной обработки (идемпотентность при ретраях брокера)
            bool alreadyAssigned = await dbContext.ComplaintAssignments
                .AnyAsync(a => a.ComplaintId == message.ComplaintId, context.CancellationToken);

            if (alreadyAssigned)
            {
                LogAlreadyAssigned(logger, message.ComplaintId);
                return;
            }

            // Все доступные данные берём из карточки, остальные параметры заполняем значениями по умолчанию
            ComplaintAssignment assignment = new()
            {
                ComplaintId = message.ComplaintId,
                AssignedDepartment = ServiceDepartment.GeneralDispatch,
                Urgency = UrgencyLevel.Normal,
                DeadlineAt = message.CreatedAt.AddHours(DefaultResolutionHours),
                AssignedAt = DateTime.UtcNow
            };

            dbContext.ComplaintAssignments.Add(assignment);
            await dbContext.SaveChangesAsync(context.CancellationToken);

            LogAssignmentSaved(logger, message.ComplaintId, assignment.DeadlineAt);
        }
    }
}
