import { Paper, Stack, TextInput, Title } from "@mantine/core"
import type { CallsheetDto } from "../api/generated/types"

type FormPanelProps = {
  callsheetDraft: CallsheetDto
  onTitleChange: (title: string) => void
}

function FormPanel({ callsheetDraft, onTitleChange }: FormPanelProps) {
  return (
    <Paper component="section" aria-labelledby="forms-heading" withBorder p="md" flex={1} miw={0}>
      <Stack gap="xs">
        <Title id="forms-heading" order={2} size="h4">Forms</Title>
        <TextInput
          label="Title"
          value={callsheetDraft.productionInfo.title ?? ""}
          onChange={event => onTitleChange(event.currentTarget.value)}
        />
      </Stack>
    </Paper>
  )
}

export default FormPanel
