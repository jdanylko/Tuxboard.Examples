using Tuxboard.Core.Infrastructure.Models;

namespace AsyncWidgets.Pages.Shared.Components.VisitorsChart;

public class VisitorsChartModel : WidgetModel
{
    /// <summary>JSON for the canvas's data-chart attribute (see charts.ts).</summary>
    public string ChartJson { get; set; } = "";
}
