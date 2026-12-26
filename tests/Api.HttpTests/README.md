# API HTTP integration tests

Run the suite from the repository root with the .NET 11 SDK.

```sh
dotnet test tests/Api.HttpTests
```

Each test starts the API in memory with `WebApplicationFactory<Program>`.
Requests go through ASP.NET Core routing, JSON binding, endpoint validation
and response serialization. The test host supplies a placeholder for the
startup connection string, removes the database context and repository,
and injects a fresh NSubstitute implementation of `ICallsheetService`.
No running API, PostgreSQL, Docker or local secrets are required.

The project links the existing `CallsheetSamples.cs` fixture source.
Run the mapping, service and handler unit tests separately with
`dotnet test tests/Api.UnitTests`.
