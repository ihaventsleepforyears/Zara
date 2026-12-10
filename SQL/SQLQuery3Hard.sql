WITH ServiceRevenue AS
(
    SELECT
        Services.ServiceName,
        COUNT(*) AS TotalOrders,
        SUM(AppointmentServices.Quantity *
            AppointmentServices.PriceAtBooking) AS TotalRevenue
    FROM AppointmentServices
    INNER JOIN Services
        ON AppointmentServices.ServiceID = Services.ServiceID
    INNER JOIN Appointments
        ON AppointmentServices.AppointmentID = Appointments.AppointmentID
    WHERE Appointments.AppointmentStatus = N'Завершена'
    GROUP BY Services.ServiceName
)
SELECT
    ServiceName,
    TotalOrders,
    TotalRevenue,
    RANK() OVER (ORDER BY TotalRevenue DESC) AS RevenueRank
FROM ServiceRevenue
ORDER BY TotalRevenue DESC;