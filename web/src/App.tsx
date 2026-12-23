import { AppShell, Flex } from '@mantine/core'
import AppToolbar from './components/AppToolbar'
import DocumentPreview from './components/DocumentPreview'
import FormPanel from './components/FormPanel'

function App() {
  return (
    <AppShell header={{ height: 60 }} padding="md">
      <AppShell.Header>
        <AppToolbar />
      </AppShell.Header>

      <AppShell.Main>
        <Flex
          direction={{ base: 'column', sm: 'row' }}
          gap="md"
          mih="calc(100dvh - var(--app-shell-header-height) - 2 * var(--mantine-spacing-md))"
        >
          <FormPanel />
          <DocumentPreview />
        </Flex>
      </AppShell.Main>
    </AppShell>
  )
}

export default App
