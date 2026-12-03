-- =====================================================================
-- Q5: Relationship Verification Script for SQL Server / SSMS
-- Database: HospitalAppDb (created by EF Core migration "InitialCreate")
-- Run each batch separately and show the result grids to the instructor.
-- =====================================================================

USE HospitalAppDb;
GO

-- ---------------------------------------------------------------
-- 0. All tables created by the migration
-- ---------------------------------------------------------------
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- ---------------------------------------------------------------
-- 1. Show the FOREIGN KEYS (1:1, 1:M and the two M:N junction FKs)
-- ---------------------------------------------------------------
SELECT fk.name                                  AS ConstraintName,
       OBJECT_NAME(fk.parent_object_id)         AS ChildTable,
       COL_NAME(fkc.parent_object_id, fkc.parent_column_id)  AS ChildColumn,
       OBJECT_NAME(fk.referenced_object_id)     AS ParentTable,
       COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS ParentColumn,
       fk.delete_referential_action_desc        AS OnDelete
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
ORDER BY ChildTable;

-- Expected:
--   DoctorProfiles.DoctorId  -> Doctors.DoctorId   (CASCADE)   = 1:1
--   Doctors.DepartmentId     -> Departments        (RESTRICT)  = 1:M
--   Appointments.PatientId   -> Patients           (RESTRICT)  = M:N junction FK
--   Appointments.DoctorId    -> Doctors            (RESTRICT)  = M:N junction FK

-- ---------------------------------------------------------------
-- 2. Show the UNIQUE index that enforces the 1:1 relationship
-- ---------------------------------------------------------------
EXEC sp_helpindex 'DoctorProfiles';
-- IX_DoctorProfiles_DoctorId must be listed as [unique] [non-clustered]

-- ---------------------------------------------------------------
-- 3. 1:M evidence - one department, many doctors
-- ---------------------------------------------------------------
SELECT d.Name AS Department, d.Location, COUNT(doc.DoctorId) AS DoctorCount
FROM Departments d
LEFT JOIN Doctors doc ON doc.DepartmentId = d.DepartmentId
GROUP BY d.Name, d.Location
ORDER BY DoctorCount DESC;

-- ---------------------------------------------------------------
-- 4. 1:1 evidence - every doctor joined to exactly one profile
-- ---------------------------------------------------------------
SELECT doc.FullName, doc.Email, p.Qualification, p.Specialization, p.YearsOfExperience
FROM Doctors doc
INNER JOIN DoctorProfiles p ON p.DoctorId = doc.DoctorId;   -- 1:1 unique FK join

-- Try to prove uniqueness: this must return 0 rows
SELECT DoctorId, COUNT(*) AS ProfilesPerDoctor
FROM DoctorProfiles
GROUP BY DoctorId
HAVING COUNT(*) > 1;

-- ---------------------------------------------------------------
-- 5. M:N evidence - patients x doctors through the junction table
--    (a patient seen by several doctors AND a doctor seeing several patients)
-- ---------------------------------------------------------------
SELECT p.FullName AS Patient, doc.FullName AS Doctor, dep.Name AS Department,
       a.AppointmentDate, a.AppointmentTime, a.Reason, a.Status
FROM Appointments a
JOIN Patients p    ON p.PatientId  = a.PatientId
JOIN Doctors doc   ON doc.DoctorId = a.DoctorId
JOIN Departments dep ON dep.DepartmentId = doc.DepartmentId
ORDER BY p.FullName, a.AppointmentDate;

-- Grouping proof: how many DISTINCT doctors each patient consulted
SELECT p.FullName AS Patient, COUNT(DISTINCT a.DoctorId) AS DistinctDoctors
FROM Appointments a
JOIN Patients p ON p.PatientId = a.PatientId
GROUP BY p.FullName
ORDER BY DistinctDoctors DESC;

-- ---------------------------------------------------------------
-- 6. Same aggregation the LINQ GroupBy demo performs
-- ---------------------------------------------------------------
SELECT doc.FullName AS Doctor, dep.Name AS Department,
       COUNT(*) AS TotalAppointments,
       SUM(CASE WHEN a.Status = 'Completed' THEN 1 ELSE 0 END) AS Completed,
       SUM(CASE WHEN a.Status = 'Cancelled' THEN 1 ELSE 0 END) AS Cancelled
FROM Appointments a
JOIN Doctors doc ON doc.DoctorId = a.DoctorId
JOIN Departments dep ON dep.DepartmentId = doc.DepartmentId
GROUP BY doc.FullName, dep.Name
ORDER BY TotalAppointments DESC;
