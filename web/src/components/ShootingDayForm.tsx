import { Group, NumberInput, Stack, TextInput } from "@mantine/core"
import type { ShootingDayDto } from "../api/generated/types"
import { calculateWorkDayDuration, formatDuration } from "../utils/time"

type ShootingDayFormProps = {
  value: ShootingDayDto
  onChange: (value: ShootingDayDto) => void
}

function ShootingDayForm({ value, onChange }: ShootingDayFormProps) {
  const duration = calculateWorkDayDuration(value.workDayStart, value.workDayEnd)

  function handleFieldChange<K extends keyof ShootingDayDto>(
    field: K,
    fieldValue: ShootingDayDto[K]
  ) {
    onChange({
      ...value,
      [field]: fieldValue === "" ? null : fieldValue
    })
  }

  return (
    <Stack gap="xs">
      <TextInput
        type="date"
        label="Shooting date"
        value={value.date ?? ""}
        onChange={event => handleFieldChange("date", event.currentTarget.value)}
      />
      <Group grow>
        <NumberInput
          label="Day number"
          value={value.dayNumber ?? ""}
          onChange={dayNumber => handleFieldChange("dayNumber", dayNumber)}
          min={1}
          allowDecimal={false}
          allowNegative={false}
        />
        <NumberInput
          label="Total days"
          value={value.totalDays ?? ""}
          onChange={totalDays => handleFieldChange("totalDays", totalDays)}
          min={1}
          allowDecimal={false}
          allowNegative={false}
        />
      </Group>
      <Group grow>
        <TextInput
          type="time"
          label="Work day start"
          value={value.workDayStart ?? ""}
          onChange={event => handleFieldChange("workDayStart", event.currentTarget.value)}
        />
        <TextInput
          type="time"
          label="Work day end"
          value={value.workDayEnd ?? ""}
          onChange={event => handleFieldChange("workDayEnd", event.currentTarget.value)}
        />
      </Group>
      <TextInput
        label="Work day duration"
        readOnly
        value={duration !== null ? formatDuration(duration) : ""}
      />
      <Group grow>
        <TextInput
          type="time"
          label="Sunrise"
          value={value.sunrise ?? ""}
          onChange={event => handleFieldChange("sunrise", event.currentTarget.value)}
        />
        <TextInput
          type="time"
          label="Sunset"
          value={value.sunset ?? ""}
          onChange={event => handleFieldChange("sunset", event.currentTarget.value)}
        />
      </Group>
    </Stack>
  )
}

export default ShootingDayForm
