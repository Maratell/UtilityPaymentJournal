using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using UtilityPaymentJournal.Infrastructure.Identity;

namespace UtilityPaymentJournal.Infrastructure.EF.Context
{
    /// <summary>
    /// Фабрика контекста базы данных для инструментов разработки Entity Framework Core (Design-Time).
    /// </summary>
    /// <remarks>
    /// Инструменты миграций (Add-Migration / dotnet ef) автоматически обнаруживают этот класс в сборке 
    /// по интерфейсу <see cref="IDesignTimeDbContextFactory{TContext}"/> и вызывают <see cref="CreateDbContext"/>.
    /// Это позволяет создавать миграции автономно, не запуская <c>Program.cs</c> и не поднимая Docker-окружение 
    /// со сторонними сервисами (PostgreSQL, Redis, Seq). В runtime при работе веб-приложения не используется.
    /// </remarks>
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        /// <summary>
        /// Создаёт и настраивает экземпляр <see cref="ApplicationDbContext"/> для генерации миграций.
        /// </summary>
        /// <param name="args">Аргументы командной строки, передаваемые инструментами EF Core.</param>
        /// <returns>Настроенный экземпляр контекста базы данных PostgreSQL.</returns>
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            DbContextOptionsBuilder<ApplicationDbContext> optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // Передаём пустой вызов UseNpgsql() без строки подключения — для генерации миграций этого достаточно
            optionsBuilder.UseNpgsql();

            // Используем CurrentUserService с пустым HttpContextAccessor — свойство UserId безопасно вернёт null
            CurrentUserService currentUserService = new CurrentUserService(new HttpContextAccessor());

            return new ApplicationDbContext(optionsBuilder.Options, currentUserService);
        }
    }
}
