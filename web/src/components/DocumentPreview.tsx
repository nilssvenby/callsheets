import { Paper, Stack, Title } from '@mantine/core'
import { PDFViewer } from '@react-pdf/renderer'
import CallsheetDocument from './CallsheetDocument'

function DocumentPreview() {
  return (
    <Paper component="section" aria-labelledby="preview-heading" withBorder p="md" flex={1} miw={0}>
      <Stack gap="xs">
        <Title id="preview-heading" order={2} size="h4">Document preview</Title>
        <PDFViewer aria-label="Callsheet PDF preview" width="100%" height={700}>
          <CallsheetDocument productionInfo={{ title: 'Sample production' }} />
        </PDFViewer>
      </Stack>
    </Paper>
  )
}

export default DocumentPreview
