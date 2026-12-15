using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Tuxboard.Core.Domain.Entities;

namespace AsyncWidgets.Pages.Shared.Components.VisitorsChart;

[ViewComponent(Name = "visitorschart")]
public class VisitorsChartViewComponent : ViewComponent
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // Sample data: visitors per month. Replace with a real query.
    private static readonly string[] Months =
        ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

    private static readonly int[] Visitors = [1200, 1350, 1280, 1500, 1720, 1650, 1900, 2100, 1980, 2250, 2400, 2600];

    public IViewComponentResult Invoke(WidgetPlacement placement)
    {
        // The shape matches ChartSpec in wwwroot/src/tuxboard/charts.ts.
        var spec = new
        {
            type = "line",
            labels = Months,
            datasets = new[]
            {
                new
                {
                    label = "Visitors",
                    data = Visitors,
                    borderColor = "#4285f4",
                    backgroundColor = "rgba(66, 133, 244, 0.15)",
                    fill = true,
                    tension = 0.3
                }
            }
        };

        return View("Default", new VisitorsChartModel
        {
            Placement = placement,
            ChartJson = JsonSerializer.Serialize(spec, Json)
        });
    }
}
