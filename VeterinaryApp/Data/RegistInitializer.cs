using Microsoft.AspNetCore.Identity;

namespace VeterinaryApp.Data
{
    public class RegistInitializer
    {
        public const string AdminRole = "Admin";
        public const string DoctorRole = "Doctor";
        public const string ClientRole = "Client";

        private const string AdminPhone = "70000000000";
        private const string AdminPassword = "Admin123"; //сменить пароль после тестов

        public static async Task CreateRol(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // Роли
            foreach (var role in new[] { AdminRole, DoctorRole, ClientRole })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            //Первый администратор
            var admin = await userManager.FindByNameAsync(AdminPhone);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = AdminPhone,
                    PhoneNumber = AdminPhone
                };

                var result = await userManager.CreateAsync(admin, AdminPassword);
                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Не удалось создать администратора: {errors}");
                }

                await userManager.AddToRoleAsync(admin, AdminRole);
            }
        }
    }

    public static class PhoneHelper
    {
        // "+7 (999) 123-45-67" -> "79991234567"
        public static string Normalize(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return string.Empty;

            return new string(phone.Where(char.IsDigit).ToArray());
        }
    }
}

