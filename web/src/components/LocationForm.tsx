import { Group, NumberInput, Stack, TextInput } from "@mantine/core"
import type { LocationDto } from "../api/generated/types"

type LocationFormProps = {
  value: LocationDto
  onChange: (value: LocationDto) => void
}

function LocationForm({ value, onChange }: LocationFormProps) {
  function handleFieldChange<K extends keyof LocationDto>(field: K, fieldValue: LocationDto[K]) {
    onChange({
      ...value,
      [field]: fieldValue === "" ? null : fieldValue
    })
  }

  return (
    <Stack gap="xs">
      <TextInput
        label="Location name"
        value={value.name ?? ""}
        onChange={event => handleFieldChange("name", event.currentTarget.value)}
      />
      <TextInput
        label="Address"
        value={value.address ?? ""}
        onChange={event => handleFieldChange("address", event.currentTarget.value)}
      />
      <Group grow>
        <NumberInput
          label="Latitude"
          value={value.latitude ?? ""}
          onChange={latitude => handleFieldChange("latitude", latitude)}
        />
        <NumberInput
          label="Longitude"
          value={value.longitude ?? ""}
          onChange={longitude => handleFieldChange("longitude", longitude)}
        />
      </Group>
    </Stack>
  )
}

export default LocationForm
