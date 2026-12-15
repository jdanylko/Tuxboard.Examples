import { TuxMessageType } from "./tuxMessageType";

export class TuxViewMessage {
    constructor(
        public id: string,
        public success: boolean,
        public text: string,
        public type: TuxMessageType
    ) { }
}
