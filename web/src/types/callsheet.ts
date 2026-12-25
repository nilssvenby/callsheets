import type { CallsheetDto } from "../api/generated/types"

export function createEmptyCallsheet(): CallsheetDto {
  return {
    productionInfo: {},
    shootingDay: {},
    location: {},
    weather: {},
    scenes: [],
    castCalls: [],
    contacts: [],
  }
}
