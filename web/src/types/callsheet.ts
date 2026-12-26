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

export type DocumentChangeHandler = <K extends keyof CallsheetDto>(
  section: K,
  value: CallsheetDto[K]
) => void
