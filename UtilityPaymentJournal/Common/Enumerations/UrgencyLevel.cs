using System.ComponentModel.DataAnnotations;

namespace UtilityPaymentJournal.Common.Enumerations
{
    /// <summary>
    /// Уровень срочности жалобы (определяется автоматически при распределении заявки).
    /// </summary>
    public enum UrgencyLevel
    {
        /// <summary>
        /// Низкий приоритет (плановые работы, мелкие бытовые недочёты).
        /// </summary>
        [Display(Name = "Низкий")]
        Low = 1,
        /// <summary>
        /// Обычный приоритет (стандартная заявка без угрозы имуществу).
        /// </summary>
        [Display(Name = "Обычный")]
        Normal = 2,
        /// <summary>
        /// Высокий приоритет (серьёзные перебои в предоставлении услуги).
        /// </summary>
        [Display(Name = "Высокий")]
        High = 3,
        /// <summary>
        /// Аварийный приоритет (критическая ситуация, требующая немедленного выезда).
        /// </summary>
        [Display(Name = "Аварийный")]
        Emergency = 4
    }
}
