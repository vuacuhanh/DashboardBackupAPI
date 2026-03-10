using BackupDashboardBE.BLL.LogParsing;
namespace BackupDashboardBE.BLL.Interfaces
{
    public interface ILogParser
    {
        ParseResult Parse(string rawMessage);
    }
}
