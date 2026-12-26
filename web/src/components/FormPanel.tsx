import { Fieldset, Paper, Stack, Title } from "@mantine/core"
import type { CallsheetDto } from "../api/generated/types"
import ProductionInfoForm from "./ProductionInfoForm"
import type { DocumentChangeHandler } from "../types/callsheet"
import ShootingDayForm from "./ShootingDayForm"
import LocationForm from "./LocationForm"
import WeatherForm from "./WeatherForm"

type FormPanelProps = {
  callsheetDraft: CallsheetDto
  onDocumentChange: DocumentChangeHandler
}

function FormPanel({ callsheetDraft, onDocumentChange }: FormPanelProps) {
  return (
    <Paper withBorder p="md" flex={1} miw={0} mih={0}>
      <Stack h="100%" gap="md">
        <Title id="forms-heading" order={2} size="h4">Forms</Title>
        <Stack
          component="section"
          aria-labelledby="forms-heading"
          tabIndex={0}
          flex={1}
          mih={0}
          gap="md"
          style={{ overflowY: "auto", overscrollBehaviorY: "contain" }}
        >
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
          <Fieldset legend="Location">
            <LocationForm
              value={callsheetDraft.location}
              onChange={value => onDocumentChange("location", value)}
            />
          </Fieldset>
          <Fieldset legend="Weather">
            <WeatherForm
              value={callsheetDraft.weather}
              onChange={value => onDocumentChange("weather", value)}
            />
          </Fieldset>
        </Stack>
      </Stack>
    </Paper>
  )
}

export default FormPanel
