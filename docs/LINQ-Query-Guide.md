# Q3 - LINQ Query Guide (10 Marks)

All queries live in `Services/HospitalService.cs` and run **asynchronously** against the
`DbSet`s of `AppDbContext`. The **LINQ Query Lab** page (`/linq`) runs each one live and shows
the code next to the results.

| # | Requirement (marks) | Service method | LINQ feature |
|---|---|---|---|
| 1 | Query syntax (2) | `QuerySyntax_DoctorsInDepartment` | `from / where / orderby / select` |
| 2 | Method syntax with Where + Select (2) | `MethodSyntax_SearchPatients` | `Where(...).Select(...)` projection |
| 3 | Sorting and filtering (1) | `SortAndFilterAppointmentsAsync` | `Where`, `OrderBy`, `ThenBy` |
| 4 | Join across related entities (2) | `Join_AppointmentDetailsAsync` | query-syntax `join ... on ... equals` (4 tables) |
| 5 | Grouping and aggregation (2) | `Group_VisitsPerDoctorAsync`, `Group_SummaryPerDepartmentAsync` | `GroupBy`, `Count()`, conditional `Count(x => ...)` |
| 6 | Any / FirstOrDefault / Count (1) | `Any_DoctorHasAppointments`, `FirstOrDefault_TodaysFirstVisit`, `Count_TodaysVisits` | `AnyAsync`, `FirstOrDefaultAsync`, `CountAsync` |

## 1. Query syntax - doctors in a selected department

```csharp
var query = from d in db.Doctors
            where d.DepartmentId == departmentId
            orderby d.FullName
            select d;
return await query.ToListAsync();
```

Used by the **Doctors** page filter as well - choose a department and the grid reloads.

## 2. Method syntax - search patients and project selected fields

```csharp
return await db.Patients
    .Where(p => p.FullName.Contains(name))
    .OrderBy(p => p.FullName)
    .Select(p => new PatientSearchResult   // projection: only 4 fields leave the DB
    {
        PatientId = p.PatientId,
        FullName = p.FullName,
        Phone = p.Phone,
        BloodGroup = p.BloodGroup
    })
    .ToListAsync();
```

## 3. Sorting and filtering - appointment list

```csharp
var query = db.Appointments.Include(a => a.Patient).Include(a => a.Doctor).AsQueryable();
if (date.HasValue)  query = query.Where(a => a.AppointmentDate == date.Value);
if (status != null) query = query.Where(a => a.Status == status);
return await query.OrderBy(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime).ToListAsync();
```

## 4. Join - appointment with patient and doctor names

```csharp
var query =
    from a in db.Appointments
    join p  in db.Patients    on a.PatientId  equals p.PatientId
    join d  in db.Doctors     on a.DoctorId   equals d.DoctorId
    join dep in db.Departments on d.DepartmentId equals dep.DepartmentId
    orderby a.AppointmentDate descending, a.AppointmentTime
    select new AppointmentDetailRow
    {
        AppointmentId = a.AppointmentId,
        Date = a.AppointmentDate,
        Time = a.AppointmentTime,
        PatientName = p.FullName,
        DoctorName = d.FullName,
        DepartmentName = dep.Name,
        Reason = a.Reason,
        Status = a.Status
    };
```

## 5. Grouping and aggregation - visits per doctor

```csharp
return await db.Appointments
    .GroupBy(a => new { a.DoctorId, DoctorName = a.Doctor!.FullName, DepartmentName = a.Doctor.Department!.Name })
    .Select(g => new DoctorVisitSummary
    {
        DoctorId = g.Key.DoctorId,
        DoctorName = g.Key.DoctorName,
        DepartmentName = g.Key.DepartmentName,
        TotalAppointments = g.Count(),
        Completed = g.Count(x => x.Status == "Completed"),
        Cancelled = g.Count(x => x.Status == "Cancelled")
    })
    .OrderByDescending(x => x.TotalAppointments)
    .ToListAsync();
```

## 6. Any / FirstOrDefault / Count

```csharp
// Any: does the doctor have at least one appointment?
bool has = await db.Appointments.AnyAsync(a => a.DoctorId == doctorId);

// FirstOrDefault: today's earliest visit of that doctor (null when none)
var first = await db.Appointments
    .Where(a => a.DoctorId == doctorId && a.AppointmentDate == DateTime.Today)
    .OrderBy(a => a.AppointmentTime)
    .FirstOrDefaultAsync();

// Count: how many visits are booked today (hospital-wide)
int todayCount = await db.Appointments.CountAsync(a => a.AppointmentDate == DateTime.Today);
```

Bonus usage: the booking form on the Appointments page calls `IsDoctorBusyAsync(...)` which
uses `AnyAsync` to reject a duplicate doctor/date/time slot.

## Notes for the demo
- Query syntax compiles to the same expression tree as method syntax; both translate to SQL.
- Because every method returns `Task`, the pages `await` them - fully asynchronous DB access.
- `Include`/`ThenInclude` are used for eager loading of navigation properties (see Q5),
  separate from the query operators above.
