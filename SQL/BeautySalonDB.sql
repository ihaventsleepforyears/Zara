/*
    BeautySalonDB - база данных салона красоты (11 таблиц)
    Совместимо с Microsoft SQL Server / SSMS 22.

    ВНИМАНИЕ: скрипт удаляет существующую базу BeautySalonDB и создает ее заново.
    Все таблицы, связи, ограничения и демонстрационные данные создаются автоматически.
*/

USE master;
GO

IF DB_ID(N'BeautySalonDB') IS NOT NULL
BEGIN
    ALTER DATABASE BeautySalonDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BeautySalonDB;
END;
GO

CREATE DATABASE BeautySalonDB;
GO
USE BeautySalonDB;
GO

/* 1. Клиенты */
CREATE TABLE dbo.Clients
(
    ClientID INT IDENTITY(1,1) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    BirthDate DATE NULL,
    RegistrationDate DATE NOT NULL CONSTRAINT DF_Clients_RegistrationDate DEFAULT (CONVERT(date, GETDATE())),
    CONSTRAINT PK_Clients PRIMARY KEY (ClientID),
    CONSTRAINT UQ_Clients_Phone UNIQUE (Phone)
);
GO

/* Email необязателен, поэтому уникальность проверяем фильтрованным индексом:
   обычный UNIQUE допускает только один NULL, а клиентов без почты может быть много. */
CREATE UNIQUE INDEX UX_Clients_Email ON dbo.Clients(Email) WHERE Email IS NOT NULL;
GO

/* 2. Сотрудники */
CREATE TABLE dbo.Employees
(
    EmployeeID INT IDENTITY(1,1) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Position NVARCHAR(60) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    HireDate DATE NOT NULL,
    Salary DECIMAL(10,2) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT (1),
    CONSTRAINT PK_Employees PRIMARY KEY (EmployeeID),
    CONSTRAINT UQ_Employees_Phone UNIQUE (Phone),
    CONSTRAINT CK_Employees_Salary CHECK (Salary >= 0)
);
GO

/* 3. Услуги */
CREATE TABLE dbo.Services
(
    ServiceID INT IDENTITY(1,1) NOT NULL,
    ServiceName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(250) NULL,
    DurationMinutes SMALLINT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_Services PRIMARY KEY (ServiceID),
    CONSTRAINT UQ_Services_ServiceName UNIQUE (ServiceName),
    CONSTRAINT CK_Services_Duration CHECK (DurationMinutes > 0),
    CONSTRAINT CK_Services_Price CHECK (Price >= 0)
);
GO

/* 4. Услуги, которые может выполнять каждый сотрудник (связь многие-ко-многим) */
CREATE TABLE dbo.EmployeeServices
(
    EmployeeID INT NOT NULL,
    ServiceID INT NOT NULL,
    ExperienceYears TINYINT NOT NULL CONSTRAINT DF_EmployeeServices_Experience DEFAULT (0),
    CONSTRAINT PK_EmployeeServices PRIMARY KEY (EmployeeID, ServiceID),
    CONSTRAINT FK_EmployeeServices_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT FK_EmployeeServices_Services FOREIGN KEY (ServiceID) REFERENCES dbo.Services(ServiceID),
    CONSTRAINT CK_EmployeeServices_Experience CHECK (ExperienceYears <= 60)
);
GO

/* 5. Записи клиентов */
CREATE TABLE dbo.Appointments
(
    AppointmentID INT IDENTITY(1,1) NOT NULL,
    ClientID INT NOT NULL,
    EmployeeID INT NOT NULL,
    AppointmentDateTime DATETIME2(0) NOT NULL,
    AppointmentStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Appointments_Status DEFAULT (N'Запланирована'),
    Notes NVARCHAR(300) NULL,
    CONSTRAINT PK_Appointments PRIMARY KEY (AppointmentID),
    CONSTRAINT FK_Appointments_Clients FOREIGN KEY (ClientID) REFERENCES dbo.Clients(ClientID),
    CONSTRAINT FK_Appointments_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT CK_Appointments_Status CHECK (AppointmentStatus IN (N'Запланирована', N'Завершена', N'Отменена', N'Неявка'))
);
GO

/* 6. Услуги внутри записи (связь многие-ко-многим) */
CREATE TABLE dbo.AppointmentServices
(
    AppointmentID INT NOT NULL,
    ServiceID INT NOT NULL,
    Quantity TINYINT NOT NULL CONSTRAINT DF_AppointmentServices_Quantity DEFAULT (1),
    PriceAtBooking DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_AppointmentServices PRIMARY KEY (AppointmentID, ServiceID),
    CONSTRAINT FK_AppointmentServices_Appointments FOREIGN KEY (AppointmentID) REFERENCES dbo.Appointments(AppointmentID),
    CONSTRAINT FK_AppointmentServices_Services FOREIGN KEY (ServiceID) REFERENCES dbo.Services(ServiceID),
    CONSTRAINT CK_AppointmentServices_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_AppointmentServices_Price CHECK (PriceAtBooking >= 0)
);
GO

/* 7. Оплаты */
CREATE TABLE dbo.Payments
(
    PaymentID INT IDENTITY(1,1) NOT NULL,
    AppointmentID INT NOT NULL,
    PaymentDateTime DATETIME2(0) NOT NULL CONSTRAINT DF_Payments_Date DEFAULT (SYSDATETIME()),
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod NVARCHAR(20) NOT NULL,
    PaymentStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Payments_Status DEFAULT (N'Оплачено'),
    CONSTRAINT PK_Payments PRIMARY KEY (PaymentID),
    CONSTRAINT FK_Payments_Appointments FOREIGN KEY (AppointmentID) REFERENCES dbo.Appointments(AppointmentID),
    CONSTRAINT CK_Payments_Amount CHECK (Amount >= 0),
    CONSTRAINT CK_Payments_Method CHECK (PaymentMethod IN (N'Наличные', N'Карта', N'Перевод')),
    CONSTRAINT CK_Payments_Status CHECK (PaymentStatus IN (N'Оплачено', N'Ожидает', N'Возврат'))
);
GO

/* 8. Товары и материалы */
CREATE TABLE dbo.Products
(
    ProductID INT IDENTITY(1,1) NOT NULL,
    ProductName NVARCHAR(100) NOT NULL,
    Category NVARCHAR(60) NOT NULL,
    Unit NVARCHAR(20) NOT NULL,
    PurchasePrice DECIMAL(10,2) NOT NULL,
    SalePrice DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_Products PRIMARY KEY (ProductID),
    CONSTRAINT UQ_Products_ProductName UNIQUE (ProductName),
    CONSTRAINT CK_Products_PurchasePrice CHECK (PurchasePrice >= 0),
    CONSTRAINT CK_Products_SalePrice CHECK (SalePrice >= 0)
);
GO

/* 9. Движение складских остатков */
CREATE TABLE dbo.InventoryMovements
(
    MovementID INT IDENTITY(1,1) NOT NULL,
    ProductID INT NOT NULL,
    MovementDateTime DATETIME2(0) NOT NULL CONSTRAINT DF_InventoryMovements_Date DEFAULT (SYSDATETIME()),
    MovementType NVARCHAR(20) NOT NULL,
    Quantity INT NOT NULL,
    Comment NVARCHAR(250) NULL,
    CONSTRAINT PK_InventoryMovements PRIMARY KEY (MovementID),
    CONSTRAINT FK_InventoryMovements_Products FOREIGN KEY (ProductID) REFERENCES dbo.Products(ProductID),
    CONSTRAINT CK_InventoryMovements_Type CHECK (MovementType IN (N'Поступление', N'Списание', N'Продажа')),
    CONSTRAINT CK_InventoryMovements_Quantity CHECK (Quantity > 0)
);
GO

/* 10. Аккаунты для входа в приложение.
   Логин уникален, пароль хранится в виде хеша SHA-256 (в шестнадцатеричном виде),
   после трёх неудачных попыток аккаунт блокируется. */
CREATE TABLE dbo.Accounts
(
    AccountID INT IDENTITY(1,1) NOT NULL,
    Login NVARCHAR(50) NOT NULL,
    PasswordHash CHAR(64) NOT NULL,
    Role NVARCHAR(20) NOT NULL CONSTRAINT DF_Accounts_Role DEFAULT (N'Пользователь'),
    FailedAttempts TINYINT NOT NULL CONSTRAINT DF_Accounts_FailedAttempts DEFAULT (0),
    IsBlocked BIT NOT NULL CONSTRAINT DF_Accounts_IsBlocked DEFAULT (0),
    LastLogin DATETIME2(0) NULL,
    CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Accounts_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Accounts PRIMARY KEY (AccountID),
    CONSTRAINT UQ_Accounts_Login UNIQUE (Login),
    CONSTRAINT CK_Accounts_Login CHECK (LEN(LTRIM(RTRIM(Login))) >= 3),
    CONSTRAINT CK_Accounts_Role CHECK (Role IN (N'Администратор', N'Пользователь')),
    CONSTRAINT CK_Accounts_FailedAttempts CHECK (FailedAttempts BETWEEN 0 AND 3)
);
GO

/* 11. Заметки - сущность для REST API */
CREATE TABLE dbo.Notes
(
    NoteID INT IDENTITY(1,1) NOT NULL,
    AccountID INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    Content NVARCHAR(1000) NOT NULL,
    IsPinned BIT NOT NULL CONSTRAINT DF_Notes_IsPinned DEFAULT (0),
    CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Notes_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt DATETIME2(0) NULL,
    CONSTRAINT PK_Notes PRIMARY KEY (NoteID),
    CONSTRAINT FK_Notes_Accounts FOREIGN KEY (AccountID) REFERENCES dbo.Accounts(AccountID),
    CONSTRAINT CK_Notes_Title CHECK (LEN(LTRIM(RTRIM(Title))) > 0),
    CONSTRAINT CK_Notes_Content CHECK (LEN(LTRIM(RTRIM(Content))) > 0)
);
GO

/* Представление для API: в нём сразу собраны название с логином и читаемые даты,
   как требуют задания "формула объединения строк" и "преобразование даты". */
CREATE VIEW dbo.vw_Notes
AS
SELECT
    n.NoteID,
    n.AccountID,
    a.Login,
    n.Title,
    n.Content,
    n.IsPinned,
    CONCAT(n.Title, N' (', a.Login, N')') AS TitleWithLogin,
    CONVERT(NVARCHAR(16), n.CreatedAt, 120) AS CreatedAtFormatted,
    CONVERT(NVARCHAR(16), n.UpdatedAt, 120) AS UpdatedAtFormatted,
    DATEDIFF(DAY, n.CreatedAt, SYSDATETIME()) AS DaysSinceCreated
FROM dbo.Notes AS n
INNER JOIN dbo.Accounts AS a ON a.AccountID = n.AccountID;
GO

/* Индексы для часто используемых внешних ключей и поиска записей */
CREATE INDEX IX_Appointments_ClientID ON dbo.Appointments(ClientID);
CREATE INDEX IX_Appointments_EmployeeID_Date ON dbo.Appointments(EmployeeID, AppointmentDateTime);
CREATE INDEX IX_AppointmentServices_ServiceID ON dbo.AppointmentServices(ServiceID);
CREATE INDEX IX_InventoryMovements_ProductID_Date ON dbo.InventoryMovements(ProductID, MovementDateTime);
CREATE INDEX IX_Payments_AppointmentID ON dbo.Payments(AppointmentID);
CREATE INDEX IX_Notes_AccountID ON dbo.Notes(AccountID);
GO

/* Демонстрационные данные: клиенты */
INSERT INTO dbo.Clients (FirstName, LastName, Phone, Email, BirthDate, RegistrationDate) VALUES
(N'Анна', N'Иванова', N'+7-900-111-22-01', N'anna.ivanova@example.com', '1995-04-12', '2025-01-10'),
(N'Мария', N'Петрова', N'+7-900-111-22-02', N'maria.petrova@example.com', '1998-09-23', '2025-01-15'),
(N'Екатерина', N'Смирнова', N'+7-900-111-22-03', N'ekaterina.s@example.com', '1992-02-05', '2025-02-01'),
(N'Ольга', N'Кузнецова', N'+7-900-111-22-04', N'olga.k@example.com', '2000-11-17', '2025-02-12'),
(N'Алина', N'Соколова', N'+7-900-111-22-05', N'alina.s@example.com', '1997-07-30', '2025-03-03'),
(N'Дарья', N'Попова', N'+7-900-111-22-06', N'darya.p@example.com', '1994-12-08', '2025-03-18'),
(N'Полина', N'Лебедева', N'+7-900-111-22-07', N'polina.l@example.com', '2001-06-14', '2025-04-02'),
(N'Виктория', N'Новикова', N'+7-900-111-22-08', N'vika.n@example.com', '1996-03-26', '2025-04-20');
GO

/* Демонстрационные данные: сотрудники */
INSERT INTO dbo.Employees (FirstName, LastName, Position, Phone, HireDate, Salary, IsActive) VALUES
(N'Елена', N'Морозова', N'Парикмахер-стилист', N'+7-901-222-33-01', '2022-03-15', 65000, 1),
(N'Ирина', N'Волкова', N'Мастер маникюра', N'+7-901-222-33-02', '2023-06-01', 58000, 1),
(N'Светлана', N'Орлова', N'Косметолог', N'+7-901-222-33-03', '2021-11-20', 72000, 1),
(N'Дмитрий', N'Федоров', N'Барбер', N'+7-901-222-33-04', '2024-01-10', 60000, 1),
(N'Наталья', N'Белова', N'Мастер по бровям', N'+7-901-222-33-05', '2024-05-05', 54000, 1);
GO

/* Демонстрационные данные: услуги */
INSERT INTO dbo.Services (ServiceName, Description, DurationMinutes, Price) VALUES
(N'Женская стрижка', N'Стрижка и укладка волос', 60, 1800),
(N'Окрашивание волос', N'Окрашивание в один тон', 120, 4500),
(N'Маникюр', N'Маникюр без покрытия', 60, 1200),
(N'Маникюр с гель-лаком', N'Маникюр и покрытие гель-лаком', 100, 2200),
(N'Чистка лица', N'Комплексная косметологическая чистка', 90, 3000),
(N'Уходовая маска', N'Питательная маска для лица', 30, 900),
(N'Мужская стрижка', N'Классическая мужская стрижка', 45, 1300),
(N'Коррекция бровей', N'Коррекция формы бровей', 30, 800);
GO

/* Какие услуги выполняют сотрудники */
INSERT INTO dbo.EmployeeServices (EmployeeID, ServiceID, ExperienceYears) VALUES
(1, 1, 8), (1, 2, 6),
(2, 3, 5), (2, 4, 4),
(3, 5, 7), (3, 6, 6),
(4, 7, 5),
(5, 8, 3), (5, 6, 2),
(1, 6, 2), (2, 8, 2), (4, 1, 1);
GO

/* Записи клиентов */
INSERT INTO dbo.Appointments (ClientID, EmployeeID, AppointmentDateTime, AppointmentStatus, Notes) VALUES
(1, 1, '2026-12-01T10:00:00', N'Завершена', N'Стрижка кончиков'),
(2, 2, '2026-12-01T11:30:00', N'Завершена', N'Нюдовое покрытие'),
(3, 3, '2026-12-02T12:00:00', N'Завершена', N'Чистка лица'),
(4, 4, '2026-12-02T14:00:00', N'Завершена', N'Классическая стрижка'),
(5, 5, '2026-12-03T10:30:00', N'Завершена', N'Коррекция формы'),
(6, 1, '2026-12-10T13:00:00', N'Запланирована', N'Окрашивание'),
(7, 2, '2026-12-10T15:00:00', N'Запланирована', N'Маникюр с покрытием'),
(8, 3, '2026-12-11T11:00:00', N'Запланирована', N'Уходовая процедура'),
(1, 4, '2026-12-04T16:00:00', N'Отменена', N'Клиент отменил запись'),
(2, 5, '2026-12-05T12:30:00', N'Неявка', N'Клиент не пришел');
GO

/* Услуги в каждой записи; цена фиксируется на момент записи */
INSERT INTO dbo.AppointmentServices (AppointmentID, ServiceID, Quantity, PriceAtBooking) VALUES
(1, 1, 1, 1800),
(2, 4, 1, 2200),
(3, 5, 1, 3000), (3, 6, 1, 900),
(4, 7, 1, 1300),
(5, 8, 1, 800),
(6, 2, 1, 4500),
(7, 4, 1, 2200),
(8, 6, 1, 900),
(9, 7, 1, 1300),
(10, 8, 1, 800);
GO

/* Оплаты по завершенным записям */
INSERT INTO dbo.Payments (AppointmentID, PaymentDateTime, Amount, PaymentMethod, PaymentStatus) VALUES
(1, '2026-12-01T11:00:00', 1800, N'Карта', N'Оплачено'),
(2, '2026-12-01T12:30:00', 2200, N'Наличные', N'Оплачено'),
(3, '2026-12-02T13:30:00', 3900, N'Карта', N'Оплачено'),
(4, '2026-12-02T14:50:00', 1300, N'Перевод', N'Оплачено'),
(5, '2026-12-03T11:15:00', 800, N'Наличные', N'Оплачено');
GO

/* Товары */
INSERT INTO dbo.Products (ProductName, Category, Unit, PurchasePrice, SalePrice) VALUES
(N'Шампунь профессиональный', N'Уход за волосами', N'шт.', 650, 950),
(N'Краска для волос', N'Окрашивание', N'тюбик', 420, 700),
(N'Гель-лак', N'Маникюр', N'флакон', 300, 550),
(N'База для ногтей', N'Маникюр', N'флакон', 280, 500),
(N'Маска для лица', N'Косметика', N'шт.', 500, 850),
(N'Одноразовые перчатки', N'Расходные материалы', N'упаковка', 350, 500),
(N'Средство для дезинфекции', N'Расходные материалы', N'бутылка', 400, 600),
(N'Масло для кутикулы', N'Маникюр', N'флакон', 180, 350);
GO

/* Движение товаров на складе */
INSERT INTO dbo.InventoryMovements (ProductID, MovementDateTime, MovementType, Quantity, Comment) VALUES
(1, '2026-11-20T09:00:00', N'Поступление', 20, N'Поставка шампуня'),
(1, '2026-12-01T12:00:00', N'Списание', 2, N'Использовано мастером'),
(2, '2026-11-21T10:00:00', N'Поступление', 15, N'Поставка краски'),
(2, '2026-12-03T10:00:00', N'Списание', 1, N'Использовано для окрашивания'),
(3, '2026-11-22T11:00:00', N'Поступление', 25, N'Поставка гель-лака'),
(3, '2026-12-01T12:00:00', N'Списание', 1, N'Использовано для маникюра'),
(5, '2026-11-25T09:30:00', N'Поступление', 10, N'Поставка масок'),
(6, '2026-11-25T09:30:00', N'Поступление', 30, N'Поставка перчаток'),
(7, '2026-11-25T09:30:00', N'Поступление', 12, N'Поставка дезинфицирующего средства'),
(8, '2026-11-26T10:00:00', N'Поступление', 18, N'Поставка масла для кутикулы');
GO

/* Демонстрационные данные: аккаунты.
   Пароли (хеш SHA-256 от UTF-8 строки):
     admin   / Admin#2026
     manager / Manager#2026
     master  / Master#2026   (заблокирован для демонстрации) */
INSERT INTO dbo.Accounts (Login, PasswordHash, Role, FailedAttempts, IsBlocked) VALUES
(N'admin',   'b5af2beb9b7fd5aa4eb21b61925bd3856793e54e0a39052fbcfaf5b477fd07f3', N'Администратор', 0, 0),
(N'manager', '1aeea183bbf487f4e78c25cdd9aee7767a0eb93eb72d1f32e5191082b056da24', N'Пользователь', 0, 0),
(N'master',  '3d53ed859bbc4d8db8f893b56b009d5d6098240b262af885b1f2bb2164f69e3b', N'Пользователь', 3, 1);
GO

/* Демонстрационные данные: заметки */
INSERT INTO dbo.Notes (AccountID, Title, Content, IsPinned, CreatedAt, UpdatedAt) VALUES
(1, N'Закупка расходников', N'Заказать шампунь и краску до 15 декабря.', 1, '2026-12-01T09:15:00', NULL),
(1, N'График на праздники', N'Составить график работы салона на новогодние праздники.', 1, '2026-12-02T10:40:00', '2026-12-03T12:05:00'),
(2, N'Постоянные клиенты', N'Напомнить о записи пяти постоянным клиентам.', 0, '2026-12-04T14:20:00', NULL),
(2, N'Обучение мастеров', N'Запланировать курс по окрашиванию для сотрудников.', 0, '2026-12-05T16:00:00', NULL),
(3, N'Инвентаризация', N'Проверить остатки на складе в конце месяца.', 0, '2026-12-06T11:30:00', '2026-12-07T09:00:00');
GO

/* Проверка: количество записей в каждой таблице */
SELECT N'Clients' AS TableName, COUNT(*) AS RecordsCount FROM dbo.Clients
UNION ALL SELECT N'Employees', COUNT(*) FROM dbo.Employees
UNION ALL SELECT N'Services', COUNT(*) FROM dbo.Services
UNION ALL SELECT N'EmployeeServices', COUNT(*) FROM dbo.EmployeeServices
UNION ALL SELECT N'Appointments', COUNT(*) FROM dbo.Appointments
UNION ALL SELECT N'AppointmentServices', COUNT(*) FROM dbo.AppointmentServices
UNION ALL SELECT N'Payments', COUNT(*) FROM dbo.Payments
UNION ALL SELECT N'Products', COUNT(*) FROM dbo.Products
UNION ALL SELECT N'InventoryMovements', COUNT(*) FROM dbo.InventoryMovements
UNION ALL SELECT N'Accounts', COUNT(*) FROM dbo.Accounts
UNION ALL SELECT N'Notes', COUNT(*) FROM dbo.Notes

GO

/* Пример 1. Список записей: клиент, сотрудник, дата и статус */
SELECT a.AppointmentID,
       CONCAT(c.FirstName, N' ', c.LastName) AS Client,
       CONCAT(e.FirstName, N' ', e.LastName) AS Employee,
       e.Position,
       a.AppointmentDateTime,
       a.AppointmentStatus
FROM dbo.Appointments AS a
INNER JOIN dbo.Clients AS c ON c.ClientID = a.ClientID
INNER JOIN dbo.Employees AS e ON e.EmployeeID = a.EmployeeID
ORDER BY a.AppointmentDateTime;
GO

/* Пример 2. Услуги в записях и стоимость */
SELECT a.AppointmentID,
       s.ServiceName,
       aps.Quantity,
       aps.PriceAtBooking,
       aps.Quantity * aps.PriceAtBooking AS LineTotal
FROM dbo.AppointmentServices AS aps
INNER JOIN dbo.Appointments AS a ON a.AppointmentID = aps.AppointmentID
INNER JOIN dbo.Services AS s ON s.ServiceID = aps.ServiceID
ORDER BY a.AppointmentID;
GO

/* Пример 3. Выручка по сотрудникам */
SELECT CONCAT(e.FirstName, N' ', e.LastName) AS Employee,
       SUM(p.Amount) AS TotalRevenue
FROM dbo.Payments AS p
INNER JOIN dbo.Appointments AS a ON a.AppointmentID = p.AppointmentID
INNER JOIN dbo.Employees AS e ON e.EmployeeID = a.EmployeeID
WHERE p.PaymentStatus = N'Оплачено'
GROUP BY e.EmployeeID, e.FirstName, e.LastName
ORDER BY TotalRevenue DESC;
GO

/* Пример 4. Остатки товаров: поступления минус списания и продажи */
SELECT pr.ProductID,
       pr.ProductName,
       COALESCE(SUM(CASE WHEN im.MovementType = N'Поступление' THEN im.Quantity
                         WHEN im.MovementType IN (N'Списание', N'Продажа') THEN -im.Quantity
                         ELSE 0 END), 0) AS CurrentStock
FROM dbo.Products AS pr
LEFT JOIN dbo.InventoryMovements AS im ON im.ProductID = pr.ProductID
GROUP BY pr.ProductID, pr.ProductName
ORDER BY pr.ProductName;
GO

/* Пример 5. Список первичных и внешних ключей базы */
SELECT t.name AS TableName,
       kc.name AS PrimaryKeyName,
       c.name AS PrimaryKeyColumn
FROM sys.key_constraints AS kc
INNER JOIN sys.tables AS t ON t.object_id = kc.parent_object_id
INNER JOIN sys.index_columns AS ic ON ic.object_id = t.object_id AND ic.index_id = kc.unique_index_id
INNER JOIN sys.columns AS c ON c.object_id = t.object_id AND c.column_id = ic.column_id
WHERE kc.type = 'PK'
ORDER BY t.name, ic.key_ordinal;
GO

SELECT fk.name AS ForeignKeyName,
       tp.name AS TableName,
       cp.name AS ForeignKeyColumn,
       tr.name AS ReferencedTable,
       cr.name AS ReferencedColumn
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fkc ON fkc.constraint_object_id = fk.object_id
INNER JOIN sys.tables AS tp ON tp.object_id = fkc.parent_object_id
INNER JOIN sys.columns AS cp ON cp.object_id = fkc.parent_object_id AND cp.column_id = fkc.parent_column_id
INNER JOIN sys.tables AS tr ON tr.object_id = fkc.referenced_object_id
INNER JOIN sys.columns AS cr ON cr.object_id = fkc.referenced_object_id AND cr.column_id = fkc.referenced_column_id
ORDER BY tp.name, fk.name;
GO

/* Пример 6. Аккаунты: логин, роль и состояние блокировки */
SELECT a.AccountID,
       a.Login,
       a.Role,
       a.FailedAttempts,
       CASE WHEN a.IsBlocked = 1 THEN N'Заблокирован' ELSE N'Активен' END AS AccountState,
       a.LastLogin
FROM dbo.Accounts AS a
ORDER BY a.Login;
GO

/* Пример 7. Заметки через представление: название с логином и читаемая дата */
SELECT n.NoteID,
       n.TitleWithLogin,
       n.CreatedAtFormatted,
       n.UpdatedAtFormatted,
       n.DaysSinceCreated
FROM dbo.vw_Notes AS n
ORDER BY n.NoteID;
GO

/* Пример 8. Пользователи и количество их заметок (LEFT JOIN + GROUP BY) */
SELECT a.Login,
       a.Role,
       COUNT(n.NoteID) AS NotesCount,
       MAX(n.CreatedAt) AS LastNoteDate
FROM dbo.Accounts AS a
LEFT JOIN dbo.Notes AS n ON n.AccountID = a.AccountID
GROUP BY a.Login, a.Role
ORDER BY NotesCount DESC, a.Login;
GO
