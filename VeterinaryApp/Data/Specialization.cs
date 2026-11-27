using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace VeterinaryApp.Data
{
    public class Specialization
    {
        public int SpecializationId { get; set; }

        [Required, MaxLength(100)]
        public string SpecializationName { get; set; } = string.Empty;

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
