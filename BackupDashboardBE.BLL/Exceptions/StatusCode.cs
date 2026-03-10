using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackupDashboardBE.BLL.Exceptions
{
    public enum StatusCode
    {
        [Display(Name = "Success")] OK = 200,
        [Display(Name = "Bad Request")] BadRequest = 400,
        [Display(Name = "Unauthorized")] Unauthorized = 401,
        [Display(Name = "Forbidden")] Forbidden = 403,
        [Display(Name = "Not Found")] NotFound = 404,
        [Display(Name = "Internal Server Error")] ServerError = 500
    }
}
