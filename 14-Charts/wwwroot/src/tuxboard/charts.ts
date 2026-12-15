import {
    BarController,
    BarElement,
    CategoryScale,
    Chart,
    ChartDataset,
    Filler,
    Legend,
    LinearScale,
    LineController,
    LineElement,
    PointElement,
    Tooltip
} from "chart.js";

// Register only what the widgets use so the bundle stays small.
// To support another chart type, import its controller and element here.
Chart.register(
    BarController, BarElement,
    LineController, LineElement, PointElement,
    CategoryScale, LinearScale,
    Filler, Legend, Tooltip
);

/** What a widget view puts in a canvas's data-chart attribute (as JSON). */
export interface ChartSpec {
    type: "line" | "bar";
    labels: string[];
    datasets: ChartDataset[];
}

/**
 * Draws every <canvas data-chart="..."> inside root.
 * Widgets arrive as HTML set with innerHTML, so their own <script> tags never run;
 * call this after the HTML is in the page.
 */
export const initCharts = (root: ParentNode) => {
    root.querySelectorAll<HTMLCanvasElement>("canvas[data-chart]").forEach(canvas => {
        Chart.getChart(canvas)?.destroy();

        const spec = JSON.parse(canvas.dataset.chart ?? "null") as ChartSpec | null;
        if (!spec) return;

        new Chart(canvas, {
            type: spec.type,
            data: { labels: spec.labels, datasets: spec.datasets },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: { legend: { display: spec.datasets.length > 1 } }
            }
        });
    });
};
