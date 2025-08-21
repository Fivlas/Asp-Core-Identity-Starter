# Minimalistic Auth API (ASP.NET Core Identity Starter)

A minimalistic starter template for building authentication APIs using ASP.NET Core Identity, Entity Framework Core, and PostgreSQL. This project provides a clean foundation for implementing user authentication, role management, and API endpoints with modern middleware and best practices.

## Features

-   ASP.NET Core Identity integration
-   Entity Framework Core with PostgreSQL
-   Role-based authentication
-   Modular middleware (error handling, request logging)
-   Swagger/OpenAPI documentation
-   Minimal API endpoints for identity management

## Getting Started

### Prerequisites

-   [.NET 10 SDK](https://dotnet.microsoft.com/download)
-   [PostgreSQL](https://www.postgresql.org/download/)

### Setup

1. **Clone the repository:**
    ```sh
    git clone https://github.com/Fivlas/Asp-Core-Identity-Starter.git
    ```
2. **Configure the database connection:**

    - Update `appsettings.json` and/or `appsettings.Development.json` with your PostgreSQL connection string under `DefaultConnection`.

3. **Apply migrations:**

    ```sh
    dotnet ef database update
    ```

4. **Run the API:**

    ```sh
    dotnet run
    ```

    The API will be available at `https://localhost:5222` (or as configured).

5. **Explore Swagger UI:**
    - Navigate to `/swagger` or `/swagger/index.html` in your browser to view and test the API endpoints.

## Project Structure

-   `Controllers/` — API controllers
-   `Data/` — Entity Framework DB context
-   `Entities/` — Identity user entity
-   `Middlewares/` — Custom middleware (error handling, logging)
-   `Extensions/` — Service and middleware extension methods
-   `Migrations/` — EF Core migrations
-   `Program.cs` — Main entry point and configuration

## Identity Endpoints

-   All identity-related endpoints are grouped under `/api/identity`.
-   Supports registration, login, role management, and more via ASP.NET Core Identity API endpoints.

## Custom Middleware

-   **ErrorHandlingMiddleware** — Handles exceptions and returns standardized error responses.
-   **RequestTimeLoggingMiddleware** — Logs request processing times.

## Swagger & OpenAPI

-   Integrated Swagger UI for API documentation and testing.

## License

MIT

---

Feel free to fork, contribute, or use as a base for your own authentication API projects!
