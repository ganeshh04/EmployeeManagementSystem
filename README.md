# Employee Management System

## Overview

A RESTful Employee Management System developed using C#, ASP.NET Core Web API, Entity Framework Core, and SQL Server.

The application provides employee and department management with CRUD operations, search, filtering, sorting, pagination, input validation, and centralized exception handling.

## Technologies Used

- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- LINQ
- Visual Studio 2022
- Swagger UI

## Features

### Employee Management
- Create, retrieve, update, and delete employees.
- Retrieve employees by ID.
- Search employees by name, email, and employee code.
- Filter by department and employment status.
- Sorting and pagination.
- Soft delete functionality.

### Department Management
- Create and retrieve departments.
- Retrieve department details.
- Prevent deletion of departments containing employees.
- Track employee count by department.

### Technical Features
- Repository and Service Pattern.
- DTO-based request and response handling.
- Data annotation validation.
- Global exception handling middleware.
- Dependency Injection.
- Audit fields (`CreatedAt`, `UpdatedAt`).
- SQL Server indexes for improved query performance.
- RowVersion concurrency token configuration.
- Async database operations using EF Core.

## Project Architecture

```text
EmployeeManagementSystem.API/
│
├── Controllers/
├── DTOs/
├── Models/
├── Data/
├── Interfaces/
├── Repositories/
├── Services/
├── Middleware/
│
├── Program.cs
└── appsettings.json
```

- **Controllers:** Handle HTTP requests and responses.
- **Services:** Implement business logic.
- **Repositories:** Handle database operations.
- **DTOs:** Define API request and response structures.
- **Models:** Represent database entities.
- **Data:** Contains EF Core DbContext.
- **Middleware:** Handles application exceptions.

## Database Design

The application uses SQL Server with Entity Framework Core.

**Main entities:**
- Employee
- Department

Each employee belongs to a department through `DepartmentId`.

Unique indexes are configured for EmployeeCode and Email.

## API Endpoints

### Employees

| HTTP Method | Endpoint | Description |
|---|---|---|
| POST | `/api/employees` | Create employee |
| GET | `/api/employees` | Get paginated employees |
| GET | `/api/employees/{id}` | Get employee by ID |
| PUT | `/api/employees/{id}` | Update employee |
| DELETE | `/api/employees/{id}` | Soft delete employee |
| GET | `/api/employees/search` | Search, filter and paginate |

### Departments

| HTTP Method | Endpoint | Description |
|---|---|---|
| POST | `/api/departments` | Create department |
| GET | `/api/departments` | Get all departments |
| GET | `/api/departments/{id}` | Get department by ID |
| DELETE | `/api/departments/{id}` | Delete department |

## Sample Request

**POST `/api/employees`**

```json
{
  "employeeCode": "EMP001",
  "firstName": "Ganesh",
  "lastName": "Gatamane",
  "email": "ganesh@example.com",
  "phone": "9234567890",
  "departmentId": 1,
  "designation": "Software Engineer",
  "salary": 30000,
  "joiningDate": "2026-12-26T00:00:00"
}
```

## Setup Instructions

**Prerequisites**
- .NET 10 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022
- Entity Framework Core CLI tools

**Steps**

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Update the SQL Server connection string in `appsettings.json`.
4. Apply database migrations:

```bash
dotnet ef database update
```

5. Run the application:

```bash
dotnet run
```

6. Open Swagger UI using the HTTPS URL displayed by the application, followed by `/swagger`.

## API Testing

All API endpoints were tested using Swagger UI.

Testing includes:
- Employee CRUD operations.
- Department operations.
- Search and filtering.
- Sorting and pagination.
- Invalid input validation.
- Not-found responses.
- Soft delete behavior.

Refer to the `Screenshots` folder for API testing evidence.

## Assumptions and Design Decisions

- Employees are soft-deleted instead of permanently removed.
- EmployeeCode and Email must be unique.
- Each employee must belong to an existing department.
- Pagination is used to manage larger employee records.
- DTOs are used to separate API contracts from database entities.

## Future Improvements

- Automated unit testing using xUnit and Moq.
- Structured logging using Serilog.
- JWT authentication and role-based authorization.
- API versioning.
- Health monitoring.

## Developer

**Ganesh Gatamane**

Junior Software Engineer | .NET Developer

- GitHub: https://github.com/ganeshh04
- LinkedIn: https://www.linkedin.com/in/ganesh-gatmane0423/