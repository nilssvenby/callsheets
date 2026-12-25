import { Button, Group, TextInput, Title } from "@mantine/core"

function AppToolbar() {
  return (
    <Group h="100%" px="md" justify="space-between" wrap="nowrap">
      <Title order={1} size="h3" flex="0 0 auto">Callsheets</Title>

      <Group gap="xs" wrap="nowrap" miw={0} style={{ overflowX: "auto" }}>
        <TextInput
          aria-label="Callsheet id"
          placeholder="Enter callsheet id..."
          w={220}
          flex="0 0 auto"
        />
        <Button variant="default">Load</Button>
        <Button variant="default">Clone</Button>
        <Button variant="default">Save</Button>
        <Button>Export</Button>
      </Group>
    </Group>
  )
}

export default AppToolbar
