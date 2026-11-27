using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace VeterinaryApp.Data
{
    public class Service
    {
        public int ServiceId { get; set; }

        [Required, MaxLength(150)]
        public string ServiceName { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Precision(10, 2)]
        public decimal Price { get; set; }

        [Range(5, 480)]
        public int DurationMinutes { get; set; }


        public ICollection<DoctorService> DoctorServices { get; set; } = new List<DoctorService>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
