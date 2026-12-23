import { Container, Stack, Text, TextInput, Title } from '@mantine/core'

function App() {
  return (
    <Container component="main" size="sm" py="xl">
      <Stack gap="lg">
        <Title order={1}>Callsheets</Title>
        <Text c="dimmed">Start planning your next production.</Text>
        <TextInput
          label="Production name"
          description="Demo input — changes are not saved yet."
          placeholder="e.g. Summer commercial"
        />
      </Stack>
    </Container>
  )
}

export default App
