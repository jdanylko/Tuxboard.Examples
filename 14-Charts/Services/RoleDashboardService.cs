using AsyncWidgets.Data.Context;
using AsyncWidgets.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tuxboard.Core.Data.Extensions;
using Tuxboard.Core.Domain.Entities;

namespace AsyncWidgets.Services;

public class RoleDashboardService : IRoleDashboardService
{
    private readonly ITuxboardRoleDbContext _context;
    private readonly UserManager<TuxboardUser> _userManager;
    private readonly RoleManager<TuxboardRole> _roleManager;

    public RoleDashboardService(ITuxboardRoleDbContext context,
        UserManager<TuxboardUser> userManager,
        RoleManager<TuxboardRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<DashboardDefault> GetDashboardTemplateByRoleAsync(TuxboardUser user)
    {
        var roleName = await GetRoles(user);
        var role = string.IsNullOrEmpty(roleName)
            ? null
            : await _roleManager.FindByNameAsync(roleName);
        var roleDashboard = role == null
            ? null
            : await _context.RoleDefaultDashboards.FirstOrDefaultAsync(e => e.RoleId == role.Id);
        var dashboard = roleDashboard == null
            ? null
            : await _context.GetDashboardDefaultAsync(roleDashboard.DefaultDashboardId);

        return dashboard
            ?? await _context.GetDashboardTemplateForAsync()
            ?? throw new InvalidOperationException("No default dashboard template found.");
    }

    private async Task<string> GetRoles(TuxboardUser user)
    {
        // *COULD* have more than one role; we just want the first one.
        var roles = await _userManager.GetRolesAsync(user);
        return (roles.Count == 1
            ? roles.FirstOrDefault()
            : string.Empty)!;
    }
}