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
WHEN x.first_date > CAST(GETDATE() AS DATE) THEN 0
ELSE DATEDIFF(YEAR, x.first_date, CAST(GETDATE() AS DATE))
- CASE
    WHEN DATEADD(YEAR,
    DATEDIFF(YEAR, x.first_date, CAST(GETDATE() AS DATE)),
    x.first_date) > CAST(GETDATE() AS DATE)
    THEN 1
    ELSE 0
    END
END
FROM Dentist d
LEFT JOIN (
SELECT a.dentist_id, MIN(a.appointment_date) AS first_date
FROM Appointments a
WHERE a.dentist_id IN (
    SELECT dentist_id FROM inserted WHERE dentist_id IS NOT NULL
    UNION
    SELECT dentist_id FROM deleted  WHERE dentist_id IS NOT NULL
)
GROUP BY a.dentist_id) x ON x.dentist_id = d.id
WHERE d.id IN (SELECT dentist_id FROM inserted UNION SELECT dentist_id FROM deleted);
END
GO