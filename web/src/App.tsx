import { AppShell, Box, Flex, SegmentedControl } from "@mantine/core"
import { useState } from "react"
import type { CallsheetDto } from "./api/generated/types"
import { createEmptyCallsheet, type DocumentChangeHandler } from "./types/callsheet"
import AppToolbar from "./components/AppToolbar"
import DocumentPreview from "./components/DocumentPreview"
import FormPanel from "./components/FormPanel"
import { useDebouncedValue } from "@mantine/hooks"

type EditorView = "forms" | "preview"

function App() {
  const [activeView, setActiveView] = useState<EditorView>("forms")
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
          direction={{ base: "column", md: "row" }}
          gap="md"
          h="100%"
        >
          <SegmentedControl<EditorView>
            aria-label="Editor view"
            hiddenFrom="md"
            fullWidth
            value={activeView}
            onChange={setActiveView}
            data={[
              { label: "Forms", value: "forms" },
              { label: "Preview", value: "preview" },
            ]}
          />
          <Box
            display={{ base: activeView === "forms" ? "flex" : "none", md: "flex" }}
            flex={{ base: 1, md: "0 0 clamp(22.5rem, 40%, 32.5rem)" }}
            miw={0}
            mih={0}
          >
            <FormPanel
              callsheetDraft={callsheetDraft}
              onDocumentChange={handleDocumentChange}
            />
          </Box>
          <Box
            display={{ base: activeView === "preview" ? "flex" : "none", md: "flex" }}
            flex={1}
            miw={0}
            mih={0}
          >
            <DocumentPreview callsheetDraft={debouncedCallsheet} />
          </Box>
        </Flex>
      </AppShell.Main>
    </AppShell>
  )
}

export default App
