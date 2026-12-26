# Graduate & Career Tracking System (ASP.NET Core 9 MVC)

A full-stack **ASP.NET Core 9 (.NET 9) MVC** web platform for managing university alumni, career histories, partner companies, job postings, and graduate mentorship—complete with a multi-chart analytics dashboard and role-based portals.

## Key Features

- **Admin Analytics Dashboard (`AdminController`, `dashboard.js`):**
  - Live KPI overview cards (Total Graduates, Companies, Career Records, Employed vs. Job-Seeking counts, Employment Rate).
  - **6 interactive Chart.js visualizations:** Graduates by Department, Employed Graduates by Sector, Graduates by Year, Employment Status Distribution, Graduates by City, and Top 5 Hiring Companies.
  - Recent graduate registrations and recent career activity tables.
- **Graduate Mentorship Network (`MentorsController`, `GraduatePortalController`):**
  - Graduates can opt in as mentors directly from their profile (`EditProfile.cshtml`), specify mentoring topics, and be discovered/filtered by department and city.
- **Job Board & Applications (`JobPostingsController`):**
  - Create, filter, and browse active job/internship postings with built-in graduate applications and application tracking.
- **Role-Based Portals & Authentication (`AccountController`, ASP.NET Core Identity):**
  - Dedicated **Admin Portal** and **Graduate Self-Service Portal**, including registration, login, password change, and password recovery flows.
- **Database & Automated Seeding (`ApplicationDbContext`, `SeedData.cs`):**
  - Code-first **Entity Framework Core 9** with **SQL Server / LocalDB** (`(localdb)\MSSQLLocalDB`), EF Core migrations, and realistic seed data (graduates, companies, mentors, job postings, and career records).

## Tech Stack

- **Backend:** ASP.NET Core 9 MVC (`net9.0`), C#
- **Database & ORM:** Entity Framework Core 9, SQL Server / LocalDB
- **Authentication:** ASP.NET Core Identity (Role-based: `Admin` & `Mezun`)
- **Frontend & Charts:** Razor Views, Bootstrap, JavaScript, Chart.js

## Getting Started

```bash
dotnet ef database update
dotnet run
```

> Defaults to `(localdb)\MSSQLLocalDB` in `appsettings.json` and automatically seeds a demo admin account (`admin@universite.edu.tr` / `Admin123!`) plus sample alumni, mentors, companies, and job postings on first launch.
