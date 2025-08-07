using Elite_Services_Hub.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Elite_Services_Hub.Helper
{
    public class Role_Seeding
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // 1. Seed ApplicationUserTypeEnum mapping table
            var roleMap = new Dictionary<int, string>
            {
                { 1, "Admin" },
                { 2, "Customer" },
                { 3, "ServiceProvider" },


            };

            foreach (var kvp in roleMap)
            {
                if (!context.ApplicationUserTypeEnum.Any(r => r.ApplicationUserTypeId == kvp.Key))
                {
                    context.ApplicationUserTypeEnum.Add(new ApplicationUserType
                    {
                        ApplicationUserTypeId = kvp.Key,
                        Type = kvp.Value
                    });
                }
            }

            await context.SaveChangesAsync();

            // 2. Seed ASP.NET Identity roles
            foreach (var roleName in roleMap.Values)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 3. Seed default admin user
            var adminEmail = "admin123@gmail.com";
            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

            if (existingAdmin == null)
            {
                var adminUser = new ApplicationUser
                {

                    UserName = "admin",
                    Email = adminEmail,
                    Name = "Admin",
                    EmailConfirmed = true,
                    ApplicationUserTypeId = 1, // Admin
                    ApplicationUserStatusId = 1, // Active
                    LastActive = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
                    JoinedDate = DateTime.UtcNow,
                     Phone = "03138172708",
                };

                IdentityResult result = await userManager.CreateAsync(adminUser, "Admin@123!");



                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Admin user creation failed: {errors}");
                }
            };
        }
    }
}


/*using Elite_Services_Hub.Changes;
using Elite_Services_Hub.Model;
using Microsoft.AspNetCore.Identity;


namespace Elite_Services_Hub.Helper
{
    public class Role_Seeding
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            //using var scope = serviceProvider.CreateScope();
            //var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            // Seed Roles
            string[] roles = new[] { "Admin", "Service Provider", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            // Seed default admin user
            var adminEmail = "admin123@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    Name = "System Administrator",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, "Admin@123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
                else
                {
                    throw new Exception("Failed to create default admin user.");
                }
            }
    
        }

    }
}
*/
