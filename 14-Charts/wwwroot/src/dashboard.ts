import { defaultDashboardSelector, defaultTuxbarSelector, ready } from "./tuxboard/common";
import { Tuxbar } from "./tuxboard/tuxbar/Tuxbar";
import { Tuxboard } from "./tuxboard/tuxboard";

ready(() => {
    // Pages without a dashboard (home when logged out, login, register) have nothing to set up.
    if (!document.querySelector(defaultDashboardSelector)) return;

    const dashboard = new Tuxboard();
    dashboard.initialize();

    const tuxbar = new Tuxbar(dashboard, defaultTuxbarSelector);
    tuxbar.initialize();
})
