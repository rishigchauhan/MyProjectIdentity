using Microsoft.AspNetCore.Identity;

namespace MyProjectIdentity.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        // Seed Roles
        string[] roles = { "Admin", "Manager", "Editor", "Viewer" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Seed Users
        var users = new (string Email, string Role)[]
        {
            ("admin@demo.com", "Admin"),
            ("manager@demo.com", "Manager"),
            ("editor1@demo.com", "Editor"),
            ("editor2@demo.com", "Editor"),
            ("viewer1@demo.com", "Viewer"),
            ("viewer2@demo.com", "Viewer")
        };

        foreach (var (email, role) in users)
        {
            if (await userManager.FindByEmailAsync(email) == null)
            {
                var user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, "Demo@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }
    }
}
