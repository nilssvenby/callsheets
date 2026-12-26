import { Button, Flex, TextInput } from "@mantine/core"

export type CallsheetActionsProps = {
  callsheetId: string
  onCallsheetIdChange: (value: string) => void
  mobile?: boolean
}

function CallsheetActions({ callsheetId, onCallsheetIdChange, mobile = false }: CallsheetActionsProps) {
  return (
    <Flex direction={mobile ? "column" : "row"} gap="xs">
      <TextInput
        label={mobile ? "Callsheet ID" : undefined}
        aria-label={mobile ? undefined : "Callsheet ID"}
        placeholder="Enter callsheet ID..."
        data-autofocus={mobile || undefined}
        w={mobile ? "100%" : 220}
        value={callsheetId}
        onChange={event => onCallsheetIdChange(event.currentTarget.value)}
      />
      <Button variant="default">Load</Button>
      <Button variant="default">Clone</Button>
    </Flex>
  )
}

export default CallsheetActions
