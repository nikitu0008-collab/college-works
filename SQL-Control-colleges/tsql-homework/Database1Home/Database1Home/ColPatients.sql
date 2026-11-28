USE Database1Home;
GO

SELECT
    d.id,
    d.last_name + N' ' + d.first_name AS FIO,
    COUNT(a.id) AS Kolvo
FROM Dentist d
LEFT JOIN Appointments a ON d.id = a.dentist_id
GROUP BY d.id, d.last_name, d.first_name
ORDER BY d.last_name;
GO
