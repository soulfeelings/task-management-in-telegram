using Microsoft.EntityFrameworkCore;

namespace TaskTreckerRestApi
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Status> Status { get; set; }
        public DbSet<Task> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Явно указываем имена таблиц в нижнем регистре
            modelBuilder.Entity<Status>().ToTable("status");
            modelBuilder.Entity<Project>().ToTable("project");
            modelBuilder.Entity<Task>().ToTable("task");
            modelBuilder.Entity<User>().ToTable("users");

            // Для столбца с опечаткой
            modelBuilder.Entity<Status>()
                .Property(s => s.NameStatus)
                .HasColumnName("namestatuc");
            modelBuilder.Entity<Status>(entity =>
            {
                entity.ToTable("Status"); // Точное имя таблицы
                entity.Property(e => e.NameStatus).HasColumnName("namestatuc");
                entity.Property(e => e.IDstatus).HasColumnName("IDstatus");
                entity.Property(e => e.ColorCode).HasColumnName("colorCode");
                entity.Property(e => e.IsSystem).HasColumnName("isSystem");
            });

            // Явно определяем первичные ключи
            modelBuilder.Entity<User>().HasKey(u => u.IDuser);
            modelBuilder.Entity<Project>().HasKey(p => p.IDproject);
            modelBuilder.Entity<Status>().HasKey(s => s.IDstatus);
            modelBuilder.Entity<Task>().HasKey(t => t.IDtask);

            // Настройка связи Project -> Tasks (один ко многим)
            modelBuilder.Entity<Project>()
                .HasMany(p => p.Tasks)
                .WithOne(t => t.Project)
                .HasForeignKey(t => t.ProjectID)
                .OnDelete(DeleteBehavior.Cascade);

            // Настройка связи Status -> Tasks (один ко многим)
            modelBuilder.Entity<Status>()
                .HasMany(s => s.Tasks)
                .WithOne(t => t.Status)
                .HasForeignKey(t => t.StatusID)
                .OnDelete(DeleteBehavior.Restrict);

            // Добавляем начальные статусы
            //modelBuilder.Entity<Status>().HasData(
            //    new Status { IDstatus = 1, NameStatus = "Новая", ColorCode = "#3498db", IsSystem = true },
            //    new Status { IDstatus = 2, NameStatus = "В работе", ColorCode = "#f1c40f", IsSystem = true },
            //    new Status { IDstatus = 3, NameStatus = "Завершена", ColorCode = "#2ecc71", IsSystem = true }
            //);

            modelBuilder.Entity<Status>().HasData(
                new Status
                {
                    IDstatus = 1,
                    NameStatus = "Новая",
                    ColorCode = "#3498db",
                    IsSystem = true
                },
                new Status
                {
                    IDstatus = 2,
                    NameStatus = "В работе",
                    ColorCode = "#f1c40f",
                    IsSystem = true
                },
                new Status
                {
                    IDstatus = 3,
                    NameStatus = "Завершена",
                    ColorCode = "#2ecc71",
                    IsSystem = true
                }
            );
            // Уникальный индекс для TelegramID
            modelBuilder.Entity<User>()
                .HasIndex(u => u.TelegramID)
                .IsUnique();
        }
    }
}