using System;
using System.Threading.Tasks;
using Disaster_Alleviation_Foundation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Disaster_Alleviation_Foundation.Models;

namespace Disaster_Alleviation_Foundation.Data
{
    public static class SeedData
    {
        public static async Task EnsureSeedData(IServiceProvider services)
        {
            var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = services.GetRequiredService<UserManager<ApplicationUser>>();

            if (!await roleMgr.RoleExistsAsync("Admin")) await roleMgr.CreateAsync(new IdentityRole("Admin"));

            var adminEmail = "admin@example.com";
            var admin = await userMgr.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, FullName = "System Admin" };
                await userMgr.CreateAsync(admin, "Admin123!"); 
                await userMgr.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
