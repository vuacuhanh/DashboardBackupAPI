
namespace BackupDashboardBE.DAL.Constants
{
    public static class BackupState
    {
        public const string Success = "SUCCESS";
        public const string Warning = "WARNING";
        public const string Failed = "FAILED";

        // Map chính xác theo file Mô tả.csv
        public static string MapFromStateId(int stateId)
        {
            return stateId == 1 ? Success : Failed;
        }
    }
}
