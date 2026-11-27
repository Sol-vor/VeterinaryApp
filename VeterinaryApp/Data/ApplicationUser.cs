using Microsoft.AspNetCore.Identity;

namespace VeterinaryApp.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public Client? Client { get; set; }
        public Doctor? Doctor { get; set; }
    }

}
