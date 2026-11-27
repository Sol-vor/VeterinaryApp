using System.ComponentModel.DataAnnotations;

namespace VeterinaryApp.Data
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        public int PetId { get; set; }
        public Pet Pet { get; set; } = null!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;

        public int AppointmentStatusId { get; set; }
        public AppointmentStatus AppointmentStatus { get; set; } = null!;

        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public MedicalRecord? MedicalRecord { get; set; }
    }
}
