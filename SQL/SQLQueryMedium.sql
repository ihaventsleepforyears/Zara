SELECT
    Clients.FirstName + N' ' + Clients.LastName AS Client,
    Employees.FirstName + N' ' + Employees.LastName AS Employee,
    Employees.Position,
    Appointments.AppointmentDateTime,
    Appointments.AppointmentStatus
FROM Appointments
INNER JOIN Clients
    ON Appointments.ClientID = Clients.ClientID
INNER JOIN Employees
    ON Appointments.EmployeeID = Employees.EmployeeID
ORDER BY Appointments.AppointmentDateTime;