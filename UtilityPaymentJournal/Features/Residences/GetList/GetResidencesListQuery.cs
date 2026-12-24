using MediatR;
using UtilityPaymentJournal.Common.Interfaces;

namespace UtilityPaymentJournal.Features.Residences.GetList
{
    /// <summary>
    /// Запрос на получение списка всех жилых объектов текущего пользователя (без поддержки кэша).
    /// </summary>
    //public record GetResidencesListQuery : IRequest<GetResidencesListResponse>;


    /// <summary>
    /// Запрос на получение списка всех жилых объектов текущего пользователя.
    /// Кэшируется в Redis по ключу "u:{userId}:residences:all".
    /// </summary>
    public record GetResidencesListQuery : ICachedQuery<GetResidencesListResponse>
    {
        public string CacheKey => "residences:all";

        // Опционально: можно переопределить время жизни (по умолчанию в CachingBehavior стоит 10 минут)
        // public TimeSpan? Expiration => TimeSpan.FromMinutes(30);
    }
}
