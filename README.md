# APIBooks

Books REST API built with **.NET 10**, **ASP.NET Core**, **EF Core InMemory**, and a 3-layer architecture: **Controller**, **Service**, and **Repository**.

## Architecture

- **Controller**: exposes the HTTP endpoints and returns `200/201/404/400`.
- **Service**: contains the business logic and maps entities to responses.
- **Repository**: encapsulates data access through `DbContext`.
- **DbContext**: uses `UseInMemoryDatabase`, so it does not require an external database server.

### Why this architecture

This project uses a layered architecture to keep responsibilities separated and make the API easier to maintain, test, and extend. Controllers stay focused on HTTP concerns, services handle business rules, repositories isolate data access, and the DbContext stays in the infrastructure layer.

This also fits a service-oriented style because each layer exposes a clear contract and communicates through simple request/response models instead of sharing persistence details everywhere.

### Design patterns used

- **Repository Pattern**: hides EF Core access behind `IBookRepository`.
- **Service Layer Pattern**: centralizes business logic in `BookService`.
- **Dependency Injection**: wires controller, service, and repository in `Program.cs`.
- **DTO Pattern**: uses `BookCreateRequest`, `BookUpdateRequest`, and `BookResponse` to avoid exposing the domain entity directly.
- **MVC / REST Controller Pattern**: `BooksController` handles HTTP routing and status codes.
- **Dependency Inversion**: controller and service depend on abstractions instead of concrete implementations.

## Technologies

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core InMemory
- xUnit
- Moq
- Docker / Docker Compose v2.35.1+

## Endpoints

Base URL: `http://localhost:8080/api/books`

### POST `/api/books`
Create a book.

```json
{
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "description": "A handbook of agile software craftsmanship.",
  "status": 1
}
```

```bash
curl -X POST http://localhost:8080/api/books \
  -H "Content-Type: application/json" \
  -d '{"title":"Clean Code","author":"Robert C. Martin","description":"A handbook of agile software craftsmanship.","status":1}'
```

### GET `/api/books`
Return all books.

```bash
curl http://localhost:8080/api/books
```

Filter by query string:

```bash
curl "http://localhost:8080/api/books?author=Robert%20C.%20Martin&status=1"
```

`author` filters by the exact author name and `status` uses the enum value.

### GET `/api/books/{id}`
Return one book by id.

```bash
curl http://localhost:8080/api/books/<book-id>
```

### PATCH `/api/books/{id}`
Partial update.

```json
{
  "title": "Clean Code 2nd Edition",
  "status": 2
}
```

```bash
curl -X PATCH http://localhost:8080/api/books/<book-id> \
  -H "Content-Type: application/json" \
  -d '{"title":"Clean Code 2nd Edition","status":2}'
```

`status` values:

- `0` = `Draft`
- `1` = `Available`
- `2` = `Archived`

The response includes both `status` and `statusText`.

## Run with Docker

```bash
docker compose up --build
```

Then call the API at `http://localhost:8080`.

## Run locally

```bash
dotnet run --project src/APIBooks.Api
```

## Run Tests

```bash
dotnet test --project tests/APIBooks.Api.Tests/APIBooks.Api.Tests.csproj
```

## Deploy to Azure App Service with GitHub Actions

The workflow in `.github/workflows/deploy.yml` uploads the build output as `.net-app` and then deploys it to Azure.

Set these repository values in GitHub:

- `AZURE_WEBAPP_NAME` repository variable
- `AZURE_WEBAPP_PUBLISH_PROFILE` repository secret

## Future improvements

- Replace InMemory storage with SQL Server 2022 or PostgreSQL(I like this DB).
- Add delete endpoint and pagination/filtering.
- Add validation and error middleware.
- Add integration tests with `WebApplicationFactory`.
- Add authentication.
