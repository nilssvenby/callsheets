# API unit tests

With the .NET 11 SDK installed, run this command from the repository root.

```sh
dotnet test tests/Api.UnitTests
```

The tests run without an Application connection string, Docker or a running API.

Group tests by the class under test and name each test `Method_ExpectedBehavior`.
Use `CallsheetSamples.CreateDto()`, `CreateModel()`, `CreateWithMetadata()` or
`CreateResponse()` for fresh data. Pass `emptyLists: true` to omit scenes, cast
calls and contacts. The factories build matching values independently of the
production mappers.
