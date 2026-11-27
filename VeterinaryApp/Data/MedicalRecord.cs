using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VeterinaryApp.Data
{
    public class MedicalRecord
    {
        public int MedicalRecordId { get; set; }
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; } = null!;

        public string? Complaints { get; set; }

        [Required]
        public string Diagnosis { get; set; } = string.Empty;

        [Required]
        public string Treatment { get; set; } = string.Empty;

        public string? Recommendations { get; set; }

        [Precision(6, 2)]
        public decimal? Weight { get; set; }

        [Precision(4, 1)]
        public decimal? Temperature { get; set; }

        public DateOnly? NextVisitDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
