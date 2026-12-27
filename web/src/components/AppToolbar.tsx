import { Button, Group, Title, useMantineTheme } from "@mantine/core"
import { useMediaQuery } from "@mantine/hooks"
import { useState } from "react"
import CallsheetLoader from "./CallsheetLoader"
import MobileToolbarDrawer from "./MobileToolbarDrawer"

function AppToolbar() {
  const theme = useMantineTheme()
  const isDesktop = useMediaQuery(`(min-width: ${theme.breakpoints.md})`, undefined, {
    getInitialValueInEffect: false,
  })
  const [callsheetId, setCallsheetId] = useState("")

  return (
    <Group h="100%" px={{ base: "xs", md: "md" }} gap="xs" justify="space-between" wrap="nowrap">
      <Title order={1} size={isDesktop ? "h3" : "h4"}>Callsheets</Title>

      <Group gap="xs" wrap="nowrap">
        {isDesktop && (
          <CallsheetLoader callsheetId={callsheetId} onCallsheetIdChange={setCallsheetId} />
        )}
        <Button variant="default" px={isDesktop ? undefined : "xs"}>Save</Button>
        <Button px={isDesktop ? undefined : "xs"}>Export</Button>
        {!isDesktop && (
          <MobileToolbarDrawer callsheetId={callsheetId} onCallsheetIdChange={setCallsheetId} />
        )}
      </Group>
    </Group>
  )
}

export default AppToolbar
