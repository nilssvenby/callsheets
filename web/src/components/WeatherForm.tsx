import { Group, NumberInput, Stack, TextInput } from "@mantine/core"
import type { WeatherDto } from "../api/generated/types"

type WeatherFormProps = {
  value: WeatherDto
  onChange: (value: WeatherDto) => void
}

function WeatherForm({ value, onChange }: WeatherFormProps) {
  function handleFieldChange<K extends keyof WeatherDto>(field: K, fieldValue: WeatherDto[K]) {
    onChange({
      ...value,
      [field]: fieldValue === "" ? null : fieldValue
    })
  }

  return (
    <Stack gap="xs">
      <TextInput
        label="Conditions"
        value={value.conditions ?? ""}
        onChange={event => handleFieldChange("conditions", event.currentTarget.value)}
      />
      <NumberInput
        label="Temperature (°C)"
        value={value.temperature ?? ""}
        onChange={temperature => handleFieldChange("temperature", temperature)}
      />
      <Group grow>
        <NumberInput
          label="Wind (m/s)"
          value={value.wind ?? ""}
          onChange={wind => handleFieldChange("wind", wind)}
          allowNegative={false}
        />
        <NumberInput
          label="Precipitation (mm)"
          value={value.precipitation ?? ""}
          onChange={precipitation => handleFieldChange("precipitation", precipitation)}
          allowNegative={false}
        />
      </Group>
    </Stack>
  )
}

export default WeatherForm
