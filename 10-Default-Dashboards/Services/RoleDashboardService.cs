using DefaultDashboards.Data.Context;
using DefaultDashboards.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tuxboard.Core.Data.Extensions;
using Tuxboard.Core.Domain.Entities;

namespace DefaultDashboards.Services;

public class RoleDashboardService(
    ITuxboardRoleDbContext context,
    UserManager<TuxboardUser> userManager,
    RoleManager<TuxboardRole> roleManager)
    : IRoleDashboardService
{
    public async Task<bool> DashboardExistsForAsync(Guid userId) => 
        await context.DashboardExistsForAsync(userId);

    public async Task<DashboardDefault> GetDashboardTemplateByRoleAsync(TuxboardUser user)
    {
        var roleName = await GetRoles(user);
        var role = string.IsNullOrEmpty(roleName)
            ? null
            : await roleManager.FindByNameAsync(roleName);
        var roleDashboard = role == null
            ? null
            : await context.RoleDefaultDashboards.FirstOrDefaultAsync(e => e.RoleId == role.Id);
        var dashboard = roleDashboard == null
            ? null
            : await context.GetDashboardDefaultAsync(roleDashboard.DefaultDashboardId);

        return dashboard
            ?? await context.GetDashboardTemplateForAsync()
            ?? throw new InvalidOperationException("No default dashboard template found.");
    }

    private async Task<string> GetRoles(TuxboardUser user)
    {
        // *COULD* have more than one role; we just want the first one.
        var roles = await userManager.GetRolesAsync(user);
        return (roles.Count == 1
            ? roles.FirstOrDefault()
            : string.Empty)!;
    }
}