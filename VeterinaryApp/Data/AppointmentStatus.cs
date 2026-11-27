using System.ComponentModel.DataAnnotations;

namespace VeterinaryApp.Data
{
    public class AppointmentStatus
    {
        public int AppointmentStatusId { get; set; }

        [Required, MaxLength(50)]
        public string AppointmentStatusName { get; set; } = string.Empty;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
