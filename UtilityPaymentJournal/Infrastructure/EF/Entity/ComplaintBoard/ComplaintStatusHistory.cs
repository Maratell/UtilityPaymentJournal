using System.ComponentModel.DataAnnotations;
using UtilityPaymentJournal.Common.Enumerations;

namespace UtilityPaymentJournal.Infrastructure.EF.Entity.ComplaintBoard
{
    /// <summary>
    /// История смены статусов карточки на канбан-доске (аудит-лог).
    /// </summary>
    public class ComplaintStatusHistory
    {
        public long Id { get; set; }

        /// <summary>
        /// Ссылка на жалобу, статус которой был изменён.
        /// </summary>
        public long ComplaintId { get; set; }
        public Complaint Complaint { get; set; } = null!;

        /// <summary>
        /// Предыдущий статус (колонка, из которой перетащили карточку).
        /// </summary>
        public ComplaintStatus FromStatus { get; set; }

        /// <summary>
        /// Новый статус (колонка, в которую перетащили карточку).
        /// </summary>
        public ComplaintStatus ToStatus { get; set; }

        /// <summary>
        /// Пояснение к изменению статуса (например, "Карточка перемещена на доске").
        /// </summary>
        [MaxLength(250)]
        public string Note { get; set; } = string.Empty;

        /// <summary>
        /// Дата и время смены статуса (UTC).
        /// </summary>
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
