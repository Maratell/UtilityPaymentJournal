using UtilityPaymentJournal.Common.Interfaces;
using UtilityPaymentJournal.Features.Users.GetList;

namespace UtilityPaymentJournal.Features.Users
{
    public sealed class UsersModule : IFeatureModule
    {
        /// <summary>
        /// Регистрирует сервисы и зависимости, относящиеся к бизнес-фиче пользователей.
        /// </summary>
        public static void AddServices(IServiceCollection services, IConfiguration config)
        {
            // Сервис для выполнения безопасных (Read-Only) запросов к данным пользователей
            services.AddScoped<IUserQueryService, UserQueryService>();
        }
    }
}
