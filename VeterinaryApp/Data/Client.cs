using System.ComponentModel.DataAnnotations;

namespace VeterinaryApp.Data
{
    public class Client
    {
        public int ClientId { get; set; }

        // Ключ Identity
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;


        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();

    }
}
