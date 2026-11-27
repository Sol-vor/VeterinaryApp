using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace VeterinaryApp.Data
{
    public class Pet
    {
        public int PetId { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; } = null!;

        public int SpeciesId { get; set; }
        public Species Species { get; set; } = null!;


        [Required, MaxLength(100)]
        public string PetName { get; set; } = string.Empty;

        public DateOnly? BirthDate { get; set; }

        public Gender Gender { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
