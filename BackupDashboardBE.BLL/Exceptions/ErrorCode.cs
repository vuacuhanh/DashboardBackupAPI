using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupDashboardBE.BLL.Exceptions
{
    public static class ErrorCode
    {
        public const string BadRequest = "BAD_REQUEST";
        public const string Unauthorized = "UNAUTHORIZED";
        public const string Forbidden = "FORBIDDEN";
        public const string NotFound = "NOT_FOUND";
        public const string InternalServerError = "INTERNAL_SERVER_ERROR";

        public const string InvalidCredential = "INVALID_CREDENTIAL";
        public const string UserInactive = "USER_INACTIVE";
        public const string TokenInvalid = "TOKEN_INVALID";
        public const string TokenExpired = "TOKEN_EXPIRED";
    }
}
