using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using System.Net;
using Layout_2.Pages.Shared.Components.AdvancedLayoutDialog;
using Tuxboard.Core.Configuration;
using Tuxboard.Core.Domain.Entities;
using Tuxboard.Core.Infrastructure.Models;
using Models;
using Extensions;
using Tuxboard.Core.Infrastructure.Services;

namespace Layout_2.Pages;

public class IndexModel(
    ILogger<IndexModel> logger,
    IDashboardService<Guid> service,
    IOptions<TuxboardConfig> options)
    : PageModel
{
    private readonly ILogger<IndexModel> _logger = logger;
    private readonly TuxboardConfig _config = options.Value;

    public Dashboard<Guid> Dashboard { get; set; } = null!;

    public async Task OnGet()
    {
        Dashboard = (await service.GetDashboardAsync(_config) ?? throw new InvalidOperationException("Dashboard not found."));
    }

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
        var dashboard = (await service.GetDashboardAsync(_config) ?? throw new InvalidOperationException("Dashboard not found."));

        return ViewComponent("tuxboardtemplate", dashboard);
    }

    /* Dialogs */
    public async Task<IActionResult> OnPostSimpleLayoutDialog()
    {
        var dashboard = (await service.GetDashboardAsync(_config) ?? throw new InvalidOperationException("Dashboard not found."));
        var layouts = dashboard.GetCurrentTab().GetLayouts().FirstOrDefault();
        var currentLayout = layouts?.LayoutRows.FirstOrDefault();

        var layoutTypes = await service.GetLayoutTypesAsync();
        if (currentLayout == null) return new NotFoundResult();
        var result = layoutTypes.Select(e => e.ToDto(currentLayout.LayoutTypeId)).ToList();

        return ViewComponent("simplelayoutdialog", result);
    }

    public async Task<IActionResult> OnPostSaveSimpleLayoutAsync([FromBody] SimpleLayoutRequest request)
    {
        var dashboard = (await service.GetDashboardAsync(_config) ?? throw new InvalidOperationException("Dashboard not found."));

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
        dashboard = (await service.GetDashboardAsync(_config) ?? throw new InvalidOperationException("Dashboard not found."));

        return ViewComponent("tuxboardtemplate", dashboard);
    }

    public async Task<IActionResult> OnPostAdvancedLayoutDialog()
    {
        var layoutRows = new List<LayoutRow>();

        var dashboard = (await service.GetDashboardAsync(_config) ?? throw new InvalidOperationException("Dashboard not found."));
        var layouts = dashboard.GetCurrentTab().GetLayouts().FirstOrDefault();
        if (layouts != null)
        {
            // There should ALWAYS be at least one LayoutRow.
            layoutRows = layouts.LayoutRows.ToList();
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


        var dashboard = (await service.GetDashboardAsync(_config) ?? throw new InvalidOperationException("Dashboard not found."));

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
}