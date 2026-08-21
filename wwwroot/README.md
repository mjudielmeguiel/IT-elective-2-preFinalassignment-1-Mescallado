# IT_ELECTIVE_PREFINALS_PROJECT

## Project Overview
Help Desk Management System — ASP.NET Core MVC + EF Core + SQLite

## Versions
- .NET 8.0
- EF Core 8.0

## Required NuGet Packages
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SQLite
- Microsoft.EntityFrameworkCore.Design

## Database
- File: lycevm.db
- Location: Project Root
- ConnectionString: Data Source=lycevm.db

## How to Run
1. Clone the repository
2. Restore packages: `dotnet restore`
3. Ensure `lycevm.db` exists at project root
4. Build: `dotnet build`
5. Run: `dotnet run`
6. Navigate to:
   - /Departments
   - /Employees
   - /Teams
   - /Customers
   - /Tickets