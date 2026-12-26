import { Fieldset, Paper, Stack, Title } from "@mantine/core"
import type { CallsheetDto } from "../api/generated/types"
import ProductionInfoForm from "./ProductionInfoForm"
import type { DocumentChangeHandler } from "../types/callsheet"
import ShootingDayForm from "./ShootingDayForm"

type FormPanelProps = {
  callsheetDraft: CallsheetDto
  onDocumentChange: DocumentChangeHandler
}

function FormPanel({ callsheetDraft, onDocumentChange }: FormPanelProps) {
  return (
    <Paper component="section" aria-labelledby="forms-heading" withBorder p="md" flex={1} miw={0}>
      <Stack gap="md">
        <Title id="forms-heading" order={2} size="h4">Forms</Title>
        <Fieldset legend="Production information">
          <ProductionInfoForm
            value={callsheetDraft.productionInfo}
            onChange={value => onDocumentChange("productionInfo", value)}
          />
        </Fieldset>
        <Fieldset legend="Shooting day">
          <ShootingDayForm
            value={callsheetDraft.shootingDay}
            onChange={value => onDocumentChange("shootingDay", value)}
          />
        </Fieldset>
      </Stack>
    </Paper>
  )
}

export default FormPanel
