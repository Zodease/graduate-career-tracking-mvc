# Graduate & Career Tracking System (ASP.NET Core 9 MVC)

A full-stack **ASP.NET Core 9 (.NET 9) MVC** web application for tracking university graduates, career records, partner companies, job postings, mentorship connections, and interactive analytics dashboards.

## Key Features

- **Interactive Analytics Dashboard (`dashboard.js`, `AdminController`):** Visual career statistics and graduate distribution charts.
- **Role-Based Authentication & Portals (`AccountController`, `AdminController`, `GraduatePortalController`):** Built with **ASP.NET Core Identity** separating admin management and graduate self-service views.
- **Full CRUD Management:** Dedicated controllers and ViewModels for **Graduates** (`GraduatesController`), **Career Records** (`CareerRecordsController`), **Companies** (`CompaniesController`), **Job Postings** (`JobPostingsController`), and **Mentors** (`MentorsController`).
- **Database & Migrations:** Code-first **Entity Framework Core 9** with **SQL Server** and automated seed data (`Data/`, `Migrations/`).

## Tech Stack

- **Framework:** ASP.NET Core 9 MVC (`net9.0`)
- **Language:** C#, HTML5, CSS3, JavaScript
- **ORM & Database:** Entity Framework Core 9, SQL Server (`SQLEXPRESS`)
- **Auth & Visualization:** ASP.NET Core Identity, Chart.js

## Getting Started

1. Update the connection string in `appsettings.json` if needed (defaults to `.\SQLEXPRESS`).
2. Apply Entity Framework migrations and run:
   ```bash
   dotnet ef database update
   dotnet run
   ```
