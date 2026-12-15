using System.Net;
using System.Security.Claims;
using CreatingWidgets.Extensions;
using CreatingWidgets.Identity;
using CreatingWidgets.Models;
using CreatingWidgets.Pages.Shared.Components.AddWidgetDialog;
using CreatingWidgets.Pages.Shared.Components.AdvancedLayoutDialog;
using CreatingWidgets.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using Tuxboard.Core.Configuration;
using Tuxboard.Core.Domain.Dto;
using Tuxboard.Core.Domain.Entities;
using Tuxboard.Core.Infrastructure.Models;
using Tuxboard.Core.Infrastructure.Services;

namespace CreatingWidgets.Pages;

public class IndexModel(
    ILogger<IndexModel> logger,
    IDashboardService<Guid> service,
    IRoleDashboardService roleDashboardService,
    IWidgetRoleService widgetRoleService,
    UserManager<TuxboardUser> userManager,
    IOptions<TuxboardConfig> options)
    : PageModel
{
    private readonly ILogger<IndexModel> _logger = logger;
    private readonly TuxboardConfig _config = options.Value;

    public Dashboard<Guid> Dashboard { get; set; } = null!;
    public bool HasDashboard => Dashboard != null;

    public async Task OnGet()
    {
        var id = GetIdentity();
        if (id != Guid.Empty)
        {
            Dashboard = await service.DashboardExistsForAsync(id)
                ? (await service.GetDashboardForAsync(_config, id) ?? throw new InvalidOperationException("Dashboard not found."))
                : await GetDashboardByRole(id);
        }
    }

    private async Task<TuxboardUser> GetTuxboardUser(Guid id) 
        => (await userManager.FindByIdAsync(id.ToString()))!;

    private async Task<Dashboard<Guid>> GetDashboardByRole(Guid id)
    {
        var user = await GetTuxboardUser(id);

        // If we can't find the user, load the default dashboard.
        if (user == null) 
            return (await service.GetDashboardAsync(_config) ?? throw new InvalidOperationException("Dashboard not found."));

        var template = await roleDashboardService.GetDashboardTemplateByRoleAsync(user);
        await service.CreateDashboardFromAsync(template, id);

        return (await service.GetDashboardForAsync(_config, id) ?? throw new InvalidOperationException("Dashboard not found."));
    }

    private Guid GetIdentity()
    {
        var claim = User?.FindFirst(ClaimTypes.NameIdentifier);
        return claim != null 
            ? new Guid(claim.Value)
            : Guid.Empty;
    }
    
    /* Postbacks */

    public async Task<IActionResult> OnPostSaveWidgetPosition([FromBody] PlacementParameter model)
    {
        var placement = await service.SaveWidgetPlacementAsync(model);

        if (placement == null)
        {
            return StatusCode((int)HttpStatusCode.InternalServerError,
                $"Widget Placement (id:{model.PlacementId}) was NOT saved.");
        }

        return new OkObjectResult("Widget Placement was saved.");
    }

    public async Task<IActionResult> OnPostRefresh()
    {
        var id = GetIdentity();

        var dashboard = (await service.GetDashboardForAsync(_config, id) ?? throw new InvalidOperationException("Dashboard not found."));

        return ViewComponent("tuxboardtemplate", dashboard);
    }

    public async Task<IActionResult> OnPostRemoveWidgetAsync([FromBody] RemoveWidgetRequest request)
    {
        var id = GetIdentity();

        var dashboard = (await service.GetDashboardForAsync(_config, id) ?? throw new InvalidOperationException("Dashboard not found."));

        // Use this as a way to identify a widget placement IN A DASHBOARD.
        var placement = dashboard.GetCurrentTab().GetWidgetPlacements()
            .FirstOrDefault(e => e.WidgetPlacementId == request.WidgetId);

        if (placement == null)
            return new NotFoundResult();

        await service.RemoveWidgetAsync(placement.WidgetPlacementId);

        return new OkResult();
    }

    public async Task<IActionResult> OnPostSetWidgetStateAsync([FromBody] WidgetStateRequest request)
    {
        var widget = await service.UpdateCollapsedAsync(request.WidgetPlacementId, request.Collapsed);
        return widget != null
            ? new OkResult()
            : new NotFoundResult();
    }

    /* Dialogs */

    /* Simple Layout Dialog */
    public async Task<IActionResult> OnPostSimpleLayoutDialog()
    {
        var id = GetIdentity();

        var dashboard = (await service.GetDashboardForAsync(_config, id) ?? throw new InvalidOperationException("Dashboard not found."));
        var layouts = dashboard.GetCurrentTab().GetLayouts().FirstOrDefault();
        var currentLayout = layouts?.LayoutRows.FirstOrDefault();

        var layoutTypes = await service.GetLayoutTypesAsync();
        var result = layoutTypes.Select(e => e.ToDto(currentLayout!.LayoutTypeId)).ToList();

        return ViewComponent("simplelayoutdialog", result);
    }

    public async Task<IActionResult> OnPostSaveSimpleLayoutAsync([FromBody] SimpleLayoutRequest request)
    {
        var id = GetIdentity();

        var dashboard = (await service.GetDashboardForAsync(_config, id) ?? throw new InvalidOperationException("Dashboard not found."));

        // Since we only have a single layout for this example, we can grab the first one.
        var tab = dashboard.GetCurrentTab();
        var layouts = tab.GetLayouts().FirstOrDefault();

        // LayoutRows have a LayoutType. If we change the LayoutType, the LayoutRow will update on next reload.
        var currentLayoutRow = layouts?.LayoutRows?.FirstOrDefault();
        if (currentLayoutRow != null)
        {
            await service.ChangeLayoutRowToAsync(currentLayoutRow, request.LayoutTypeId);
        }

        // Refresh
        dashboard = (await service.GetDashboardForAsync(_config, id) ?? throw new InvalidOperationException("Dashboard not found."));

        return ViewComponent("tuxboardtemplate", dashboard);
    }

    /* Advanced Layout Dialog */

    public async Task<IActionResult> OnPostAdvancedLayoutDialog()
    {
        var id = GetIdentity();

        var layoutRows = new List<LayoutRow>();

        var dashboard = (await service.GetDashboardForAsync(_config, id) ?? throw new InvalidOperationException("Dashboard not found."));
        var layouts = dashboard.GetCurrentTab().GetLayouts().FirstOrDefault();
        if (layouts != null)
        {
            layoutRows.AddRange(layouts.LayoutRows.ToList());
        }

        var layoutTypes = await service.GetLayoutTypesAsync();

        return ViewComponent("advancedlayoutdialog", new AdvancedLayoutModel
        {
            LayoutRows = layoutRows.ToList(),
            LayoutTypes = layoutTypes
        });
    }

    public async Task<IActionResult> OnPostGetLayoutTypeAsync([FromBody] LayoutTypeRequest request)
    {
        var layoutTypes = await service.GetLayoutTypesAsync();
        var layoutType = layoutTypes.FirstOrDefault(e => e.LayoutTypeId == request.Id);
        if (layoutType == null) return new NotFoundResult();

        return ViewComponent("advancedlayoutrow", new LayoutRow
        {
            LayoutRowId = Guid.Empty,
            LayoutTypeId = request.Id,
            RowIndex = 0,
            LayoutType = layoutType
        });
    }

    public async Task<IActionResult> OnPostSaveAdvancedLayoutAsync([FromBody] AdvancedLayoutRequest request)
    {
        await service.SaveLayoutAsync(request.TabId, request.LayoutList
            .Select(e =>
                new LayoutOrder
                {
                    LayoutRowId = e.LayoutRowId.Equals(Guid.Empty)
                        ? new Guid()
                        : e.LayoutRowId,
                    TypeId = e.TypeId,
                    Index = e.Index
                })
            .ToList());


        var id = GetIdentity();

        var dashboard = (await service.GetDashboardForAsync(_config, id) ?? throw new InvalidOperationException("Dashboard not found."));

        return ViewComponent("tuxboardtemplate", dashboard);
    }

    public async Task<IActionResult> OnPostCanDeleteLayoutRowAsync([FromBody] CanDeleteRequest request)
    {
        var result = await service.CanDeleteLayoutRowAsync(request.TabId, request.LayoutRowId);

        return result
            ? new OkObjectResult(new CanDeleteResponse(request.LayoutRowId, string.Empty))
            : new ConflictObjectResult(new CanDeleteResponse(request.LayoutRowId,
                "Cannot delete Layout Row. Row contains widgets."));
    }

    /* Add Widget Dialog */

    public async Task<IActionResult> OnPostAddWidgetsDialog()
    {
        List<WidgetDto> widgets = new();

        var id = GetIdentity();
        if (id == Guid.Empty)
        {
            var user = await GetTuxboardUser(id);
            widgets.AddRange(
                (await widgetRoleService.GetWidgetsByRoleAsync(user))
                .Select(r => r.ToDto())
                .ToList()
            );
        }
        else
        {
            widgets.AddRange(
                (await widgetRoleService.GetDefaultWidgetsAsync())
                .Select(r => r.ToDto())
                .ToList()
            );
        }

        return ViewComponent("addwidgetdialog", new AddWidgetModel { Widgets = widgets });
    }

    public async Task<IActionResult> OnPostAddWidgetAsync([FromBody] AddWidgetRequest request)
    {
        var id = GetIdentity();

        var dashboard = (await service.GetDashboardForAsync(_config, id) ?? throw new InvalidOperationException("Dashboard not found."));

        var baseWidget = await service.GetWidgetAsync(request.WidgetId);

        if (baseWidget == null) return new NotFoundResult();

        var layoutRow = dashboard.GetFirstLayoutRow();
        if (layoutRow != null)
        {
            var placement = layoutRow.CreateFromWidget(baseWidget);
            // placement object can be set to any other layout row chosen;
            // default is first layout row, first column.
            await service.AddWidgetPlacementAsync(placement);
        }

        return new OkResult();
    }
}