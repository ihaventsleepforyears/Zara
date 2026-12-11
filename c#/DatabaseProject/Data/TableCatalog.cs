namespace DatabaseProject.Data
{
    internal static class TableCatalog
    {
        private const string DateFormat = "dd.MM.yyyy";

        private const string DateTimeFormat = "dd.MM.yyyy HH:mm";

        internal static TableDescriptor Clients
        {
            get
            {
                return new TableDescriptor(
                    "Clients",
                    "Клиенты",
                    new TableColumn("ClientID", "Код", isKey: true, isIdentity: true),
                    new TableColumn("FirstName", "Имя", isNullable: false),
                    new TableColumn("LastName", "Фамилия", isNullable: false),
                    new TableColumn("Phone", "Телефон", isNullable: false),
                    new TableColumn("Email", "Email"),
                    new TableColumn("BirthDate", "Дата рождения", kind: ColumnKind.Date, format: DateFormat),
                    new TableColumn("RegistrationDate", "Дата регистрации", isNullable: false,
                        kind: ColumnKind.Date, format: DateFormat));
            }
        }

        internal static TableDescriptor Employees
        {
            get
            {
                return new TableDescriptor(
                    "Employees",
                    "Сотрудники",
                    new TableColumn("EmployeeID", "Код", isKey: true, isIdentity: true),
                    new TableColumn("FirstName", "Имя", isNullable: false),
                    new TableColumn("LastName", "Фамилия", isNullable: false),
                    new TableColumn("Position", "Должность", isNullable: false),
                    new TableColumn("Phone", "Телефон", isNullable: false),
                    new TableColumn("HireDate", "Дата приёма", isNullable: false,
                        kind: ColumnKind.Date, format: DateFormat),
                    new TableColumn("Salary", "Оклад", isNullable: false, kind: ColumnKind.Number,
                        format: "N2"),
                    new TableColumn("IsActive", "Работает", isNullable: false, kind: ColumnKind.Bool));
            }
        }

        internal static TableDescriptor Services
        {
            get
            {
                return new TableDescriptor(
                    "Services",
                    "Услуги",
                    new TableColumn("ServiceID", "Код", isKey: true, isIdentity: true),
                    new TableColumn("ServiceName", "Название", isNullable: false),
                    new TableColumn("Description", "Описание"),
                    new TableColumn("DurationMinutes", "Длительность, мин", isNullable: false,
                        kind: ColumnKind.Number),
                    new TableColumn("Price", "Цена", isNullable: false, kind: ColumnKind.Number,
                        format: "N2"));
            }
        }

        internal static TableDescriptor EmployeeServices
        {
            get
            {
                return new TableDescriptor(
                    "EmployeeServices",
                    "Навыки сотрудников",
                    new TableColumn("EmployeeID", "Сотрудник", isKey: true, isNullable: false,
                        kind: ColumnKind.Lookup,
                        lookup: new LookupSource(
                            "SELECT EmployeeID, LastName + N' ' + FirstName AS Display " +
                            "FROM dbo.Employees ORDER BY LastName",
                            "EmployeeID",
                            "Display")),
                    new TableColumn("ServiceID", "Услуга", isKey: true, isNullable: false,
                        kind: ColumnKind.Lookup,
                        lookup: new LookupSource(
                            "SELECT ServiceID, ServiceName AS Display FROM dbo.Services ORDER BY ServiceName",
                            "ServiceID",
                            "Display")),
                    new TableColumn("ExperienceYears", "Стаж, лет", isNullable: false,
                        kind: ColumnKind.Number));
            }
        }

        internal static TableDescriptor Appointments
        {
            get
            {
                return new TableDescriptor(
                    "Appointments",
                    "Записи клиентов",
                    new TableColumn("AppointmentID", "Код", isKey: true, isIdentity: true),
                    new TableColumn("ClientID", "Клиент", isNullable: false, kind: ColumnKind.Lookup,
                        lookup: new LookupSource(
                            "SELECT ClientID, LastName + N' ' + FirstName AS Display " +
                            "FROM dbo.Clients ORDER BY LastName",
                            "ClientID",
                            "Display")),
                    new TableColumn("EmployeeID", "Сотрудник", isNullable: false, kind: ColumnKind.Lookup,
                        lookup: new LookupSource(
                            "SELECT EmployeeID, LastName + N' ' + FirstName AS Display " +
                            "FROM dbo.Employees ORDER BY LastName",
                            "EmployeeID",
                            "Display")),
                    new TableColumn("AppointmentDateTime", "Дата и время", isNullable: false,
                        kind: ColumnKind.DateTime, format: DateTimeFormat),
                    new TableColumn("AppointmentStatus", "Статус", isNullable: false,
                        kind: ColumnKind.Choice,
                        choices: new[] { "Запланирована", "Завершена", "Отменена", "Неявка" }),
                    new TableColumn("Notes", "Примечание"));
            }
        }

        internal static TableDescriptor AppointmentServices
        {
            get
            {
                return new TableDescriptor(
                    "AppointmentServices",
                    "Услуги в записях",
                    new TableColumn("AppointmentID", "Запись", isKey: true, isNullable: false,
                        kind: ColumnKind.Lookup,
                        lookup: new LookupSource(
                            "SELECT a.AppointmentID, " +
                            "CONVERT(NVARCHAR(10), a.AppointmentDateTime, 104) + N' — ' + " +
                            "c.LastName + N' ' + c.FirstName AS Display " +
                            "FROM dbo.Appointments AS a " +
                            "INNER JOIN dbo.Clients AS c ON c.ClientID = a.ClientID " +
                            "ORDER BY a.AppointmentDateTime",
                            "AppointmentID",
                            "Display")),
                    new TableColumn("ServiceID", "Услуга", isKey: true, isNullable: false,
                        kind: ColumnKind.Lookup,
                        lookup: new LookupSource(
                            "SELECT ServiceID, ServiceName AS Display FROM dbo.Services ORDER BY ServiceName",
                            "ServiceID",
                            "Display")),
                    new TableColumn("Quantity", "Количество", isNullable: false, kind: ColumnKind.Number),
                    new TableColumn("PriceAtBooking", "Цена на момент записи", isNullable: false,
                        kind: ColumnKind.Number, format: "N2"));
            }
        }

        internal static TableDescriptor Payments
        {
            get
            {
                return new TableDescriptor(
                    "Payments",
                    "Оплаты",
                    new TableColumn("PaymentID", "Код", isKey: true, isIdentity: true),
                    new TableColumn("AppointmentID", "Запись", isNullable: false, kind: ColumnKind.Lookup,
                        lookup: new LookupSource(
                            "SELECT a.AppointmentID, " +
                            "CONVERT(NVARCHAR(10), a.AppointmentDateTime, 104) + N' — ' + " +
                            "c.LastName + N' ' + c.FirstName AS Display " +
                            "FROM dbo.Appointments AS a " +
                            "INNER JOIN dbo.Clients AS c ON c.ClientID = a.ClientID " +
                            "ORDER BY a.AppointmentDateTime",
                            "AppointmentID",
                            "Display")),
                    new TableColumn("PaymentDateTime", "Дата оплаты", isNullable: false,
                        kind: ColumnKind.DateTime, format: DateTimeFormat),
                    new TableColumn("Amount", "Сумма", isNullable: false, kind: ColumnKind.Number,
                        format: "N2"),
                    new TableColumn("PaymentMethod", "Способ", isNullable: false, kind: ColumnKind.Choice,
                        choices: new[] { "Наличные", "Карта", "Перевод" }),
                    new TableColumn("PaymentStatus", "Статус", isNullable: false, kind: ColumnKind.Choice,
                        choices: new[] { "Оплачено", "Ожидает", "Возврат" }));
            }
        }

        internal static TableDescriptor Products
        {
            get
            {
                return new TableDescriptor(
                    "Products",
                    "Товары",
                    new TableColumn("ProductID", "Код", isKey: true, isIdentity: true),
                    new TableColumn("ProductName", "Название", isNullable: false),
                    new TableColumn("Category", "Категория", isNullable: false),
                    new TableColumn("Unit", "Единица", isNullable: false),
                    new TableColumn("PurchasePrice", "Цена закупки", isNullable: false,
                        kind: ColumnKind.Number, format: "N2"),
                    new TableColumn("SalePrice", "Цена продажи", isNullable: false,
                        kind: ColumnKind.Number, format: "N2"));
            }
        }

        internal static TableDescriptor InventoryMovements
        {
            get
            {
                return new TableDescriptor(
                    "InventoryMovements",
                    "Движение товаров",
                    new TableColumn("MovementID", "Код", isKey: true, isIdentity: true),
                    new TableColumn("ProductID", "Товар", isNullable: false, kind: ColumnKind.Lookup,
                        lookup: new LookupSource(
                            "SELECT ProductID, ProductName AS Display FROM dbo.Products ORDER BY ProductName",
                            "ProductID",
                            "Display")),
                    new TableColumn("MovementDateTime", "Дата и время", isNullable: false,
                        kind: ColumnKind.DateTime, format: DateTimeFormat),
                    new TableColumn("MovementType", "Тип", isNullable: false, kind: ColumnKind.Choice,
                        choices: new[] { "Поступление", "Списание", "Продажа" }),
                    new TableColumn("Quantity", "Количество", isNullable: false, kind: ColumnKind.Number),
                    new TableColumn("Comment", "Комментарий"));
            }
        }
    }
}
