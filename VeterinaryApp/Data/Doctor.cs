using System.ComponentModel.DataAnnotations;

namespace VeterinaryApp.Data
{
    public class Doctor
    {
        public int DoctorId { get; set; }

        // Ключ Identity
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public int SpecializationId { get; set; }
        public Specialization Specialization { get; set; } = null!;


        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? PhotoUrl { get; set; }

        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
        public ICollection<DoctorService> DoctorServices { get; set; } = new List<DoctorService>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
