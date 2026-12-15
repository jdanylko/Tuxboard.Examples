import { PlacementItem } from "./placementItem";

export class DragWidgetInfo {

    placementList: PlacementItem[];

    constructor(
        public placementId: string,
        public currentColumnIndex: number,
        public currentLayoutRowId: string,
        public previousColumnIndex: number,
        public previousLayoutRowId: string
    ) { }
}
