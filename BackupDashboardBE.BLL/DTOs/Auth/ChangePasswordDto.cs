using System.ComponentModel.DataAnnotations;

namespace BackupDashboardBE.BLL.DTOs.Auth
{
    public class ChangePasswordDto
    {
        public string OldPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
        public string ConfirmNewPassword { get; set; } = null!;
    }
}
