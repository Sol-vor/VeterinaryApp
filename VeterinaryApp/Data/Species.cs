using System.ComponentModel.DataAnnotations;

namespace VeterinaryApp.Data
{
    public class Species
    {
        public int SpeciesId { get; set; }
        [Required(ErrorMessage = "Пожалуйста, введите название вида.")]

        [MaxLength(50)]
        public string SpeciesName { get; set; } = string.Empty;

        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
