using CrescentSchool.DAL.Entities;
using CrescentSchool.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CrescentSchool.API.DataSeed;

public static class IdentitySeeder
{
    public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var environment = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();

        await SeedRolesAsync(roleManager);
        await SeedSupervisorAsync(userManager);
        await SeedAdminAsync(userManager, environment);
        await SeedAAcademicAdvisorsync(userManager, environment);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        var roles = new[]
        {
            nameof(Role.Admin),
            nameof(Role.Instructor),
            nameof(Role.Supervisor),
            nameof(Role.Parent),
            nameof(Role.Student),
            nameof(Role.AcademicAdvisor),
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedSupervisorAsync(UserManager<ApplicationUser> userManager)
    {
        const string email = "supervisor@crescentschool.com";

        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser != null)
            return;

        var supervisorUser = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = "Supervisor",
            EmailConfirmed = true,
        };

        var result = await userManager.CreateAsync(supervisorUser, "Supervisor@Crescent26!");

        if (result.Succeeded)
            await userManager.AddToRoleAsync(supervisorUser, nameof(Role.Supervisor));
    }

    private static async Task SeedAdminAsync(
        UserManager<ApplicationUser> userManager,
        IHostEnvironment environment
    )
    {
        const string email = "crescentschoolacademy@gmail.com";

        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser != null)
            return;

        var adminUser = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = "Osama",
            LastName = "Gamal",
            EmailConfirmed = true,
        };

        var result = await userManager.CreateAsync(adminUser, "Admin@Crescent26!");

        if (result.Succeeded)
            await userManager.AddToRoleAsync(adminUser, nameof(Role.Admin));
    }

    private static async Task SeedAAcademicAdvisorsync(
        UserManager<ApplicationUser> userManager,
        IHostEnvironment environment
    )
    {
        const string email = "Academicadvisor@crescentschool.com";

        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser != null)
        {
            await EnsureAcademicAdvisorRoleAsync(userManager, existingUser);
            return;
        }

        var academicAdvisor = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = "academic",
            LastName = "advisor",
            EmailConfirmed = true,
        };

        var result = await userManager.CreateAsync(academicAdvisor, "advisor@Crescent26!");

        if (result.Succeeded)
            await EnsureAcademicAdvisorRoleAsync(userManager, academicAdvisor);
    }

    private static async Task EnsureAcademicAdvisorRoleAsync(
        UserManager<ApplicationUser> userManager,
        ApplicationUser user
    )
    {
        if (await userManager.IsInRoleAsync(user, nameof(Role.AcademicAdvisor)))
            return;

        var result = await userManager.AddToRoleAsync(user, nameof(Role.AcademicAdvisor));
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Failed to assign AcademicAdvisor role: {string.Join("; ", result.Errors.Select(error => error.Description))}"
            );
    }

}
