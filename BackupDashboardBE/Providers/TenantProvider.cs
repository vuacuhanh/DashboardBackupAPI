using BackupDashboardBE.BLL.Interfaces;
using BackupDashboardBE.DAL.Enums;
using System.Security.Claims;

namespace BackupDashboardBE.API.Providers
{
    public class TenantProvider : ITenantProvider
    {
        private readonly IHttpContextAccessor _http;

        public TenantProvider(IHttpContextAccessor http)
        {
            _http = http;
        }

        public int? CompanyId
        {
            get
            {
                var claim = _http.HttpContext?
                    .User.FindFirst("companyId");

                return claim == null ? null : int.Parse(claim.Value);
            }
        }

        public UserRole Role
        {
            get
            {
                var role = _http.HttpContext?
                    .User.FindFirst(ClaimTypes.Role)?.Value;

                if (string.IsNullOrEmpty(role))
                    return UserRole.User;

                return Enum.TryParse<UserRole>(role, out var parsed)
                    ? parsed
                    : UserRole.User;
            }
        }

        public bool IsSystemAdmin => Role == UserRole.SystemAdmin;
    }
}