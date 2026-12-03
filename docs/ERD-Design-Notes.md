# Q1 - ERD and Database Design Notes (10 Marks)

The complete diagram is in `ERD/Hospital_ERD.png` / `ERD/Hospital_ERD.pdf`
(crow's foot notation: entities, attributes, PK/FK labels, relationship names and cardinalities).

## Scenario recap
A hospital has **departments**, **doctors**, **doctor profiles**, **patients** and **appointments**.
Each doctor belongs to one department, has exactly one professional profile, patients book
appointments with doctors, and *Appointment* is the associative entity that stores its own
attributes (date, time, reason, status).

## Entities and keys

| Entity | Primary key | Foreign keys | Purpose |
|---|---|---|---|
| Department | `DepartmentId` | - | 1:M parent of doctors |
| Doctor | `DoctorId` | `DepartmentId` -> Department | central entity of all three relationships |
| DoctorProfile | `DoctorProfileId` | `DoctorId` -> Doctor (**UNIQUE**) | 1:1 child of Doctor |
| Patient | `PatientId` | - | 1:M parent of appointments |
| Appointment | `AppointmentId` | `PatientId` -> Patient, `DoctorId` -> Doctor | **junction / associative entity** resolving Patient x Doctor |

## The three required relationships

### 1. One-to-one (1:1): Doctor - DoctorProfile (2 marks)
- Business rule: *each doctor has exactly one profile*.
- Implementation rule: the FK lives on the child table - `DoctorProfile.DoctorId` - and a
  **unique index** is created on it, so a doctor cannot get two profiles and two doctors
  cannot share one profile.
- Fluent API (`Data/AppDbContext.cs`):
  ```csharp
  modelBuilder.Entity<DoctorProfile>().HasIndex(p => p.DoctorId).IsUnique();
  modelBuilder.Entity<DoctorProfile>()
      .HasOne(p => p.Doctor)
      .WithOne(d => d.Profile)
      .HasForeignKey<DoctorProfile>(p => p.DoctorId);
  ```
- Verification: doctor detail page shows exactly one profile; `IX_DoctorProfiles_DoctorId` is
  `unique: true` in the migration.

### 2. One-to-many (1:M): Department - Doctor (1 mark)
- One department has multiple doctors; every doctor has exactly one department.
- Implementation rule: FK `Doctor.DepartmentId` (non-nullable), navigation collections on both
  sides (`Department.Doctors`, `Doctor.Department`).
- Fluent API:
  ```csharp
  modelBuilder.Entity<Doctor>()
      .HasOne(d => d.Department)
      .WithMany(dep => dep.Doctors)
      .HasForeignKey(d => d.DepartmentId)
      .OnDelete(DeleteBehavior.Restrict);
  ```
- Verification: departments page shows a doctor count per department; deleting a department
  with doctors is blocked (`DeleteBehavior.Restrict`).

### 3. Many-to-many (M:N): Patient - Doctor through Appointment (2 marks)
- A patient can consult many doctors and a doctor can see many patients.
- Because the junction table needs **its own attributes** (date, time, reason, status), the
  many-to-many is modeled as the explicit **associative entity** `Appointment` with two FKs:
  `PatientId` and `DoctorId` - i.e. two 1:M relationships implemented as one M:N.
- Fluent API:
  ```csharp
  modelBuilder.Entity<Appointment>()
      .HasOne(a => a.Patient).WithMany(p => p.Appointments)
      .HasForeignKey(a => a.PatientId);
  modelBuilder.Entity<Appointment>()
      .HasOne(a => a.Doctor).WithMany(d => d.Appointments)
      .HasForeignKey(a => a.DoctorId);
  ```
- Verification: appointment rows persist both FKs + attributes; patient detail lists every
  doctor; doctor detail lists every patient; both proved in SSMS with joins.

## PK / FK summary for the diagram labels
- **PK** = primary key (identity column), **FK** = foreign key, **UQ** = unique key.
- `Appointment.Status` additionally carries a database CHECK constraint
  (`'Scheduled', 'Completed', 'Cancelled'`).

## Why not a hidden many-to-many skip table?
EF Core can create an implicit skip table for M:N, but the lab requires the associative
entity to hold its own attributes and to be CRUD-managed in the UI - so `Appointment`
must be a real entity class with its own `DbSet`, which is exactly what we did.
