import { AppShell, Flex } from "@mantine/core"
import { useState } from "react"
import type { CallsheetDto } from "./api/generated/types"
import { createEmptyCallsheet, type DocumentChangeHandler } from "./types/callsheet"
import AppToolbar from "./components/AppToolbar"
import DocumentPreview from "./components/DocumentPreview"
import FormPanel from "./components/FormPanel"
import { useDebouncedValue } from "@mantine/hooks"

function App() {
  const [callsheetDraft, setCallsheetDraft] = useState<CallsheetDto>(createEmptyCallsheet)
  const [debouncedCallsheet] = useDebouncedValue(callsheetDraft, 500)

  const handleDocumentChange: DocumentChangeHandler = (section, value) => {
    setCallsheetDraft(previousCallsheetDraft => ({
      ...previousCallsheetDraft,
      [section]: value
    }))
  }

  return (
    <AppShell header={{ height: 60 }} padding="md">
      <AppShell.Header>
        <AppToolbar />
      </AppShell.Header>

      <AppShell.Main h="100dvh">
        <Flex
          direction={{ base: "column", sm: "row" }}
          gap="md"
          h="100%"
        >
          <FormPanel
            callsheetDraft={callsheetDraft}
            onDocumentChange={handleDocumentChange}
          />
          <DocumentPreview callsheetDraft={debouncedCallsheet} />
        </Flex>
      </AppShell.Main>
    </AppShell>
  )
}

export default App
