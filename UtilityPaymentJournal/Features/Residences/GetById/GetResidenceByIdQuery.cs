using MediatR;
using UtilityPaymentJournal.Common.Interfaces;

namespace UtilityPaymentJournal.Features.Residences.GetById
{
    /// <summary>
    /// Запрос на получение развернутых деталей одной записи объекта недвижимости (без поддержки кэша).
    /// </summary>
    /// <param name="Id">Уникальный идентификатор запрашиваемого объекта недвижимости.</param>
    //public record GetResidenceByIdQuery(long Id) : IRequest<GetResidenceByIdResponse>;

    /// <summary>
    /// Запрос на получение развернутых деталей одной записи объекта недвижимости.
    /// Кэшируется в Redis по персональному ключу "u:{userId}:residences:{Id}".
    /// </summary>
    /// <param name="Id">Уникальный идентификатор запрашиваемого объекта недвижимости.</param>
    public record GetResidenceByIdQuery(long Id) : ICachedQuery<GetResidenceByIdResponse>
    {
        public string CacheKey => $"residences:{Id}";
    }
}
