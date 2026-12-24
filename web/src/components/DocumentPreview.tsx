import { Paper, Stack, Title } from '@mantine/core'
import { PDFViewer } from '@react-pdf/renderer'
import type { CallsheetDraft } from '../types/callsheet'
import CallsheetDocument from './CallsheetDocument'

type DocumentPreviewProps = {
  callsheetDraft: CallsheetDraft
}

function DocumentPreview({ callsheetDraft }: DocumentPreviewProps) {
  return (
    <Paper component="section" aria-labelledby="preview-heading" withBorder p="md" flex={1} miw={0}>
      <Stack gap="xs">
        <Title id="preview-heading" order={2} size="h4">Document preview</Title>
        <PDFViewer aria-label="Callsheet PDF preview" width="100%" height={700}>
          <CallsheetDocument callsheetDraft={callsheetDraft} />
        </PDFViewer>
      </Stack>
    </Paper>
  )
}

export default DocumentPreview
