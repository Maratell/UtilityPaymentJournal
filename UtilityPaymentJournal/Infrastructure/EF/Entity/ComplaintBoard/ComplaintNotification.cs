using System.ComponentModel.DataAnnotations;
using UtilityPaymentJournal.Infrastructure.EF.Entity.Authentication;

namespace UtilityPaymentJournal.Infrastructure.EF.Entity.ComplaintBoard
{
    /// <summary>
    /// Уведомление жильцу об изменении статуса его жалобы.
    /// </summary>
    public class ComplaintNotification
    {
        public long Id { get; set; }

        /// <summary>
        /// Кому предназначено уведомление (идентификатор автора жалобы).
        /// </summary>
        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;

        /// <summary>
        /// Ссылка на жалобу, по которой сформировано уведомление.
        /// </summary>
        public long ComplaintId { get; set; }
        public Complaint Complaint { get; set; } = null!;

        /// <summary>
        /// Короткий заголовок уведомления (например, "Статус жалобы обновлён").
        /// </summary>
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Подробный текст уведомления для жильца.
        /// </summary>
        [MaxLength(500)]
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Признак того, прочитано ли уведомление пользователем.
        /// </summary>
        public bool IsRead { get; set; }

        /// <summary>
        /// Дата и время создания уведомления (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
