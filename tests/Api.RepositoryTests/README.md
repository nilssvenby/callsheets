# PostgreSQL repository tests

Run from the repository root with the .NET 11 SDK and a running Docker engine that can start Linux containers.

```sh
dotnet test tests/Api.RepositoryTests --configuration Release
```

The same command runs in Backend CI on GitHub's Ubuntu runner. Testcontainers pulls
`postgres:19-alpine` and its cleanup helper on first use. If startup fails, check
that `docker info` works under the account running the tests and that Docker can
pull the images.

The fixture starts a disposable PostgreSQL 19 container on a dynamically assigned
port and applies the API's EF Core migrations. It uses only the connection string
provided by Testcontainers. No application secrets, existing database or running
API are required. The fixture removes the container after the suite.

## Adding a repository test

Derive the test class from `RepositoryTestBase` and pass the injected
`PostgreSqlFixture` to its constructor. Use `await using var context = await CreateContextAsync();`
for each fresh EF Core change tracker. Contexts within a test share one connection
and transaction, so use them sequentially. The base class rolls back the transaction
after each test. PostgreSQL sequences can advance across rollbacks, so avoid
assuming a particular numeric row ID.

## Other suites

The unit and HTTP suites can still run independently without Docker.

```sh
dotnet test tests/Api.UnitTests
dotnet test tests/Api.HttpTests
```
