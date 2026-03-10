using BackupDashboardBE.BLL.Interfaces;
using System.Globalization;

using System.Text.RegularExpressions;


namespace BackupDashboardBE.BLL.LogParsing
{
    public class ResticLogParser : ILogParser
    {
        // 1. Regex tìm tổng dung lượng quét và tổng số file
        private static readonly Regex ScanRegex = new Regex(
            @"scan finished in [^:]+:\s*(\d+)\s+files,\s*([\d\.]+)\s*(TiB|GiB|MiB|KiB|B)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // 2. Regex tìm dung lượng thêm mới và thực lưu
        private static readonly Regex AddedRegex = new Regex(
            @"Added to the repository:\s*([\d\.]+)\s*(TiB|GiB|MiB|KiB|B)\s*\(([\d\.]+)\s*(TiB|GiB|MiB|KiB|B)\s*stored\)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // 3. Regex tìm thời gian chạy tổng cộng
        private static readonly Regex DurationRegex = new Regex(
            @"processed .*? in (\d+:\d+(?::\d+)?|\d+(?:\.\d+)?s)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // 4. Regex tìm file mới, file thay đổi
        private static readonly Regex FileStatsRegex = new Regex(
            @"Files:\s+(\d+)\s+new,\s+(\d+)\s+changed",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // 5. Regex tìm Snapshot ID
        private static readonly Regex SnapshotRegex = new Regex(
            @"snapshot\s+([a-f0-9]+)\s+saved",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public ParseResult Parse(string rawMessage)
        {
            var result = new ParseResult { IsSuccess = true };

            if (string.IsNullOrWhiteSpace(rawMessage))
            {
                result.IsSuccess = false;
                result.ErrorMessage = "Log trống";
                return result;
            }

            // 1. Phân tích trạng thái Parent Snapshot
            result.HasParentSnapshot = rawMessage.Contains("using parent snapshot");

            // 2. Phân tích lỗi nếu có (Fatal/Error)
            if (Regex.IsMatch(rawMessage, "(fatal|error)", RegexOptions.IgnoreCase))
            {
                result.IsSuccess = false;
                // Lấy dòng chứa lỗi để hiển thị
                var lines = rawMessage.Split('\n');
                result.ErrorMessage = lines.FirstOrDefault(l => l.Contains("Fatal:") || l.Contains("error:"))?.Trim();
            }

            // 3. Bóc tách Tổng file và Tổng dung lượng quét (Processed)
            var scanMatch = ScanRegex.Match(rawMessage);
            if (scanMatch.Success)
            {
                result.TotalFiles = int.Parse(scanMatch.Groups[1].Value);
                result.ProcessedGb = ConvertToGb(scanMatch.Groups[2].Value, scanMatch.Groups[3].Value);
            }

            // 4. Bóc tách Dung lượng tăng thêm (Added) và Thực lưu (Stored)
            var addedMatch = AddedRegex.Match(rawMessage);
            if (addedMatch.Success)
            {
                result.AddedGb = ConvertToGb(addedMatch.Groups[1].Value, addedMatch.Groups[2].Value);
                result.StoredGb = ConvertToGb(addedMatch.Groups[3].Value, addedMatch.Groups[4].Value);
            }

            // 5. Bóc tách Thời gian chạy
            var durationMatch = DurationRegex.Match(rawMessage);
            if (durationMatch.Success)
            {
                result.DurationSeconds = ParseDuration(durationMatch.Groups[1].Value);
            }

            // 6. Bóc tách Chi tiết file (New / Changed)
            var fileStatsMatch = FileStatsRegex.Match(rawMessage);
            if (fileStatsMatch.Success)
            {
                result.NewFiles = int.Parse(fileStatsMatch.Groups[1].Value);
                result.ChangedFiles = int.Parse(fileStatsMatch.Groups[2].Value);
            }

            // 7. Bóc tách Snapshot ID
            var snapshotMatch = SnapshotRegex.Match(rawMessage);
            if (snapshotMatch.Success)
            {
                result.SnapshotId = snapshotMatch.Groups[1].Value;
            }

            return result;
        }

        /// Quy đổi mọi đơn vị (TiB, MiB, KiB, B) về chung chuẩn GiB (Gigabyte)
        private static decimal ConvertToGb(string valueStr, string unit)
        {
            if (!decimal.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value))
                return 0;

            return unit.ToUpper() switch
            {
                "TIB" => value * 1024m,
                "GIB" => Math.Round(value, 3),
                "MIB" => Math.Round(value / 1024m, 3),
                "KIB" => Math.Round(value / (1024m * 1024m), 3),
                "B" => Math.Round(value / (1024m * 1024m * 1024m), 3),
                _ => value
            };
        }

        /// huyển đổi chuỗi thời gian thành Tổng số giây
        private static int ParseDuration(string timeStr)
        {
            if (timeStr.EndsWith("s", StringComparison.OrdinalIgnoreCase))
            {
                var secStr = timeStr.TrimEnd('s', 'S');
                if (decimal.TryParse(secStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal sec))
                {
                    return (int)Math.Round(sec);
                }
                return 0;
            }
            var parts = timeStr.Split(':');
            if (parts.Length == 2)
            {
                int m = int.Parse(parts[0]);
                int s = int.Parse(parts[1]);
                return m * 60 + s;
            }
            else if (parts.Length == 3)
            {
                int h = int.Parse(parts[0]);
                int m = int.Parse(parts[1]);
                int s = int.Parse(parts[2]);
                return h * 3600 + m * 60 + s;
            }
            return 0;
        }
    }
}
