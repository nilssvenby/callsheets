import { Paper, Stack, Text, Title } from '@mantine/core'

function DocumentPreview() {
  return (
    <Paper component="section" aria-labelledby="preview-heading" withBorder p="md" flex={1} miw={0}>
      <Stack gap="xs">
        <Title id="preview-heading" order={2} size="h4">Document preview</Title>
        <Text c="dimmed" size="sm">The document preview will go here.</Text>
      </Stack>
    </Paper>
  )
}

export default DocumentPreview
