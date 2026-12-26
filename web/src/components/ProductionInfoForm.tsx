import { TextInput } from "@mantine/core"
import type { ProductionInfoDto } from "../api/generated/types"

type ProductionInfoFormProps = {
  value: ProductionInfoDto
  onChange: (value: ProductionInfoDto) => void
}

function ProductionInfoForm({ value, onChange }: ProductionInfoFormProps) {
  return (
    <TextInput
      label="Title"
      value={value.title ?? ""}
      onChange={event => {
        const title = event.currentTarget.value

        onChange({
          ...value,
          title: title === "" ? null : title
        })
      }}
    />
  )
}

export default ProductionInfoForm
