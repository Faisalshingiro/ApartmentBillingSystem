using ApartmentBillingSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ApartmentBillingSystem.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            context.Database.EnsureCreated();

            // Seed Roles
            string[] roleNames = { "Admin", "Tenant" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed Admin User
            var adminEmail = "admin@hostel.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }


            // Seed/Update Apartments
            
            var apartments = new List<Apartment>
            {
                new Apartment
                {
                    RoomNumber = "101",
                    Floor = 1,
                    RoomType = "Single Room",
                    RentAmount = 70000,
                    IsOccupied = false,
                    Description = "Cozy single room on the first floor with garden view.",
                    ImageUrl = "https://images.pexels.com/photos/271624/pexels-photo-271624.jpeg?auto=compress&cs=tinysrgb&w=800"
                },
                new Apartment
                {
                    RoomNumber = "102",
                    Floor = 1,
                    RoomType = "Double Room",
                    RentAmount = 120000,
                    IsOccupied = false,
                    Description = "Spacious double room with modern amenities.",
                    ImageUrl = "https://images.pexels.com/photos/164595/pexels-photo-164595.jpeg?auto=compress&cs=tinysrgb&w=800"
                },
                new Apartment
                {
                    RoomNumber = "201",
                    Floor = 2,
                    RoomType = "Suite Room",
                    RentAmount = 190000,
                    IsOccupied = false,
                    Description = "Premium suite with balcony and city view.",
                    ImageUrl = "https://images.pexels.com/photos/1457842/pexels-photo-1457842.jpeg?auto=compress&cs=tinysrgb&w=800"
                },
                new Apartment
                {
                    RoomNumber = "202",
                    Floor = 2,
                    RoomType = "Double Room",
                    RentAmount = 120000,
                    IsOccupied = false,
                    Description = "Standard room with excellent natural lighting.",
                    ImageUrl = "https://images.pexels.com/photos/271618/pexels-photo-271618.jpeg?auto=compress&cs=tinysrgb&w=800"
                },
                new Apartment
                {
                    RoomNumber = "301",
                    Floor = 3,
                    RoomType = "Suite Room",
                    RentAmount = 190000,
                    IsOccupied = false,
                    Description = "Penthouse apartment with luxury fittings.",
                    ImageUrl = "https://images.pexels.com/photos/1743229/pexels-photo-1743229.jpeg?auto=compress&cs=tinysrgb&w=800"
                }
            };

            if (!context.Apartments.Any())
            {
                context.Apartments.AddRange(apartments);
            }
            else
            {
                // Ensure prices, types, and images are updated for existing data
                foreach (var apt in apartments)
                {
                    var existingApt = await context.Apartments.FirstOrDefaultAsync(a => a.RoomNumber == apt.RoomNumber);
                    if (existingApt != null)
                    {
                        existingApt.RentAmount = apt.RentAmount;
                        existingApt.RoomType = apt.RoomType;
                        existingApt.ImageUrl = apt.ImageUrl; // Update image URL
                        existingApt.Description = apt.Description; // Update description
                        // Don't overwrite Occupied status or other fields that might change
                    }
                }
            }
            await context.SaveChangesAsync();

        }
    }
}
