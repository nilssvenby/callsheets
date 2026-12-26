import { Paper, Stack, Title } from "@mantine/core"
import { PDFViewer } from "@react-pdf/renderer"
import type { CallsheetDto } from "../api/generated/types"
import CallsheetDocument from "./CallsheetDocument"
import { memo } from "react"

type DocumentPreviewProps = {
  callsheetDraft: CallsheetDto
}

function DocumentPreview({ callsheetDraft }: DocumentPreviewProps) {
  return (
    <Paper component="section" aria-labelledby="preview-heading" withBorder p="md" flex={1} miw={0} mih={0}>
      <Stack h="100%" gap="xs">
        <Title id="preview-heading" order={2} size="h4">Document preview</Title>
        <PDFViewer aria-label="Callsheet PDF preview" width="100%" style={{ flex: 1, minHeight: 0 }}>
          <CallsheetDocument callsheetDraft={callsheetDraft} />
        </PDFViewer>
      </Stack>
    </Paper>
  )
}

export default memo(DocumentPreview)
