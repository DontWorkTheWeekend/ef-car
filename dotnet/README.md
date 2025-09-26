# EFCar - Vehicle Management System

A .NET Aspire application for managing vehicle makes and models using Entity Framework Core with PostgreSQL.

## Project Structure

The solution follows a clean architecture pattern with separation of concerns:

- **EFCar.ApiService** - Entry point and API endpoints
- **EFCar.AppHost** - Service orchestration and configuration
- **EFCar.Data** - Data access layer with models and DbContext
- **EFCar.ServiceDefaults** - Shared service configurations and extensions

## Technology Stack

- **.NET 8.0** - Core framework
- **.NET Aspire** - Cloud-native application orchestration
- **Entity Framework Core** - Object-Relational Mapping (ORM)
- **PostgreSQL** - Database system
- **Npgsql** - PostgreSQL provider for Entity Framework Core

## Getting Started

### Prerequisites

- .NET 9.0 SDK
- .NET Aspire workload (`dotnet workload install aspire`)

### Running the Application

1. Start the Aspire AppHost:
   ```bash
   dotnet run --project src/EFCar.AppHost/EFCar.AppHost.csproj
   ```

2. The Aspire dashboard will open, showing the orchestrated services and their status.

### Database Migrations

To create and apply database migrations:

```bash
# Restore local EF Core tools (defined in .config/dotnet-tools.json)
dotnet tool restore

# Create initial migration
dotnet ef migrations add Initial --project src/EFCar.Data --startup-project src/EFCar.ApiService

# Apply migrations
dotnet ef database update --project src/EFCar.Data --startup-project src/EFCar.ApiService
```
