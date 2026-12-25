import type { CallsheetDto } from "../api/generated/types"

export type CallsheetDraft = Pick<CallsheetDto, "productionInfo">
