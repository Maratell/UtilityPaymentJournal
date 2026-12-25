using System.ComponentModel.DataAnnotations;
using UtilityPaymentJournal.Common.Enumerations;

namespace UtilityPaymentJournal.Infrastructure.EF.Entity.ComplaintBoard
{
    /// <summary>
    /// Автоматическое назначение заявки в профильный отдел и расчёт крайнего срока выполнения.
    /// </summary>
    public class ComplaintAssignment
    {
        public long Id { get; set; }

        /// <summary>
        /// Ссылка на исходную жалобу жильца.
        /// </summary>
        public long ComplaintId { get; set; }
        public Complaint Complaint { get; set; } = null!;

        /// <summary>
        /// Отдел, которому диспетчер (Worker) передал заявку (например, "Служба водоснабжения").
        /// </summary>
        public ServiceDepartment AssignedDepartment { get; set; } = ServiceDepartment.GeneralDispatch;

        /// <summary>
        /// Срочность заявки (определяется автоматически по типу услуги или ключевым словам в тексте).
        /// </summary>
        public UrgencyLevel Urgency { get; set; } = UrgencyLevel.Normal;

        /// <summary>
        /// Крайний срок решения проблемы (вычисляется как CreatedAt + норматив часов для этой услуги).
        /// </summary>
        public DateTime DeadlineAt { get; set; }

        /// <summary>
        /// Время автоматического распределения заявки.
        /// </summary>
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}
