using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupDashboardBE.BLL.DTOs.Dashboard
{
    public class BackupScatterPointDto
    {
        public DateTime StartAt { get; set; }    
        public string ResourceName { get; set; } = null!;
        public int DurationSeconds { get; set; } 
        public string State { get; set; } = null!; 
        public decimal ProcessedGb { get; set; }
    }
}
