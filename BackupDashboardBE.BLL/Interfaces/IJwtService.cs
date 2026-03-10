using BackupDashboardBE.DAL.Entities;
namespace BackupDashboardBE.BLL.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
    }
}
