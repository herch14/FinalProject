using Microsoft.AspNetCore.Identity;

namespace MediCore_SuperFinal.Data
{
    public static class DataSeeder
    {
        public static async Task SeedUsersAndRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Admin", "Ward-Admin", "Nurse", "Nursing-Sister", "Doctor", "Consumable-Manager", "Script-Manager" };

            // Ensure roles exist
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Define test users
            var users = new List<(string Email, string Password, string Role)>
            {
                ("admin@gmail.com", "admin123", "Admin"),
                ("kutlwano@gmail.com", "ward123", "Ward-Admin"),
                ("ntando@gmail.com", "nurse123", "Nurse"),
                ("pieter@gmail.com", "nursing123", "Nursing-Sister"),
                ("herchell@gmail.com", "doctor123", "Doctor"),
                ("kam@gmail.com", "consumable123", "Consumable-Manager"),
                ("welcome@gmail.com", "script123", "Script-Manager")
            };

            // Create users if they don’t exist
            foreach (var (email, password, role) in users)
            {
                if (await userManager.FindByEmailAsync(email) == null)
                {
                    var user = new IdentityUser
                    {
                        UserName = email,
                        Email = email,
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(user, password);
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, role);
                    }
                }
            }
        }
    }
}
