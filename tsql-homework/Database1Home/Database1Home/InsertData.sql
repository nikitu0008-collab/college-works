USE Database1Home;
GO

CREATE OR ALTER PROCEDURE InsertData
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Specializations (name) VALUES
        (N'Therapist'),
        (N'Surgeon'),
        (N'Orthodontist'),
        (N'Periodontist');

    INSERT INTO Patients (first_name, middle_name, last_name, birth_date, phone, email) VALUES
        (N'John', N'Robert', N'Smith', '1990-05-12', N'89001234567', N'john.smith@mail.com'),
        (N'Emily', N'Grace', N'Johnson', '1985-09-23', N'89007654321', N'emily.johnson@mail.com'),
        (N'Michael', N'James', N'Williams', '1995-03-10', N'89005556677', N'michael.williams@mail.com'),
        (N'Sarah', N'Ann', N'Brown', '2000-07-18', N'89004443322', N'sarah.brown@mail.com'),
        (N'David', N'Thomas', N'Davis', '1988-12-01', N'89002221144', N'david.davis@mail.com'),
        (N'Alice', N'Marie', N'Johnson', '2005-08-20', N'89009998877', N'alice.johnson@mail.com'),
        (N'Bob', N'William', N'Miller', '1998-03-15', N'89008887766', N'bob.miller@mail.com'),
        (N'Carol', N'Elizabeth', N'Davis', '1992-11-28', N'89007776655', N'carol.davis@mail.com'),
        (N'Eva', N'Grace', N'Taylor', '1995-06-14', N'89006665544', N'eva.taylor@mail.com'),
        (N'Frank', N'Alan', N'White', '1980-01-05', N'89005554433', N'frank.white@mail.com');

    INSERT INTO Dentist (first_name, middle_name, last_name, experience, specialization_id) VALUES
        (N'Robert', N'Paul', N'Miller', 10, 1),
        (N'Anna', N'Lee', N'Wilson', 15, 2),
        (N'James', N'Henry', N'Taylor', 7, 3),
        (N'Olivia', N'Jane', N'Moore', 12, 4),
        (N'Michael', N'John', N'Clark', 8, 1),
        (N'Emma', N'Rose', N'Harris', 5, 3),
        (N'Daniel', N'Mark', N'Lewis', 9, 2),
        (N'Sophia', N'Ann', N'Walker', 6, 4);

    INSERT INTO Appointments (patient_id, dentist_id, appointment_date, complaints, diagnosis, treatment) VALUES
        (1, 1, '2025-10-22 09:00:00', N'Toothache', N'Caries', N'Filling'),
        (2, 1, '2025-10-22 10:30:00', N'Crown fell off', N'Extraction', N'Tooth extraction'),
        (3, 2, '2025-10-23 14:00:00', N'Misaligned bite', N'Distal occlusion', N'Braces consultation'),
        (4, 2, '2025-10-24 11:00:00', N'Bleeding gums', N'Gingivitis', N'Professional cleaning'),
        (5, 3, '2025-10-25 16:00:00', N'Sensitive teeth', N'Hypersensitivity', N'Fluoride treatment'),
        (6, 4, '2025-10-26 09:30:00', N'Toothache', N'Pulpitis', N'Root canal treatment'),
        (7, 5, '2025-10-27 12:00:00', N'Broken tooth', N'Fracture', N'Restoration'),
        (8, 2, '2025-10-28 15:00:00', N'Gum pain', N'Periodontitis', N'Gum treatment');

    INSERT INTO Suppliers (name, inn, contact_person) VALUES
        (N'DentalSupply Co', '1234567890', N'John Anderson'),
        (N'MedPro Supply', '0987654321', N'Mark Peterson');

    INSERT INTO Materials (name, unit, price) VALUES
        (N'Anesthesia', N'ampoule', 150.00),
        (N'Filling material', N'gram', 850.00),
        (N'Syringe', N'pcs', 25.00),
        (N'Antiseptic', N'bottle', 320.00);

    INSERT INTO Supplier_Materials (supplier_id, material_id) VALUES
        (1, 1),
        (1, 2),
        (2, 3),
        (2, 4);

    INSERT INTO Appointment_Materials (appointment_id, material_id, quantity) VALUES
        (1, 2, 0.5),
        (2, 1, 1),
        (2, 3, 1),
        (4, 4, 0.2),
        (5, 1, 1),
        (6, 2, 0.3),
        (7, 3, 2),
        (8, 4, 0.1);
END
GO
