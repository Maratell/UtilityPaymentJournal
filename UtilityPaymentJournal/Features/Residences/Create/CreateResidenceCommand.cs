using MediatR;
using UtilityPaymentJournal.Common.Interfaces;

namespace UtilityPaymentJournal.Features.Residences.Create
{
    /// <summary>
    /// Команда на создание нового объекта недвижимости (без поддержки кэша).
    /// </summary>
    /// <param name="Address">адрес недвижимости.</param>
    //public record CreateResidenceCommand(string Address) : IRequest<CreateResidenceResponse>;

    /// <summary>
    /// Команда на создание нового объекта недвижимости.
    /// После успешного сохранения в БД автоматически сбрасывает закэшированный список объектов пользователя.
    /// </summary>
    /// <param name="Address">Адрес недвижимости.</param>
    public record CreateResidenceCommand(string Address)
        : IRequest<CreateResidenceResponse>, ICacheInvalidatorCommand
    {
        public string[] CacheKeys => ["residences:all"];
    }
}
