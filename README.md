# Overview

A **.NET 10 Web API** that stores student course enrollments in **SQL Server**, and a **React + MUI** single-page app to search, filter, sort, page and edit them.

## Screenshots

**Search, filter, sort**

![Enrollment list with a search](docs/images/search.jpg)

**Add an enrollment.**

![Add enrollment form](docs/images/add-enrollment-form.jpg)

**Phone layout.**

<img src="docs/images/mobile.jpg" alt="Phone layout" width="300">

**API reference (Scalar).** The POST endpoint accepts JSON, urlencoded form and multipart form-data.

![Scalar API reference for POST /api/enrollments](docs/images/scalar-api-reference.jpg)

## Quick start

### Prerequisites

You need the .NET 10 SDK, Node.js 20 or newer, and a SQL Server or a SQL LocalDB.

| Tool | Check if installed | Install |
|---|---|---|
| .NET 10 SDK | `dotnet --version` (should start with 10) | `winget install Microsoft.DotNet.SDK.10` |
| Node.js (includes npm) | `node --version` (v20 or newer) | `winget install OpenJS.NodeJS.LTS` |
| SQL Server | - | `winget install Microsoft.SQLServer.2022.Express` |

If you install SQL Server Express instead of LocalDB, it usually creates an instance named `SQLEXPRESS`. Change the connection string in `api/Enrollment.Api/appsettings.json` to `Server=localhost\SQLEXPRESS;Database=EnrollmentDb;Trusted_Connection=True;TrustServerCertificate=True`.

### Run it

```powershell
# Terminal 1 - API (creates the database, migration, seeds 300 enrollments on first start)
dotnet run --project api/Enrollment.Api --launch-profile http

# Terminal 2 - web app
cd web
npm install
npm run dev
```

| Component | URL |
|---|---|
| Web app | http://localhost:5173 |
| API reference (Scalar) | http://localhost:5239/scalar |

Run the tests: `dotnet test api`.

Other SQL Server: change `ConnectionStrings:EnrollmentDb` in `api/Enrollment.Api/appsettings.json`.

Other API address: change `VITE_API_BASE_URL` in `web/.env.development`.

## Architecture

```
React SPA  --HTTP/JSON-->  ASP.NET Core API  --EF Core-->  SQL Server
(web/)                     (api/Enrollment.Api)             (EnrollmentDb)
```

| Layer | Technology | Azure (free tier) |
|---|---|---|
| Front end | React 19, TypeScript, Vite, MUI 9, MUI X DataGrid | Static Web Apps |
| Back end | ASP.NET Core controllers, .NET 10, EF Core 10 | App Service F1 |
| Database | SQL Server (LocalDB locally) | Azure SQL Database |
| Tests | xUnit, WebApplicationFactory, SQLite in memory | - |

Request flow for a search: `EnrollmentsController` (HTTP request) -> `EnrollmentService` (Business logic) -> `EnrollmentDbContext` (EF Core -> SQL).

## Project structure

```
api/
  Enrollment.Api/
    Controllers/   EnrollmentsController, MajorsController - HTTP layer
    Services/      EnrollmentService (search, create, update), ReferenceDataService
    Contracts/     request / response / query models and enums
    Binding/       EnrollmentRequestModelBinder - reads JSON or form body
    OpenApi/       transformers that make Scalar show the body formats
    Data/          DbContext, ReferenceData, EnrollmentSeeder, Migrations
    Models/        EF entities
  Enrollment.Api.Tests/   integration tests
web/src/
  api/          API fetch client
  hooks/        useEnrollmentSearch, useDebouncedValue, useMajors, useCoursesForMajor
  components/   SearchToolbar, EnrollmentGrid, EnrollmentCardList, EnrollmentDialog, ...
```

## Database

```
Statuses     (Id, Name)                          Enrolled=1, Waitlisted=2, Dropped=3
Majors       (Id, Code, Name)                    CS, Computer Science
Courses      (Id, Code, Title)                   CS340, Database Systems
MajorCourses (MajorId, CourseId)                 which courses count toward which major (many-to-many)
Students     (Id, FullName, Email, MajorId, CreatedDate, ModifiedDate)
Enrollments  (Id, StudentId, CourseId, StatusId, CreatedDate, ModifiedDate)
```

- Unique: `Students.Email`, `Majors.Code`, `Courses.Code`, and `Enrollments(StudentId, CourseId)` - the last one stops duplicate enrollments at the database level.
- Statuses, majors, courses and the major-course links are **reference data** inserted by the migration (`HasData`), so every environment has identical rows. Students and enrollments are **demo data** inserted by `EnrollmentSeeder` when the Students table is empty.

## API

Each endpoint is a controller action that calls a service. Try them in Scalar at `http://localhost:5239/scalar`.

| Method | Endpoint | What it does |
|---|---|---|
| GET | `/api/enrollments` | Searches, filters, sorts and pages enrollments |
| GET | `/api/enrollments/{id}` | Returns one enrollment |
| POST | `/api/enrollments` | Enrolls a student in a course |
| PUT | `/api/enrollments/{id}` | Edits an enrollment |
| GET | `/api/majors` | Lists the majors for the dropdowns |
| GET | `/api/majors/{code}/courses` | Lists the courses that count toward a major |

## Front end

- `useEnrollmentSearch` owns the search text, mode, filters, sort and page, and loads the data.
- `useDebouncedValue` waits 300 ms after the last keystroke, and no request is sent below 3 characters.
- The grid sorts and pages on the server.
- The form's Course dropdown shows only the courses for the chosen major.

## Sample request (Scalar)

1. Open http://localhost:5239/scalar, choose `POST /api/enrollments`, **Test Request**.
2. Send JSON (default), then switch the body type to **Form URL Encoded** and **Multipart Form** and send each. Pick `majorCode` from the dropdown.
3. Send the same enrollment again to see the 409. Use `majorCode=CS` with `courseCode=BIO101` to see the 400.
4. Call `GET /api/enrollments` or open the web app to see the rows.