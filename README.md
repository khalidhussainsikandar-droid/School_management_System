# School Management System (SMS)

A production-ready ASP.NET Core MVC web application for school administration with role-based access (Admin, Teacher, Student, Parent).

## Tech Stack

- **.NET 8** (LTS)
- **ASP.NET Core MVC** with Areas
- **Entity Framework Core** (Code-First)
- **SQL Server**
- **ASP.NET Core Identity** (Authentication & Authorization)
- **Bootstrap 5** + Bootstrap Icons
- **QuestPDF** (Report Card, Timetable, Fee Report)
- **ClosedXML** (Excel Export)
- **MailKit** (SMTP Email for notifications)

## Quick Start

### 1. Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB, Express, or full)
- Visual Studio 2022 / VS Code / Rider

### 2. Configure Database
Update `appsettings.json` or use User Secrets:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SchoolManagementSystem;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 3. Run Migrations
```bash
cd School_management_System
dotnet ef database update
```
*Install EF tools if needed: `dotnet tool install --global dotnet-ef`*

### 4. Run Application
```bash
dotnet run
```
Open https://localhost:5001 (or the port shown).

### 5. Default Admin Login
- **Email:** admin@school.com
- **Password:** Admin@123
- **Change immediately in production!**

## Project Structure

```
School_management_System/
├── Areas/
│   ├── Admin/Views/       # Admin module views
│   ├── Identity/          # Identity UI (Login, Register)
│   ├── Teacher/Views/
│   ├── Student/Views/
│   └── Parent/Views/
├── Controllers/           # MVC Controllers by area
├── Data/                  # DbContext, Migrations, DbInitializer
├── Models/                # Domain entities
├── Services/              # Email, Notification, PDF, Excel
├── ViewModels/            # View-specific DTOs
├── Views/                 # Shared layout, Home
└── wwwroot/               # Static files, uploads
```

## Documentation

| Document | Description |
|----------|-------------|
| [DEVELOPMENT_ROADMAP.md](docs/DEVELOPMENT_ROADMAP.md) | Step-by-step development phases |
| [ER_DIAGRAM.md](docs/ER_DIAGRAM.md) | Database design & relationships |
| [DEPLOYMENT_GUIDE.md](docs/DEPLOYMENT_GUIDE.md) | Production & cloud deployment |
| [INTERVIEW_GUIDE.md](docs/INTERVIEW_GUIDE.md) | Interview Q&A for this project |

## Features Implemented

- [x] Identity with roles (Admin, Teacher, Student, Parent)
- [x] Role-based sidebar navigation
- [x] Admin: Dashboard, Students (CRUD, photo, Excel export), Classes, Teachers, Fees
- [x] Teacher: Dashboard, Attendance, Exams & Grades (stubs)
- [x] Student: Dashboard, Attendance, Grades, Timetable (stubs)
- [x] Parent: Dashboard, Children, Attendance, Fees (stubs)
- [x] Notification service (Email, DB logging, SMS-ready)
- [x] PDF generation (Report Card, Timetable, Fee Report)
- [x] Excel export (Students, Fee Report)
- [x] Anti-forgery, validation, authorization policies

## Next Steps (For Full Implementation)

1. **Teacher Attendance**: Implement bulk attendance marking with date validation (no future dates)
2. **Exams & Grades**: Create exams, enter grades (GPA/Percentage)
3. **Fee Management**: Add fee, record partial payments, late fee calculation, receipt PDF
4. **Student Report Card**: Wire up PDF download from Grades view
5. **Timetable**: CRUD for timetable, PDF download
6. **Parent-Student Link**: UI to link parents to students
7. **Absence Alerts**: Call `INotificationService.SendAbsenceAlertAsync` when marking absent
8. **Register with Role**: Scaffold Identity Register page to include role selection (or Admin-only user creation)

## License

Education University of Education (Multan)
