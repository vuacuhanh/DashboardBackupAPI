
namespace BackupDashboardBE.DAL.Constants
{
    public static class BackupAction
    {
        public const string BackupInit = "backup init";
        //public const string Prune = "prune";
        //public const string Check = "check";
        //public const string Restore = "restore";

        // Map theo cột ActionId trong file dữ liệu log.csv
        public static string MapFromActionId(int actionId)
        {
            return actionId switch
            {
                1 => BackupInit,
                // Dự phòng tương lai VNPT cấu hình thêm
                //2 => Prune,
                //3 => Check,
                //_ => "unknown"
            };
        }
    }
}
