using HealthcareSystem.Application.Context;
using HealthcareSystem.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace HealthcareSystem.Infrastructure.Data
{


    public class DbInitializer : IDbInitializer, IDisposable
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DbInitializer(
            AppDbContext context,
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task InitializeAsync()
        {
            //  Apply Migrations
            await _context.Database.MigrateAsync();

            //  Seed Roles
            await SeedRoles();

            //  Seed Admin
            await SeedAdminUser();
        }

        private async Task SeedRoles()
        {
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                    await _roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        private async Task SeedAdminUser()
        {
            var adminEmail = "admin@admin.com";

            var admin = await _userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(admin, "Admin@123");

                if (result.Succeeded)
                    await _userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        //  Dispose
        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
