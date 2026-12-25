using System.ComponentModel.DataAnnotations;

namespace UtilityPaymentJournal.Common.Enumerations
{
    /// <summary>
    /// Профильная служба, ответственная за устранение проблемы по жалобе.
    /// </summary>
    public enum ServiceDepartment
    {
        /// <summary>
        /// Общая диспетчерская служба (назначается по умолчанию для неопределённых категорий).
        /// </summary>
        [Display(Name = "Общая диспетчерская")]
        GeneralDispatch = 0,
        /// <summary>
        /// Служба водоснабжения и канализации.
        /// </summary>
        [Display(Name = "Служба водоснабжения")]
        WaterSupply = 1,
        /// <summary>
        /// Служба электроснабжения.
        /// </summary>
        [Display(Name = "Электротехническая служба")]
        Electricity = 2,
        /// <summary>
        /// Служба теплоснабжения и отопления.
        /// </summary>
        [Display(Name = "Служба теплоснабжения")]
        Heating = 3,
        /// <summary>
        /// Аварийно-ремонтная бригада (для срочных обращений).
        /// </summary>
        [Display(Name = "Аварийно-ремонтная служба")]
        EmergencyService = 4
    }
}
