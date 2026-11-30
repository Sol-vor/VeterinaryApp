using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace VeterinaryApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Species> Species { get; set; } = null!;
        public DbSet<Pet> Pets { get; set; } = null!;
        public DbSet<Specialization> Specializations { get; set; } = null!;
        public DbSet<Doctor> Doctors { get; set; } = null!;
        public DbSet<Service> Services { get; set; } = null!;
        public DbSet<Schedule> Schedules { get; set; } = null!;
        public DbSet<DoctorService> DoctorServices { get; set; } = null!;
        public DbSet<AppointmentStatus> AppointmentStatuses { get; set; } = null!;
        public DbSet<Appointment> Appointments { get; set; } = null!;
        public DbSet<MedicalRecord> MedicalRecords { get; set; } = null!;

        public DbSet<DoctorAbsence> DoctorAbsences { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            //настраивает таблицы Identity
            base.OnModelCreating(builder);

            // Составной первичный ключ для связи M:N
            builder.Entity<DoctorService>()
                .HasKey(ds => new { ds.DoctorId, ds.ServiceId });

            // Телефон уникален 
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.PhoneNumber)
                .IsUnique();

            // Один пользователь - один профиль клиента / врача
            builder.Entity<Client>()
                .HasIndex(c => c.UserId)
                .IsUnique();

            builder.Entity<Doctor>()
                .HasIndex(d => d.UserId)
                .IsUnique();

            // Связь 1:1 между приёмом и медицинской картой
            builder.Entity<MedicalRecord>()
                .HasOne(m => m.Appointment)
                .WithOne(a => a.MedicalRecord)
                .HasForeignKey<MedicalRecord>(m => m.AppointmentId);

            // Пол питомца хранится строкой ("Male"/"Female")
            builder.Entity<Pet>()
                .Property(p => p.Gender)
                .HasConversion<string>()
                .HasMaxLength(10);

            // Запрет каскадного удаления для таблиц
            var identityNamespace = typeof(IdentityUser).Namespace;
            var foreignKeys = builder.Model.GetEntityTypes()
                .Where(e => e.ClrType.Namespace != identityNamespace)
                .SelectMany(e => e.GetForeignKeys());

            foreach (var fk in foreignKeys) //******
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }

            builder.Entity<AppointmentStatus>().HasData( //определение статусов
            new AppointmentStatus { AppointmentStatusId = 1, AppointmentStatusName = "Создана" },
            new AppointmentStatus { AppointmentStatusId = 2, AppointmentStatusName = "Отменена" },
            new AppointmentStatus { AppointmentStatusId = 3, AppointmentStatusName = "Завершена" });
        
        
        }
    }
}
