using BackupDashboardBE.DAL.Data;
using BackupDashboardBE.DAL.Entities;
using BackupDashboardBE.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace BackupDashboardBE.BLL.DataSeed
{
    public static class DataSeeder
    {
        public static async Task SeedDataAsync(AppDbContext dbContext)
        {
            await dbContext.Database.MigrateAsync();

            if (!await dbContext.Users.AnyAsync(u => u.Role == UserRole.SystemAdmin))
            {
                var adminUser = new User
                {
                    Username = "sysadmin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"), 
                    FullName = "Quản trị viên VNPT",
                    Email = "admin@vnpt.vn",
                    Role = UserRole.SystemAdmin,
                    IsActive = true,
                    CompanyId = null 
                };

                dbContext.Users.Add(adminUser);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}