import { Document, Page, StyleSheet, Text } from "@react-pdf/renderer"
import type { CallsheetDto } from "../api/generated/types"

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
})

function CallsheetDocument({ callsheetDraft }: CallsheetDocumentProps) {
  return (
    <Document title="Callsheet">
      <Page size="A4" style={styles.page}>
        <Text style={styles.heading}>Callsheet</Text>
        <Text>Production: {callsheetDraft.productionInfo.title ?? "Untitled callsheet"}</Text>
      </Page>
    </Document>
  )
}

export default CallsheetDocument
