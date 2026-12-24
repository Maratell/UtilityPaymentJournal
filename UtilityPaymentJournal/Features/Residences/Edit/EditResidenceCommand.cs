using MediatR;
using Microsoft.AspNetCore.Mvc;
using UtilityPaymentJournal.Common.Interfaces;

namespace UtilityPaymentJournal.Features.Residences.Edit
{
    /// <summary>
    /// Команда на редактирование данных объекта недвижимости (без поддержки кэша).
    /// </summary>
    /// <param name="Id">Уникальный идентификатор объекта недвижимости.</param>
    /// <param name="Address">Новый адрес объекта недвижимости.</param>
    //public record EditResidenceCommand(long Id, string Address) : IRequest<EditResidenceResponse>;

    /// <summary>
    /// Команда на редактирование данных объекта недвижимости.
    /// После успешного обновления в БД сбрасывает кэш общего списка объектов и детальной карточки редактируемого объекта.
    /// </summary>
    /// <param name="Id">Уникальный идентификатор объекта недвижимости.</param>
    /// <param name="Address">Новый адрес объекта недвижимости.</param>
    public record EditResidenceCommand(long Id, string Address)
        : IRequest<EditResidenceResponse>, ICacheInvalidatorCommand
    {
        public string[] CacheKeys => ["residences:all", $"residences:{Id}"];
    }
}
