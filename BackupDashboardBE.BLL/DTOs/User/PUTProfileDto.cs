using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupDashboardBE.BLL.DTOs.User
{
    public class PUTProfileDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
