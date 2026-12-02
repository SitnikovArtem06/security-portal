module.exports = {
  schemaFile: process.env.OPENAPI_URL || 'http://localhost:8080/openapi/v1.json',
  apiFile: './src/lib/baseApi.ts',
  apiImport: 'baseApi',
  outputFile: './src/lib/generatedApi.ts',
  exportName: 'portalApi',
  hooks: true,
}
