# UserPermissionApi: User Permission Management API

## Overview

**UserPermissionApi** is a web application designed to manage user permissions. It provides a RESTful API to efficiently request, modify, and query permissions. The application is built with a modern architecture that ensures optimal performance and high maintainability.

This project is configured for easy and scalable deployment using Docker containers, facilitating its implementation in any environment.

## Architecture and Design

This solution follows the principles of **Clean Architecture**, dividing responsibilities into well-defined layers to promote decoupled, maintainable, and testable code.

- **`UserPermission.Domain`**: Contains business entities (Permission, Permission Type), repository interfaces, and core domain logic. It is the core of the application and does not depend on any other layer.
- **`UserPermission.Application`**: Implements application logic and use cases. It uses the **CQRS (Command Query Responsibility Segregation)** pattern with the help of **MediatR** to separate write operations (Commands) from read operations (Queries).
- **`UserPermission.Infrastructure`**: Provides the implementation of interfaces defined in the Domain layer, such as repositories (using **Entity Framework Core**), messaging services (Kafka), and other infrastructure services (Elasticsearch). It handles data persistence and communication with external systems.
- **`UserPermission.Api`**: This is the application's entry point. It exposes a **REST API** built with **ASP.NET Core 9.0**.

### Usage of DSR.Architecture

This project integrates the **DSR.Architecture** libraries, a set of NuGet packages designed to accelerate .NET application development by following robust design patterns.

- **`Dsr.Architecture.Application`**: Provides base classes and utilities for the application layer, facilitating the implementation of use cases and exception handling.
- **`Dsr.Architecture.Domain`**: Offers base entities and interfaces that help define the domain model consistently.
- **`Dsr.Architecture.Infrastructure.Persistence`**: Contains generic implementations for repositories and the **Unit of Work** pattern, simplifying data access.
- **`Dsr.Architecture.Infrastructure.Persistence.EntityFramework`**: Provides a specific implementation for Entity Framework Core, streamlining DbContext configuration and repositories.
- **`Dsr.Architecture.TryCatch`**: A utility for centralized exception handling, allowing `try-catch` logic to be encapsulated cleanly and reusably in controllers.

## Key Technologies

### Backend

- **ASP.NET Core 9.0**: Framework for building the REST API.
- **Entity Framework Core**: ORM for interaction with the SQLite database.
- **MediatR**: For implementing the CQRS pattern.
- **Serilog**: For event and error logging.
- **Swagger/OpenAPI**: For API documentation and testing.
- **DSR.Architecture**: Libraries to accelerate development and apply design patterns.
- **Confluent.Kafka**: For Kafka integration.
- **Elastic.Clients.Elasticsearch**: For Elasticsearch integration.

### Deployment

- **Docker**: For application containerization.
- **Docker Compose**: For orchestrating application execution in a development environment.

## Project Structure

```
├── UserPermission.Domain/           # Business logic and entities
├── UserPermission.Application/      # Use cases and application logic (CQRS)
├── UserPermission.Infrastructure/   # Repositories, DbContext, and infrastructure services
└── UserPermission.Api/              # ASP.NET Core REST API
└── docker-compose.yml               # Container orchestration
```

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker](https://www.docker.com/products/docker-desktop)

### Running in Development

1. **Clone the repository:**

    ```bash
    git clone <REPOSITORY_URL>
    cd UserPermissionApi
    ```

2. **Restore backend dependencies:**

    ```bash
    dotnet restore
    ```

3. **Run the application:**

    ```bash
    dotnet run --project src/UserPermission.Api/UserPermission.Api.csproj
    ```

    The API will be available at `https://localhost:53800` (or the configured port).

### Running with Docker

1. **Build the Docker image:**

    ```bash
    docker-compose build
    ```

2. **Run the container:**

    ```bash
    docker-compose up
    ```

    The API will be available at `http://localhost:8080` (or the port configured in `docker-compose.yml`).

## Testing

This project includes both unit and integration tests to ensure the quality and correctness of the codebase.

### Running Unit Tests

Unit tests are located in the `test/UserPermission.Test` project. To run them, navigate to the project directory and execute the following command:

```bash
dotnet test test/UserPermission.Test/UserPermission.Test.csproj
```

### Running Integration Tests

Integration tests are located in the `test/UserPermission.IntegrationTests` project. These tests require a running database (configured to use an in-memory SQLite database for testing purposes).

To run them, navigate to the project directory and execute the following command:

```bash
dotnet test test/UserPermission.IntegrationTests/UserPermission.IntegrationTests.csproj
```

## Contributions

Contributions are welcome. Please open an issue or a pull request for suggestions, improvements, or to report problems.

## License

This project is licensed under the MIT License.