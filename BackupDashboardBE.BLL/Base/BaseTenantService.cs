using BackupDashboardBE.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BackupDashboardBE.BLL.Base
{
    public abstract class BaseTenantService
    {
        protected readonly ITenantProvider Tenant;

        protected BaseTenantService(ITenantProvider tenant)
        {
            Tenant = tenant;
        }

        protected IQueryable<T> ApplyTenantFilter<T>(
            IQueryable<T> query,
            Expression<Func<T, bool>> tenantPredicate)
        {
            if (!Tenant.IsSystemAdmin)
                query = query.Where(tenantPredicate);

            return query;
        }
    }
}
