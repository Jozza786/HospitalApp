# Viva / Demonstration Preparation Notes

Short answers to the points the instructor may ask you to explain.

## DbContext
- The bridge between your C# classes and the database; inherits `DbContext`
  (`Data/AppDbContext.cs`).
- Holds `DbSet<T>` properties (one per table), manages change tracking, and translates
  LINQ to SQL.
- Configures relationships in `OnModelCreating` (our Fluent API section).
- Registered in `Program.cs` with `AddDbContextFactory<AppDbContext>(o => o.UseSqlServer(...))`;
  the service layer takes `IDbContextFactory<AppDbContext>` and creates a short-lived context
  per operation (a `DbContext` is not thread-safe, which matters in Blazor Server).

## DbSet
- `DbSet<Department> Departments`, `DbSet<Doctor> Doctors`, `DbSet<DoctorProfile> DoctorProfiles`,
  `DbSet<Patient> Patients`, `DbSet<Appointment> Appointments`.
- Each maps to a SQL Server table; LINQ written against a DbSet becomes SQL
  (e.g. `db.Appointments.CountAsync(a => a.AppointmentDate == today)` becomes
  `SELECT COUNT(*) ... WHERE AppointmentDate = @p`).

## Migration
- Code-First: EF Core compares your model with the last snapshot and generates a
  `Migration` class with `Up()`/`Down()` SQL operations.
- Ours: `Migrations/20261129140621_InitialCreate.cs` + `.Designer.cs` +
  `AppDbContextModelSnapshot.cs`, created with `dotnet ef migrations add InitialCreate`.
- Applied with `dotnet ef database update`; our app also calls `context.Database.Migrate()`
  at startup so the database always exists before the first request.
- The migration creates 5 tables, 4 FKs, 1 unique index (1:1), 1 check constraint and indexes.

## Navigation property
- A C# property on one entity that points to the related entity/entities
  (`Doctor.Department`, `Doctor.Profile`, `Doctor.Appointments`, `Patient.Appointments`,
  `Appointment.Patient`, `Appointment.Doctor`).
- They let you write object-oriented code (`doc.Profile.Qualification`) while EF Core issues
  joins; `Include`/`ThenInclude` eager-load them in one SQL query.

## Primary key
- Uniquely identifies each row; defined with `[Key]` and identity columns
  (`DepartmentId`, `DoctorId`, `DoctorProfileId`, `PatientId`, `AppointmentId`).

## Foreign key
- A column referencing the parent's PK: `Doctor.DepartmentId`, `DoctorProfile.DoctorId`
  (unique!), `Appointment.PatientId`, `Appointment.DoctorId`.
- Enforced by SQL constraints (`FK_...`); our delete rules: profile cascades with its doctor,
  doctor/patient/appointment FKs are `Restrict` (safe deletes in the UI check first).

## Junction / associative entity
- A table that resolves a many-to-many relationship by holding two FKs and (unlike a plain
  skip table) **its own attributes**.
- `Appointment` stores `PatientId` + `DoctorId` + date, time, reason, status - which is why
  we model it as a real entity with its own `DbSet` and CRUD screens instead of letting EF
  Core hide the M:N mapping.

## Things you may be asked to do live
1. Add a doctor (with profile) from the Doctors page - 1:1 insert in one transaction.
2. Register a patient, then book an appointment for him/her - M:N insert into the junction table.
3. Query appointments by date - filter the Appointments page, or run the LINQ lab #3.
4. Group visits by doctor - LINQ lab #5 (show the SQL if asked: GROUP BY with COUNT).
5. Demonstrate how the 1:1 is enforced - try explaining the unique FK or show
   `sp_helpindex 'DoctorProfiles'`.
6. Delete a department with doctors - blocked; explain `DeleteBehavior.Restrict`.
