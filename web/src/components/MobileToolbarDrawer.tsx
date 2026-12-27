import { Burger, Drawer } from "@mantine/core"
import { useDisclosure } from "@mantine/hooks"
import CallsheetLoader, { type CallsheetLoaderProps } from "./CallsheetLoader"

function MobileToolbarDrawer(props: CallsheetLoaderProps) {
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
        <CallsheetLoader {...props} mobile />
      </Drawer>
    </>
  )
}

export default MobileToolbarDrawer
