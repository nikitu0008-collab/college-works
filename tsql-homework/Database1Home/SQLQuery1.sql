IF DB_ID('Database1Home') IS NULL
    CREATE DATABASE Database1Home;
GO

USE Database1Home;
GO

IF OBJECT_ID('Specializations', 'U') IS NULL
BEGIN
    CREATE TABLE Specializations (
        id INT IDENTITY(1,1) PRIMARY KEY,
        name NVARCHAR(100) NOT NULL
    );
END
GO

IF OBJECT_ID('Patients', 'U') IS NULL
BEGIN
    CREATE TABLE Patients (
        id INT IDENTITY(1,1) PRIMARY KEY,
        first_name NVARCHAR(100) NOT NULL,
        middle_name NVARCHAR(100) NULL,
        last_name NVARCHAR(100) NOT NULL,
        birth_date DATE NOT NULL,
        phone NVARCHAR(20) NULL UNIQUE,
        email NVARCHAR(100) NULL UNIQUE,
        CONSTRAINT CK_Patients_BirthDate CHECK (birth_date <= GETDATE())
    );
END
GO

IF OBJECT_ID('Dentist', 'U') IS NULL
BEGIN
    CREATE TABLE Dentist (
        id INT IDENTITY(1,1) PRIMARY KEY,
        first_name NVARCHAR(100) NOT NULL,
        middle_name NVARCHAR(100) NULL,
        last_name NVARCHAR(100) NOT NULL,
        experience INT NOT NULL DEFAULT 0,
        specialization_id INT NOT NULL,
        CONSTRAINT FK_Dentist_Specialization FOREIGN KEY (specialization_id) REFERENCES Specializations(id),
        CONSTRAINT CK_Dentist_Experience CHECK (experience >= 0)
    );
END
GO

IF OBJECT_ID('Appointments', 'U') IS NULL
BEGIN
    CREATE TABLE Appointments (
        id INT IDENTITY(1,1) PRIMARY KEY,
        patient_id INT NOT NULL,
        dentist_id INT NOT NULL,
        appointment_date DATETIME2 NOT NULL,
        complaints NVARCHAR(MAX) NULL,
        diagnosis NVARCHAR(MAX) NULL,
        treatment NVARCHAR(MAX) NULL,
        CONSTRAINT FK_Appointments_Patient FOREIGN KEY (patient_id) REFERENCES Patients(id),
        CONSTRAINT FK_Appointments_Dentist FOREIGN KEY (dentist_id) REFERENCES Dentist(id),
        CONSTRAINT CK_Appointments_Time CHECK (DATEPART(HOUR, appointment_date) >= 8 AND DATEPART(HOUR, appointment_date) <= 20)
    );
END
GO

IF OBJECT_ID('Suppliers', 'U') IS NULL
BEGIN
    CREATE TABLE Suppliers (
        id INT IDENTITY(1,1) PRIMARY KEY,
        name NVARCHAR(200) NOT NULL,
        inn CHAR(10) NOT NULL UNIQUE,
        contact_person NVARCHAR(150) NOT NULL,
        CONSTRAINT CK_Suppliers_Inn CHECK (inn NOT LIKE '%[^0-9]%')
    );
END
GO

IF OBJECT_ID('Materials', 'U') IS NULL
BEGIN
    CREATE TABLE Materials (
        id INT IDENTITY(1,1) PRIMARY KEY,
        name NVARCHAR(200) NOT NULL,
        unit NVARCHAR(20) NOT NULL,
        price DECIMAL(10,2) NOT NULL,
        CONSTRAINT CK_Materials_Price CHECK (price >= 0)
    );
END
GO

IF OBJECT_ID('Supplier_Materials', 'U') IS NULL
BEGIN
    CREATE TABLE Supplier_Materials (
        supplier_id INT NOT NULL,
        material_id INT NOT NULL,
        PRIMARY KEY (supplier_id, material_id),
        CONSTRAINT FK_SupplierMaterials_Supplier FOREIGN KEY (supplier_id) REFERENCES Suppliers(id),
        CONSTRAINT FK_SupplierMaterials_Material FOREIGN KEY (material_id) REFERENCES Materials(id)
    );
END
GO

IF OBJECT_ID('Appointment_Materials', 'U') IS NULL
BEGIN
    CREATE TABLE Appointment_Materials (
        appointment_id INT NOT NULL,
        material_id INT NOT NULL,
        quantity DECIMAL(10,2) NOT NULL,
        PRIMARY KEY (appointment_id, material_id),
        CONSTRAINT FK_AppointmentMaterials_Appointment FOREIGN KEY (appointment_id) REFERENCES Appointments(id),
        CONSTRAINT FK_AppointmentMaterials_Material FOREIGN KEY (material_id) REFERENCES Materials(id),
        CONSTRAINT CK_AppointmentMaterials_Quantity CHECK (quantity > 0)
    );
END
GO
