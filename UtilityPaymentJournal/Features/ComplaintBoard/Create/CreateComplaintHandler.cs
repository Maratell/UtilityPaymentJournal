using MassTransit;
using MediatR;
using UtilityPaymentJournal.Common.Interfaces;
using UtilityPaymentJournal.Features.ComplaintBoard.Events;
using UtilityPaymentJournal.Infrastructure.EF.Entity.ComplaintBoard;

namespace UtilityPaymentJournal.Features.ComplaintBoard.Create
{
    public partial class CreateComplaintHandler(
        IApplicationDbContext context,
        IPublishEndpoint publishEndpoint,
        ILogger<CreateComplaintHandler> logger) : IRequestHandler<CreateComplaintCommand, CreateComplaintResponse>
    {
        public async Task<CreateComplaintResponse> Handle(CreateComplaintCommand command, CancellationToken cancellationToken)
        {
            LogComplaintCreationRequested(logger, command.Title);
            Complaint entity = command.ToEntity();

            context.Complaints.Add(entity);

            await context.SaveChangesAsync(cancellationToken);
            LogComplaintCreatedInDb(logger, entity.Id);

            // Публикуем доменное событие в RabbitMQ для асинхронного распределения в профильную службу
            await publishEndpoint.Publish(new ComplaintCreatedEvent(
                entity.Id,
                entity.UtilityId,
                entity.UserId,
                entity.Title,
                entity.Description,
                entity.CreatedAt), cancellationToken);

            LogComplaintCreatedEventPublished(logger, entity.Id);
            return entity.ToResponse();
        }
    }
}
