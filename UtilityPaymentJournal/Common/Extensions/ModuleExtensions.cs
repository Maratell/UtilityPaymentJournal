using System.Reflection;
using UtilityPaymentJournal.Common.Interfaces;

namespace UtilityPaymentJournal.Common.Extensions
{
    /// <summary>
    /// Методы расширения для автоматического поиска и подключения всех модулей бизнес-фич (<see cref="IFeatureModule"/>) в сборке.
    /// Избавляет от необходимости вручную регистрировать каждую новую фичу в <c>Program.cs</c>.
    /// </summary>
    public static class ModuleExtensions
    {
        /// <summary>
        /// Автоматически находит в сборке все модули фич, реализующие <see cref="IFeatureModule"/>,
        /// и регистрирует их зависимости в DI-контейнере.
        /// </summary>
        public static IServiceCollection AddFeatureModules(
            this IServiceCollection services,
            IConfiguration config)
        {
            foreach (var type in GetModuleTypes())
            {
                type.GetMethod(nameof(IFeatureModule.AddServices), BindingFlags.Public | BindingFlags.Static)!
                    .Invoke(null, [services, config]);
            }

            return services;
        }

        private static IEnumerable<Type> GetModuleTypes() =>
            typeof(Program).Assembly.GetTypes()
                .Where(t => t is { IsClass: true, IsAbstract: false }
                         && t.IsAssignableTo(typeof(IFeatureModule)));
    }
}
