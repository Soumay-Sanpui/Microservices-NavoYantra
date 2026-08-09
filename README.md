# MicroNy

MicroNy is a .NET-based microservices solution designed to provide authentication and blog-related capabilities through a modular architecture. The project is organized around independently runnable services with a gateway layer for routing and a shared library for common components.

## Overview

The solution is composed of the following services:

- ApiGateway: acts as the entry point for incoming requests and forwards traffic to the appropriate backend service.
- AuthService: handles user registration, authentication, token issuance, refresh, and logout flows.
- BlogService: manages blog-related operations and integrates with messaging infrastructure for event-driven communication.
- Shared: contains shared contracts, helpers, and supporting components reused across services.

## Technology Stack

- .NET 10 / ASP.NET Core
- Fluent Validations
- Entity Framework Core
- SQL Server
- JWT authentication
- RabbitMQ
- Docker Compose

## Project Structure

- src/ApiGateway: API gateway service
- src/AuthService: authentication and identity service
- src/BlogService: blog service
- src/Shared: shared project for reusable code
- tests: test projects and related assets

## Getting Started

### Prerequisites

- .NET SDK
- Docker Desktop
- SQL Server instance or a configured local database

### Restore dependencies

```bash
dotnet restore
```

### Start supporting services

```bash
docker compose up -d rabbitmq
```

### Run the services

Run the gateway and backend services from the solution root:

```bash
dotnet run --project src/ApiGateway/ApiGateway.csproj
dotnet run --project src/AuthService/AuthService.csproj
dotnet run --project src/BlogService/BlogService.csproj
```

Each service is configured to expose OpenAPI documentation in development mode, and the gateway can be used to route requests to the downstream services.

## Configuration

Application settings are defined in the service-specific appsettings files. Ensure the connection strings and authentication settings are correctly configured before running the solution.

## Development Notes

- The services are designed to be run independently where possible.
- RabbitMQ is used for asynchronous messaging between services.
- The architecture is suitable for future extension with additional services or domain boundaries.
