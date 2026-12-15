using Tuxboard.Core.Infrastructure.Models;

namespace AsyncWidgets.Pages.Shared.Components.BrowserChart;

public class BrowserChartModel : WidgetModel
{
    public List<BrowserSlice> Slices { get; set; } = [];
}

/// <summary>
/// One slice of the pie. From/To are cumulative percentages (0-100) that
/// the CSS uses to position the slice, since CSS can't sum earlier siblings.
/// </summary>
public record BrowserSlice(string Name, int Percentage, string Color, int From, int To);
