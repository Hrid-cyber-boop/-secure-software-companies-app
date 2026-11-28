using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SSD_Lab1.Models;

namespace SSD_Lab1.Data
{
    /// <summary>
    /// Seeds the database with required roles, users and company records.
    /// User passwords are retrieved securely from configuration.
    /// </summary>
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();

            // 1. Ensure required roles exist
            string[] roleNames = { "Supervisor", "Employee" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Seed Supervisor User
            string supervisorEmail = "supervisor@ssdlab1.com";
            var supervisorUser = await userManager.FindByEmailAsync(supervisorEmail);

            if (supervisorUser == null)
            {
                var supervisorPassword = configuration["SeedUsers:SupervisorPassword"]
                    ?? throw new InvalidOperationException("Supervisor password is missing.");

                supervisorUser = new ApplicationUser
                {
                    UserName = supervisorEmail,
                    Email = supervisorEmail,
                    FirstName = "Supervisor",
                    LastName = "Admin",
                    City = "Hamilton",
                    PhoneNumber = "905-555-0100",
                    EmailConfirmed = true
                };

                var createSupervisorResult = await userManager.CreateAsync(
                    supervisorUser, supervisorPassword);

                if (createSupervisorResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(supervisorUser, "Supervisor");
                }
                else
                {
                    throw new InvalidOperationException(
                        "Failed to create Supervisor account.");
                }
            }

            // 3. Seed Employee User
            string employeeEmail = "employee@ssdlab1.com";
            var employeeUser = await userManager.FindByEmailAsync(employeeEmail);

            if (employeeUser == null)
            {
                var employeePassword = configuration["SeedUsers:EmployeePassword"]
                    ?? throw new InvalidOperationException("Employee password is missing.");

                employeeUser = new ApplicationUser
                {
                    UserName = employeeEmail,
                    Email = employeeEmail,
                    FirstName = "Jane",
                    LastName = "Employee",
                    City = "Toronto",
                    PhoneNumber = "416-555-0101",
                    EmailConfirmed = true
                };

                var createEmployeeResult = await userManager.CreateAsync(
                    employeeUser, employeePassword);

                if (createEmployeeResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(employeeUser, "Employee");
                }
                else
                {
                    throw new InvalidOperationException(
                        "Failed to create Employee account.");
                }
            }

            // 4. Seed initial Company records if table is empty
            if (!await context.Companies.AnyAsync())
            {
                var companies = new List<Company>
                {
                    new Company
                    {
                        Name = "Shopify Inc.",
                        YearsInBusiness = 18,
                        Website = "https://www.shopify.com",
                        Province = "ON"
                    },
                    new Company
                    {
                        Name = "OpenText Corporation",
                        YearsInBusiness = 33,
                        Website = "https://www.opentext.com",
                        Province = "ON"
                    },
                    new Company
                    {
                        Name = "Constellation Software",
                        YearsInBusiness = 29,
                        Website = "https://www.csisuite.com",
                        Province = "ON"
                    },
                    new Company
                    {
                        Name = "CGI Inc.",
                        YearsInBusiness = 48,
                        Website = "https://www.cgi.com",
                        Province = "QC"
                    }
                };

                await context.Companies.AddRangeAsync(companies);
                await context.SaveChangesAsync();
            }
        }
    }
}