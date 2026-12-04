USE Database1Home;
GO

SELECT
    p.last_name + N' ' + p.first_name + ISNULL(N' ' + p.middle_name, N'') AS FIO,
    a.appointment_date AS DataPriema
FROM Appointments a
JOIN Patients p ON p.id = a.patient_id
WHERE a.dentist_id = 2
ORDER BY a.appointment_date;
GO
