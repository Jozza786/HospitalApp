# Hospital Appointment & Department Management System

**Blazor Web App (Interactive Server) + EF Core 8 Code-First + SQL Server**
Course Code 284 | Visual Programming Lab | 50 Marks Assessment

This project implements all five lab questions: ERD design, EF Core Code-First with
SQL Server, LINQ queries, a Blazor frontend with routing + CRUD, and verified
one-to-one / one-to-many / many-to-many relationships.

---

## 1. How to Run (step by step)

1. Install **Visual Studio 2022** (17.8+) or the **.NET 8 SDK**, and **SQL Server**
   (LocalDB ships with Visual Studio: `(localdb)\MSSQLLocalDB`).
2. Open `HospitalApp.sln` in Visual Studio and press **F5**
   *(or run `dotnet run` from the `HospitalApp` folder).*
3. On startup the app automatically:
   - applies the EF Core migration `InitialCreate` (creates `HospitalAppDb` + all tables), and
   - seeds 4 departments, 6 doctors (with profiles), 5 patients and 12 appointments.
4. Open the shown URL, e.g. `https://localhost:7xxx` - the **Dashboard** appears.

> **Connection string** lives in `HospitalApp/appsettings.json`:
> ```json
> "HospitalDb": "Server=(localdb)\\MSSQLLocalDB;Database=HospitalAppDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
> ```
> For SQL Express use `Server=localhost\\SQLEXPRESS;...`.
> For SQL authentication use `Server=...;Database=HospitalAppDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True`
> (do not commit real passwords).

### Useful commands

```bash
dotnet ef database update              # create / update the database manually
dotnet ef migrations list              # list migrations
dotnet ef migrations add V2            # add a new migration after model changes
```

---

## 2. Where Each Question Is Answered

| Question | Where to look |
|----------|---------------|
| **Q1 - ERD (10)** | `ERD/Hospital_ERD.png` and `ERD/Hospital_ERD.pdf`; design notes in `docs/ERD-Design-Notes.md` |
| **Q2 - EF Core Code First (10)** | `Models/` (5 entity classes with validation attributes), `Data/AppDbContext.cs` (DbContext + DbSets + Fluent API), `Migrations/` (generated migration + snapshot), `Program.cs` (SQL Server provider + connection string) |
| **Q3 - LINQ Queries (10)** | `Services/HospitalService.cs` - every required query type has a method named `QuerySyntax_*`, `MethodSyntax_*`, `SortAndFilter*`, `Join_*`, `Group_*`, `Any_*`, `FirstOrDefault_*`, `Count_*`; live demos on the **LINQ Query Lab** page (`/linq`) |
| **Q4 - Blazor Frontend + CRUD (10)** | `Components/Pages/` - Dashboard (`/`), Departments (`/departments`), Doctors (`/doctors`), Doctor detail (`/doctors/{Id:int}`), Patients (`/patients`), Patient detail (`/patients/{Id:int}`), Appointments (`/appointments`), LINQ Lab (`/linq`); navigation in `Components/Layout/NavMenu.razor`; all DB work goes through `Services/` registered with DI |
| **Q5 - Relationship Verification (10)** | Open the Doctor detail page (1:1 profile + department + appointment history), Patient detail page (all doctors consulted), and run `docs/Relationship-Verification-SQL.sql` in SSMS |

---

## 3. Project Structure

```
HospitalAppointmentSystem/
├── HospitalApp.sln
├── ERD/                              # Q1 deliverable (PNG + PDF, crow's foot notation)
├── docs/                             # design notes, SQL verification, viva notes
└── HospitalApp/
    ├── Program.cs                    # DI registrations + migrate/seed at startup
    ├── appsettings.json              # SQL Server connection string
    ├── Migrations/                   # EF Core Code-First migration + snapshot
    ├── Models/                       # 5 entities + DTO projections
    ├── Data/
    │   ├── AppDbContext.cs           # DbContext, DbSets, Fluent API (all 3 relationships)
    │   └── DbSeeder.cs               # Database.Migrate() + sample data
    ├── Services/
    │   ├── IHospitalService.cs       # repository/service interface
    │   └── HospitalService.cs        # ALL database + LINQ logic (async)
    └── Components/
        ├── App.razor / Routes.razor  # global InteractiveServer render mode
        ├── Layout/                   # MainLayout + NavMenu
        └── Pages/                    # 8 routable pages (see Q4 row above)
```

---

## 4. Demo Checklist for the Instructor

1. **Dashboard** (`/`) - totals for departments, doctors, patients, appointments + per-department chart.
2. **Departments** (`/departments`) - create, edit; try deleting "Cardiology" - it is blocked because it has doctors (safe delete).
3. **Doctors** (`/doctors`) - filter by department (query syntax), add a doctor with a 1:1 profile, click a name to open `/doctors/{id}`.
4. **Doctor detail** (`/doctors/{id}`) - one profile (1:1), one department (1:M), appointment history with patient names (M:N), plus live `Any()` check.
5. **Patients** (`/patients`) - register, edit, search; open `/patients/{id}` to see every doctor consulted.
6. **Appointments** (`/appointments`) - book (patient + doctor + date/time + reason), edit, **Cancel** (status change) and Delete; filter by status/date/name; duplicate slot booking is rejected via `Any()`.
7. **LINQ Query Lab** (`/linq`) - run each of the six Q3 demonstrations live.
8. **SSMS** - run `docs/Relationship-Verification-SQL.sql` to show the FKs, the unique index and real related rows.
