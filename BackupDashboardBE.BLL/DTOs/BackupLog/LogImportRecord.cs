using CsvHelper.Configuration.Attributes;
namespace BackupDashboardBE.BLL.DTOs.BackupLog
{
    public class LogImportRecord
    {
        [Name("actionName")] public string ActionName { get; set; } = "";
        [Name("Id")] public long Id { get; set; }
        [Name("ActionId")] public int ActionId { get; set; }
        [Name("StateId")] public int StateId { get; set; }
        [Name("Message")] public string Message { get; set; } = "";
        [Name("CreatedAt")] public DateTime CreatedAt { get; set; }
        [Name("UserId")] public int UserId { get; set; } 
        [Name("ResourceName")] public string ResourceName { get; set; } = "";
    }
}
