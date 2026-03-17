
namespace BackupDashboardBE.DAL.Constants
{
    public static class BackupAction
    {
        public const string BackupInit = "backup init";

        public static string MapFromActionId(int actionId)
        {
            return actionId switch
            {
                1 => BackupInit,
            };
        }
    }
}
