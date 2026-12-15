using Microsoft.AspNetCore.Mvc;
using Tuxboard.Core.Domain.Entities;

namespace AsyncWidgets.Pages.Shared.Components.BrowserChart;

[ViewComponent(Name = "browserchart")]
public class BrowserChartViewComponent : ViewComponent
{
    // Sample data: share of users by browser (percentages add up to 100).
    private static readonly (string Name, int Percentage, string Color)[] Browsers =
    [
        ("Chrome", 65, "#4285f4"),
        ("Safari", 18, "#34a853"),
        ("Edge", 5, "#0078d7"),
        ("Firefox", 3, "#ff7139"),
        ("Samsung Internet", 2, "#7e57c2"),
        ("Other", 7, "#9e9e9e")
    ];

    public IViewComponentResult Invoke(WidgetPlacement placement)
    {
        var slices = new List<BrowserSlice>();
        var from = 0;

        foreach (var (name, percentage, color) in Browsers)
        {
            slices.Add(new BrowserSlice(name, percentage, color, from, from + percentage));
            from += percentage;
        }

        return View("Default", new BrowserChartModel
        {
            Placement = placement,
            Slices = slices
        });
    }
}
