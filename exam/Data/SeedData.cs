using exam.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam.Data;

public static class SeedData
{
    // Called from Program.cs: SeedData.Initialize(services, userManager, roleManager)
    public static async Task Initialize(IServiceProvider services, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        // Roles
        var roles = new[] { "Admin", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        //Create admin user
        var adminEmail = "admin@eventures.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            // Set required properties FirstName, LastName, and EGN in the User object initializer
            var admin = new User
            {
                UserName = "Admin",
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "User"
            };

            var result = await userManager.CreateAsync(admin, "Admin123.");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");

                Console.WriteLine(new string('=', 24));
                Console.WriteLine(" ADMIN œŒ“–≈¡»“≈À —⁄«ƒ¿ƒ≈Õ!");
                Console.WriteLine($"  Email:    {adminEmail}");
                Console.WriteLine("  Username: Admin");
                Console.WriteLine("  Password: Admin123.");
                Console.WriteLine(new string('=', 24));
            }
        }
        // Regular user
        var userEmail = "user@example.com";
        var user = await userManager.FindByEmailAsync(userEmail);
        if (user == null)
        {
            user = new User
            {
                UserName = userEmail,
                Email = userEmail,
                EmailConfirmed = true,
                FirstName = "Regular",
                LastName = "User"
            };
            var result = await userManager.CreateAsync(user, "User123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "User");
            }
        }
    }

    // Called from Program.cs: SeedData.SeedCars(context)
    public static async Task SeedCars(ApplicationDbContext context)
    {
        // Avoid double-seed
        if (await context.Equipments.AnyAsync())
            return;

        var equipments = new[]
        {
            new Equipment { Name = "Projector", ShortDescription = "HD Projector", AvailableQuantity = 5, ImageUrl = null, Condition = EquipmentCondition.Used },
            new Equipment { Name = "Laptop", ShortDescription = "Windows laptop", AvailableQuantity = 10, ImageUrl = null, Condition = EquipmentCondition.New },
            new Equipment { Name = "Microphone", ShortDescription = "Wireless microphone", AvailableQuantity = 4, ImageUrl = null, Condition = EquipmentCondition.ForRepair }
        };

        context.Equipments.AddRange(equipments);
        await context.SaveChangesAsync();

        // Create a sample rental request for an existing user (if found)
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "user@example.com") ?? await context.Users.FirstOrDefaultAsync();
        if (user != null)
        {
            var request = new RentalRequest
            {
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(3),
                Comment = "“ÂÒÚÓ‚‡ Á‡ˇ‚Í‡",
                Status = RentalRequestStatus.Pending,
                UserId = user.Id,
                Items = new List<RentalRequestItem>
                {
                    new RentalRequestItem { EquipmentId = equipments[0].Id, Quantity = 1 },
                    new RentalRequestItem { EquipmentId = equipments[1].Id, Quantity = 2 }
                }
            };

            context.RentalRequests.Add(request);
            await context.SaveChangesAsync();
        }
    }
}