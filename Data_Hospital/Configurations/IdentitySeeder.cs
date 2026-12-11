using Data_Hospital.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Hospital.Configurations
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles = { "Admin", "Doctor", "Patient" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                }
            }
        }
        
        public static async Task SeedAdminAsync(UserManager<User> usermanager, string password
        )
        {
            var adminUsername = "admin";
            var adminEmail = "admin@mail.bg";

            var user = await usermanager.FindByNameAsync(adminUsername);

            if (user == null)
            {
                user = new User
                {
                    UserName = adminUsername,
                    Email = adminEmail,
                    FirstName = adminUsername,
                    LastName = adminUsername,
                };

                var result = await usermanager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    throw new Exception("Failed to create admin user");
                }

                var roleResult = await usermanager.AddToRoleAsync(user, "Admin");

                if (!roleResult.Succeeded)
                {
                    throw new Exception("Failed to assign admin role to user");
                }
            }
            else if(!await usermanager.IsInRoleAsync(user, "Admin"))
            {
                throw new Exception("Admin username is already taken");
            }
        }
    }
}
