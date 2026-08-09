using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using GymManagement.Entities;

namespace GymManagement.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Ensure DB created
            await context.Database.EnsureCreatedAsync();

            string[] roles = { "Admin", "Trainer", "Member" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = "admin@gym.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "System",
                    LastName = "Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123456");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            if (!await context.MembershipPlans.AnyAsync())
            {
                var plans = new MembershipPlan[]
                {
                    new MembershipPlan { Name = "Monthly", Price = 29.99m, DurationInDays = 30, Description = "Basic monthly access to gym facilities" },
                    new MembershipPlan { Name = "Quarterly", Price = 79.99m, DurationInDays = 90, Description = "3-month access with locker included" },
                    new MembershipPlan { Name = "Semi-Annual", Price = 149.99m, DurationInDays = 180, Description = "6-month premium access" },
                    new MembershipPlan { Name = "Annual", Price = 249.99m, DurationInDays = 365, Description = "Full year access with all amenities" },
                    new MembershipPlan { Name = "VIP Annual", Price = 499.99m, DurationInDays = 365, Description = "Premium annual membership with personal training sessions" }
                };

                await context.MembershipPlans.AddRangeAsync(plans);
                await context.SaveChangesAsync();
            }
        }
    }
}
