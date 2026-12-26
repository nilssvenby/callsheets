import { Burger, Drawer } from "@mantine/core"
import { useDisclosure } from "@mantine/hooks"
import CallsheetActions, { type CallsheetActionsProps } from "./CallsheetActions"

function MobileActions(props: CallsheetActionsProps) {
  const [opened, { open, close }] = useDisclosure(false)

  return (
    <>
      <Burger
        size="sm"
        opened={opened}
        onClick={open}
        aria-label="Open callsheet actions"
        aria-haspopup="dialog"
        aria-expanded={opened}
      />
      <Drawer
        title="Callsheet actions"
        position="right"
        opened={opened}
        onClose={close}
        closeButtonProps={{ "aria-label": "Close callsheet actions" }}
      >
        <CallsheetActions {...props} mobile />
      </Drawer>
    </>
  )
}

export default MobileActions
