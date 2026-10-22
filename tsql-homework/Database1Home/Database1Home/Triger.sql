USE Database1Home;
GO

CREATE OR ALTER TRIGGER trg_UpdateDentistExperience
ON Appointments
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE d
    SET d.experience =
        CASE
            WHEN x.first_date IS NULL THEN 0
            WHEN DATEDIFF(YEAR, x.first_date, GETDATE()) < 0 THEN 0
            ELSE DATEDIFF(YEAR, x.first_date, GETDATE())
        END
    FROM Dentist d
    LEFT JOIN (
        SELECT dentist_id, MIN(appointment_date) AS first_date
        FROM Appointments
        GROUP BY dentist_id
    ) x ON x.dentist_id = d.id
    WHERE d.id IN (SELECT dentist_id FROM inserted UNION SELECT dentist_id FROM deleted);
END
GO
