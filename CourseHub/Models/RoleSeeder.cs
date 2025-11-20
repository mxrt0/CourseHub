using Microsoft.AspNetCore.Identity;

namespace CourseHub.Models;

public class RoleSeeder
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        if (!await roleManager.RoleExistsAsync("Instructor"))
            await roleManager.CreateAsync(new IdentityRole("Instructor"));
        if (!await roleManager.RoleExistsAsync("Student"))
            await roleManager.CreateAsync(new IdentityRole("Student"));
    }
}
