import { Burger, Drawer } from "@mantine/core"
import { useDisclosure } from "@mantine/hooks"
import type { ReactNode } from "react"

type MobileToolbarDrawerProps = {
  children: ReactNode
}

function MobileToolbarDrawer({ children }: MobileToolbarDrawerProps) {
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
        {children}
      </Drawer>
    </>
  )
}

export default MobileToolbarDrawer
