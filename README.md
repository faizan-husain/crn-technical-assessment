# ProductsApi - RESTful CRUD API

ProductsApi is a production-quality RESTful CRUD API designed with Clean Architecture principles using .NET 8 (LTS). It provides endpoints for managing Products and their related Items, secured by JWT Bearer authentication with refresh-token rotation.

## Architecture & Layering Design Decisions

The solution is structured following Clean Architecture principles:

```
            +---------------------------------+
            |               API               |  (Presentation - Controllers, Middleware)
            +---------------+-----------------+
                            |
                            v
            +---------------+-----------------+
            |           Application           |  (Business Rules, Services, DTOs, Mappings)
            +---------------+--------+--------+
                            |        |
                            |        v
                            |  +-----+--------+
                            |  | Infrastructure| (Data Access, Repositories, Identity)
                            |  +-----+--------+
                            v        |
            +---------------+--------+        
            |             Domain             |  (Enterprise Entities, Exceptions)
            +---------------------------------+
```

### Key Decisions
- **Decoupled Business Logic**: The Application layer defines interfaces for repositories and business services. Controllers never access the database directly; they communicate only via Application Services.
- **DTO boundaries**: Entities (Domain) are never exposed directly to the client. AutoMapper maps between Domain Entities and Data Transfer Objects (DTOs) at the service boundary.
- **Repository + Unit of Work Patterns**: Provides a clean abstraction over EF Core. The Unit of Work ensures that multiple database modifications are executed within a single transaction.
- **Global Error Handling**: Unhandled exceptions are intercepted by a global exception middleware, returning a standard, consistent error envelope to the client.

---

## Setup & Running the Application

### Prerequisites
- [.NET 8 SDK / .NET 9 SDK](https://dotnet.microsoft.com/download)
- [Docker & Docker Compose](https://www.docker.com/products/docker-desktop) (for containerized setup)

### Method 1: Local Setup (SQLite Fallback)
The application is preconfigured with a SQLite database fallback for local development, allowing you to run it without setting up a full SQL Server instance.

1. Navigate to the API project directory:
   ```bash
   cd src/API
   ```
2. Run the application:
   ```bash
   dotnet run
   ```
3. The API will start, migrate, and seed the SQLite database (`products.db` will be created in the `src/API` folder).
4. Access Swagger UI at: `http://localhost:5132/swagger` (or `https://localhost:7082/swagger`).

### Method 2: Docker Compose (SQL Server + API)
This runs the production-ready setup with MS SQL Server and the API containerized.

1. In the root directory (where `docker-compose.yml` is located), run:
   ```bash
   docker-compose up --build
   ```
2. This will:
   - Start a Microsoft SQL Server 2022 container.
   - Run a health check on SQL Server until it's ready.
   - Build the API container.
   - Run migrations and seed data on SQL Server automatically.
3. Access Swagger UI at: `http://localhost:8080/swagger`.

---

## Testing

The solution contains Unit and Integration tests:
- **Application.Tests**: Tests `ProductService` business rules using `Moq` for repositories.
- **Infrastructure.Tests**: Tests `ProductRepository` queries against a real in-memory SQLite database.
- **API.Tests**: Runs end-to-end integration tests using `WebApplicationFactory<Program>` against a transient SQLite database.

To run all tests, execute from the root directory:
```bash
dotnet test
```

---

## Authentication & API Usage

Most writing endpoints require JWT Authentication. The solution seeds two default users:
1. **Admin User**:
   - **Username**: `admin`
   - **Password**: `AdminPass123!`
   - **Role**: `Admin` (required for `DELETE` endpoints)
2. **Standard User**:
   - **Username**: `user`
   - **Password**: `UserPass123!`
   - **Role**: `User`

### Step 1: Login
Authenticate by sending a POST request to `/api/v1/auth/login`:
```bash
curl -X POST http://localhost:8080/api/v1/auth/login \
     -H "Content-Type: application/json" \
     -d '{"username": "admin", "password": "AdminPass123!"}'
```

**Response**:
```json
{
  "accessToken": "eyJhbG...",
  "refreshToken": "7p/1K..."
}
```

### Step 2: Access Protected Endpoints
Add the retrieved `accessToken` as a Bearer token in the `Authorization` header of your requests:
```bash
curl -X POST http://localhost:8080/api/v1/products \
     -H "Authorization: Bearer <your_access_token>" \
     -H "Content-Type: application/json" \
     -d '{"productName": "New Smartwatch"}'
```

### Step 3: Refresh Token Rotation
Access tokens expire in 15 minutes. To acquire a new pair, call `/api/v1/auth/refresh` using your expired `accessToken` and active `refreshToken`:
```bash
curl -X POST http://localhost:8080/api/v1/auth/refresh \
     -H "Content-Type: application/json" \
     -d '{"accessToken": "<expired_access_token>", "refreshToken": "<active_refresh_token>"}'
```
This rotates the refresh token (revokes the old one, issues a new one) on each use.

---

## API Endpoint Reference

| HTTP Method | Route | Description | Auth Required | Role |
| :--- | :--- | :--- | :---: | :---: |
| **POST** | `/api/v1/auth/login` | Returns access + refresh JWTs | No | - |
| **POST** | `/api/v1/auth/refresh` | Rotates/refreshes JWTs | No | - |
| **GET** | `/api/v1/products` | Paginated product search | No | - |
| **GET** | `/api/v1/products/{id}` | Gets a single product | No | - |
| **POST** | `/api/v1/products` | Creates a product | Yes | Any |
| **PUT** | `/api/v1/products/{id}` | Updates a product | Yes | Any |
| **DELETE** | `/api/v1/products/{id}` | Deletes product & its items | Yes | **Admin** |
| **GET** | `/api/v1/products/{id}/items` | Lists items for a product | No | - |
| **GET** | `/api/v1/items/{id}` | Gets details of a single item | No | - |
| **POST** | `/api/v1/items` | Adds items to a product | Yes | Any |
| **PUT** | `/api/v1/items/{id}` | Updates item quantity | Yes | Any |
| **DELETE** | `/api/v1/items/{id}` | Deletes an item | Yes | Any |
