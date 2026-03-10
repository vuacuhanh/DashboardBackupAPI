using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupDashboardBE.BLL.Exceptions
{
    public abstract class CoreException : Exception
    {
        public string ErrorCode { get; }
        public StatusCode StatusCode { get; }

        protected CoreException(StatusCode statusCode, string errorCode, string? message = null)
            : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
        }
    }

    public class ErrorException : CoreException
    {
        public ErrorException(StatusCode statusCode, string errorCode, string? message = null)
            : base(statusCode, errorCode, message)
        {
        }
    }
}
