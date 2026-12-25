import { AppShell, Flex } from "@mantine/core"
import { useState } from "react"
import type { CallsheetDto } from "./api/generated/types"
import { createEmptyCallsheet } from "./types/callsheet"
import AppToolbar from "./components/AppToolbar"
import DocumentPreview from "./components/DocumentPreview"
import FormPanel from "./components/FormPanel"

function App() {
  const [callsheetDraft, setCallsheetDraft] = useState<CallsheetDto>(createEmptyCallsheet)

  function handleTitleChange(title: string) {
    setCallsheetDraft(previousCallsheetDraft => ({
      ...previousCallsheetDraft,
      productionInfo: {
        ...previousCallsheetDraft.productionInfo,
        title: title === "" ? null : title
      }
    }))
  }

  return (
    <AppShell header={{ height: 60 }} padding="md">
      <AppShell.Header>
        <AppToolbar />
      </AppShell.Header>

      <AppShell.Main>
        <Flex
          direction={{ base: "column", sm: "row" }}
          gap="md"
          mih="calc(100dvh - var(--app-shell-header-height) - 2 * var(--mantine-spacing-md))"
        >
          <FormPanel callsheetDraft={callsheetDraft} onTitleChange={handleTitleChange} />
          <DocumentPreview callsheetDraft={callsheetDraft} />
        </Flex>
      </AppShell.Main>
    </AppShell>
  )
}

export default App
