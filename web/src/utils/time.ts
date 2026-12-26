function minutesSinceMidnight(time: string | null | undefined): number | null {
  // Accept browser and API times at minute precision.
  if (!time || !/^([01]\d|2[0-3]):[0-5]\d(?::[0-5]\d(?:\.\d{1,7})?)?$/.test(time)) {
    return null
  }

  const [hours, minutes] = time.split(":").map(Number)
  return hours * 60 + minutes
}

export function calculateWorkDayDuration(
  start: string | null | undefined,
  end: string | null | undefined
): number | null {
  const startMinutes = minutesSinceMidnight(start)
  const endMinutes = minutesSinceMidnight(end)

  if (startMinutes === null || endMinutes === null) {
    return null
  }

  const duration = endMinutes - startMinutes
  return duration < 0 ? duration + 24 * 60 : duration
}

export function formatDuration(minutes: number): string {
  const hours = Math.floor(minutes / 60)
  const remainingMinutes = minutes % 60

  return `${hours}h ${String(remainingMinutes).padStart(2, "0")}min`
}
