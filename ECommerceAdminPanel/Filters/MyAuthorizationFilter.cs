using Hangfire.Dashboard;

namespace ECommerceAdminPanel.Web.Filters
{
    public class MyAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            // Development ortamında her isteğe izin ver
            return true;
        }
    }
}
