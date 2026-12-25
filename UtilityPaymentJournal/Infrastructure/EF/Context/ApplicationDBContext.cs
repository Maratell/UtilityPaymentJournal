using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using UtilityPaymentJournal.Common.Extensions;
using UtilityPaymentJournal.Common.Interfaces;
using UtilityPaymentJournal.Infrastructure.EF.Entity.Authentication;
using UtilityPaymentJournal.Infrastructure.EF.Entity.ComplaintBoard;
using UtilityPaymentJournal.Infrastructure.EF.Entity.ElectricityReadings;
using UtilityPaymentJournal.Infrastructure.EF.Entity.Residences;
using UtilityPaymentJournal.Infrastructure.EF.Entity.Utilities;
using UtilityPaymentJournal.Infrastructure.EF.Entity.WaterReadings;
using UtilityPaymentJournal.Infrastructure.Identity;

namespace UtilityPaymentJournal.Infrastructure.EF.Context
{
    /// <summary>
    /// Основной контекст базы данных приложения, объединяющий таблицы Identity и доменные сущности учёта коммунальных услуг.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<User, Role, string>, IApplicationDbContext
    {
        private readonly ICurrentUserService _currentUserService;

        /// <summary>
        /// Идентификатор текущего авторизованного пользователя из HTTP-контекста (может быть null для фоновых задач).
        /// </summary>
        public string? CurrentUserId => _currentUserService.UserId;
        /// <summary>
        /// Жилые объекты (квартиры, дома), привязанные к пользователям.
        /// </summary>
        public DbSet<Residence> Residences { get; set; }
        /// <summary>
        /// Справочник коммунальных услуг (водоснабжение, электроэнергия и т.д.).
        /// </summary>
        public DbSet<Utility> Utilities { get; set; }
        /// <summary>
        /// Поставщики коммунальных услуг (управляющие компании, ресурсоснабжающие организации).
        /// </summary>
        public DbSet<UtilityProvider> UtilityProviders { get; set; }
        /// <summary>
        /// Показания счётчиков водоснабжения.
        /// </summary>
        public DbSet<WaterReading> WaterReadings { get; set; }
        /// <summary>
        /// Показания счётчиков электроэнергии.
        /// </summary>
        public DbSet<ElectricityReading> ElectricityReadings { get; set; }
        /// <summary>
        /// Карточки жалоб и обращений жильцов на канбан-доске.
        /// </summary>
        public DbSet<Complaint> Complaints { get; set; }
        /// <summary>
        /// Автоматические назначения заявок в профильные отделы и расчётные дедлайны.
        /// </summary>
        public DbSet<ComplaintAssignment> ComplaintAssignments { get; set; }
        /// <summary>
        /// Журнал истории перемещения карточек жалоб по колонкам канбан-доски.
        /// </summary>
        public DbSet<ComplaintStatusHistory> ComplaintStatusHistories { get; set; }
        /// <summary>
        /// Уведомления жильцов об изменении статусов их жалоб.
        /// </summary>
        public DbSet<ComplaintNotification> ComplaintNotifications { get; set; }

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ICurrentUserService currentUserService)
            : base(options)
        {
            _currentUserService = currentUserService;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Настраиваем фильтр запросов по Id пользователя
            builder.ApplyUserGlobalFilters();

            // Задаем схему по умолчанию (опционально, если нужно хранить все в 'public')
            builder.HasDefaultSchema("public");

            // Создаем уникальный индекс для пары колонок провайдера и услуги
            builder.Entity<UtilityProviderLink>()
                .HasIndex(l => new { l.UtilityProviderId, l.UtilityId })
                .IsUnique();

            // Гарантируем, что у одной жалобы может быть только одно активное назначение (защита от дублей в очереди)
            builder.Entity<ComplaintAssignment>()
                .HasIndex(a => a.ComplaintId)
                .IsUnique();

            // Предотвращаем конфликт множественного каскадного удаления при удалении пользователя,
            // так как уведомления уже удалятся каскадно при удалении связанной жалобы (Complaint)
            builder.Entity<ComplaintNotification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Переводим элементы базыы данных в нижний регистр (для упрощения запросов к Postgre SQL)
            builder.UseLowerCaseNamingConvention();

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }

        /// <summary>
        /// Синхронный метод сохранения
        /// </summary>
        /// <returns></returns>
        public override int SaveChanges()
        {
            ApplyInterceptors();
            return base.SaveChanges();
        }

        /// <summary>
        /// Асинхронный метод сохранения (используется чаще всего)
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyInterceptors();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyInterceptors()
        {
            // TODO: В будущем вынести эту логику в отдельные классы-интерцепторы (SaveChangesInterceptor)
            // для соблюдения принципа единственной ответственности (SRP) и разгрузки DbContext.
            ChangeTracker.ApplyUserOwnership(CurrentUserId);
            ChangeTracker.ApplyAuditDates();
        }
    }
}
