using MediatR;
using UtilityPaymentJournal.Common.Interfaces;

namespace UtilityPaymentJournal.Features.Residences.Delete
{
    /// <summary>
    /// Команда на удаление объекта недвижимости (без поддержки кэша).
    /// </summary>
    /// <param name="Id">ID удаляемой записи</param>
    //public record DeleteResidenceCommand(long Id) : IRequest;

    /// <summary>
    /// Команда на удаление объекта недвижимости.
    /// После успешного удаления записи из БД очищает кэш общего списка и детальной карточки удаленного объекта.
    /// </summary>
    /// <param name="Id">ID удаляемой записи.</param>
    public record DeleteResidenceCommand(long Id)
        : IRequest, ICacheInvalidatorCommand
    {
        public string[] CacheKeys => ["residences:all", $"residences:{Id}"];
    }
}
