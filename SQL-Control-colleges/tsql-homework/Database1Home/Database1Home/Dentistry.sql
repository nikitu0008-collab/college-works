CREATE TABLE Specializations(
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL
)
GO

CREATE TABLE Patients(
    id INT IDENTITY(1,1) PRIMARY KEY,
    first_name NVARCHAR(100) NOT NULL,
    middle_name NVARCHAR(100) NULL,
    last_name NVARCHAR(100) NOT NULL,
    birth_date DATE NOT NULL,
    phone NVARCHAR(20) NULL UNIQUE,
    email NVARCHAR(100) NULL UNIQUE,
    CHECK (birth_date <= GETDATE())
)
GO

CREATE TABLE Dentist(
    id INT IDENTITY(1,1) PRIMARY KEY,
    first_name NVARCHAR(100) NOT NULL,
    middle_name NVARCHAR(100) NULL,
    last_name NVARCHAR(100) NOT NULL,
    experience INT NOT NULL DEFAULT 0,
    specialization_id INT NOT NULL,
    FOREIGN KEY (specialization_id) REFERENCES Specializations(id),
    CHECK (experience >= 0)
)
GO

CREATE TABLE Appointments(
    id INT IDENTITY(1,1) PRIMARY KEY,
    patient_id INT NOT NULL,
    dentist_id INT NOT NULL,    
    appointment_date DATETIME2 NOT NULL,
    complaints NVARCHAR(MAX) NULL,
    diagnosis NVARCHAR(MAX) NULL,
    treatment NVARCHAR(MAX) NULL,
    FOREIGN KEY (patient_id) REFERENCES Patients(id),
    FOREIGN KEY (dentist_id) REFERENCES Dentist(id),
    CHECK (DATEPART(HOUR, appointment_date) >= 8 AND DATEPART(HOUR, appointment_date) <= 20)
)
GO

CREATE TABLE Suppliers(
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(200) NOT NULL,
    inn CHAR(10) NOT NULL UNIQUE,
    contact_person NVARCHAR(150) NOT NULL,
    CHECK (inn NOT LIKE '%[^0-9]%')
)
GO

CREATE TABLE Materials(
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(200) NOT NULL,
    unit NVARCHAR(20) NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    CHECK (price >= 0)
)
GO

CREATE TABLE Supplier_Materials(
    supplier_id INT NOT NULL,
    material_id INT NOT NULL,
    PRIMARY KEY (supplier_id, material_id),
    FOREIGN KEY (supplier_id) REFERENCES Suppliers(id),
    FOREIGN KEY (material_id) REFERENCES Materials(id)
)
GO

CREATE TABLE Appointment_Materials(
    appointment_id INT NOT NULL,
    material_id INT NOT NULL,
    quantity DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (appointment_id, material_id),
    FOREIGN KEY (appointment_id) REFERENCES Appointments(id),
    FOREIGN KEY (material_id) REFERENCES Materials(id),
    CHECK (quantity > 0)
)
GO
