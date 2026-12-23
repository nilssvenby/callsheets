import { defineConfig } from 'orval'

export default defineConfig({
  callsheets: {
    input: 'http://localhost:5236/openapi/v1.json',
    output: {
      schemas: {
        path: './src/api/generated/types.ts',
        type: 'typescript',
        mode: 'single',
      },
      override: {
        enumGenerationType: 'union',
      },
    },
  },
})
