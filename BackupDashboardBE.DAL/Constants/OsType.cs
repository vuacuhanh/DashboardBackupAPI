

namespace BackupDashboardBE.DAL.Constants
{
    public static class OsType
    {
        public const string Windows = "Windows"; 
        public const string Linux = "Linux";
        public const string MacOS = "MacOS";
        public const string Unknown = "Unknown";

        // Cung cấp một hàm nhận diện tự động từ chuỗi raw_message
        public static string DetectFromMessage(string rawMessage)
        {
            if (string.IsNullOrEmpty(rawMessage)) return Unknown;

            if (rawMessage.Contains("Microsoft Windows") || rawMessage.Contains("C:\\") || rawMessage.Contains("D:\\"))
                return Windows;

            if (rawMessage.Contains("Linux") || rawMessage.Contains("/usr/bin/"))
                return Linux;

            return Unknown;
        }
    }
}
