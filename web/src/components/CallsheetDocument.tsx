import { Document, Page, StyleSheet, Text } from '@react-pdf/renderer'

const styles = StyleSheet.create({
  page: {
    padding: 40,
    fontFamily: 'Helvetica',
    fontSize: 12,
  },
  heading: {
    fontSize: 24,
    marginBottom: 16,
  },
})

function CallsheetDocument() {
  return (
    <Document title="Callsheet">
      <Page size="A4" style={styles.page}>
        <Text style={styles.heading}>Callsheet</Text>
        <Text>Production: Sample production</Text>
      </Page>
    </Document>
  )
}

export default CallsheetDocument
