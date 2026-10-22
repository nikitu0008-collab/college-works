USE Database1Home;
GO

DELETE FROM Appointment_Materials;
DELETE FROM Supplier_Materials;
DELETE FROM Appointments;
DELETE FROM Dentist;
DELETE FROM Patients;
DELETE FROM Suppliers;
DELETE FROM Materials;
DELETE FROM Specializations;
GO

DBCC CHECKIDENT ('Appointments', RESEED, 0);
DBCC CHECKIDENT ('Dentist', RESEED, 0);
DBCC CHECKIDENT ('Patients', RESEED, 0);
DBCC CHECKIDENT ('Suppliers', RESEED, 0);
DBCC CHECKIDENT ('Materials', RESEED, 0);
DBCC CHECKIDENT ('Specializations', RESEED, 0);
GO

EXEC InsertData;
GO
