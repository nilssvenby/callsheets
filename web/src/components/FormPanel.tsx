import { Paper, Stack, Text, Title } from '@mantine/core'

function FormPanel() {
  return (
    <Paper component="section" aria-labelledby="forms-heading" withBorder p="md" flex={1} miw={0}>
      <Stack gap="xs">
        <Title id="forms-heading" order={2} size="h4">Forms</Title>
        <Text c="dimmed" size="sm">Callsheet forms will go here.</Text>
      </Stack>
    </Paper>
  )
}

export default FormPanel
