
# LeaveFlow

LeaveFlow is an employee leave management system built with ASP.NET Core MVC.

The project aims to simplify employee leave requests, approval workflows, and leave balance tracking.

## Tech Stack

- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- Microsoft SQL Server
- Bootstrap 5

## Current Progress

The project is currently under development.

- Initial project structure
- Employee and department models
- Leave request and leave type models
- Leave balance model
- Entity Framework Core database context
- SQL Server integration
- Initial database migrations

## Getting Started

### Prerequisites

- .NET 10 SDK
- Microsoft SQL Server

### Configuration

The database connection string is managed using .NET User Secrets.

Initialize User Secrets:

```bash
dotnet user-secrets init
```

Set your database connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=LeaveFlowDb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
```

### Run the Application

```bash
dotnet restore
dotnet ef database update
dotnet run
```

## License

This project is currently developed as a personal portfolio project.
