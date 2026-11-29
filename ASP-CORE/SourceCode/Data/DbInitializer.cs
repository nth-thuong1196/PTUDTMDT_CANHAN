using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace _31241026283_NguyenThiHoaiThuong.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
        {
            var logger = serviceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

            try
            {
                var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

                // 1. Tạo các Role nếu chưa tồn tại
                string[] roleNames = { "Admin", "Customer" };
                foreach (var roleName in roleNames)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        await roleManager.CreateAsync(new IdentityRole(roleName));
                        logger.LogInformation($"Created role: {roleName}");
                    }
                }

                // 2. Tạo tài khoản Admin mặc định
                var adminEmail = "admin@gmail.com";
                var adminUser = await userManager.FindByEmailAsync(adminEmail);
                if (adminUser == null)
                {
                    adminUser = new IdentityUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(adminUser, "Admin@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                        logger.LogInformation($"Created default Admin user: {adminEmail}");
                    }
                    else
                    {
                        logger.LogWarning($"Failed to create admin user: {string.Join(", ", result.Errors)}");
                    }
                }
                else
                {
                    if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                    {
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                        logger.LogInformation($"Added Admin role to user: {adminEmail}");
                    }
                }

                // 3. Tạo tài khoản Khách hàng mẫu (Customer)
                var customerEmail = "customer@gmail.com";
                var customerUser = await userManager.FindByEmailAsync(customerEmail);
                if (customerUser == null)
                {
                    customerUser = new IdentityUser
                    {
                        UserName = customerEmail,
                        Email = customerEmail,
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(customerUser, "Customer@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(customerUser, "Customer");
                        logger.LogInformation($"Created default Customer user: {customerEmail}");
                    }
                }
                else
                {
                    if (!await userManager.IsInRoleAsync(customerUser, "Customer"))
                    {
                        await userManager.AddToRoleAsync(customerUser, "Customer");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while seeding Identity roles and users.");
            }
        }
    }
}
