import { Document, Page, StyleSheet, Text, View } from "@react-pdf/renderer"
import type { CallsheetDto } from "../api/generated/types"
import { calculateWorkDayDuration, formatDuration } from "../utils/time"

interface CallsheetDocumentProps {
  callsheetDraft: CallsheetDto
}

const styles = StyleSheet.create({
  page: {
    padding: 40,
    fontFamily: "Helvetica",
    fontSize: 12,
  },
  heading: {
    fontSize: 24,
    marginBottom: 16,
  },
  section: {
    marginTop: 20,
    gap: 4,
  },
  sectionHeading: {
    fontSize: 16,
    fontWeight: "bold",
    marginBottom: 4,
  },
})

function CallsheetDocument({ callsheetDraft }: CallsheetDocumentProps) {
  const { productionInfo, shootingDay, location, weather } = callsheetDraft
  const duration = calculateWorkDayDuration(shootingDay.workDayStart, shootingDay.workDayEnd)

  return (
    <Document title="Callsheet">
      <Page size="A4" style={styles.page}>
        <Text style={styles.heading}>Callsheet</Text>
        <Text>Production: {productionInfo.title ?? "Untitled callsheet"}</Text>
        <View style={styles.section} wrap={false}>
          <Text style={styles.sectionHeading}>Shooting day</Text>
          <Text>Date: {shootingDay.date ?? "—"}</Text>
          <Text>Day: {shootingDay.dayNumber ?? "—"} of {shootingDay.totalDays ?? "—"}</Text>
          <Text>Work day: {shootingDay.workDayStart ?? "—"} – {shootingDay.workDayEnd ?? "—"}</Text>
          <Text>Duration: {duration !== null ? formatDuration(duration) : "—"}</Text>
          <Text>Sunrise: {shootingDay.sunrise ?? "—"}</Text>
          <Text>Sunset: {shootingDay.sunset ?? "—"}</Text>
        </View>
        <View style={styles.section} wrap={false}>
          <Text style={styles.sectionHeading}>Location</Text>
          <Text>Name: {location.name ?? "—"}</Text>
          <Text>Address: {location.address ?? "—"}</Text>
          <Text>Latitude: {location.latitude ?? "—"}</Text>
          <Text>Longitude: {location.longitude ?? "—"}</Text>
        </View>
        <View style={styles.section} wrap={false}>
          <Text style={styles.sectionHeading}>Weather</Text>
          <Text>Conditions: {weather.conditions ?? "—"}</Text>
          <Text>Temperature (°C): {weather.temperature ?? "—"}</Text>
          <Text>Wind (m/s): {weather.wind ?? "—"}</Text>
          <Text>Precipitation (mm): {weather.precipitation ?? "—"}</Text>
        </View>
      </Page>
    </Document>
  )
}

export default CallsheetDocument
