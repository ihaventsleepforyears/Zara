using System;
using System.Data;
using System.Data.SqlClient;

namespace DatabaseProject.Data
{
    internal enum LoginStatus
    {
        Success,
        InvalidCredentials,
        Blocked,
        BlockedAfterLastAttempt,
        AccountExists,
        Error
    }

    internal sealed class LoginResult
    {
        internal LoginStatus Status { get; set; }

        internal string Message { get; set; }

        internal int AccountId { get; set; }

        internal string Login { get; set; }

        internal string Role { get; set; }
    }

    internal static class AccountsRepository
    {
        private const int MaxAttempts = 3;

        internal static LoginResult Authenticate(string login, string password)
        {
            LoginResult result = new LoginResult();
            login = (login ?? string.Empty).Trim();

            if (login.Length == 0 || string.IsNullOrEmpty(password))
            {
                result.Status = LoginStatus.InvalidCredentials;
                result.Message = "Введите логин и пароль.";
                return result;
            }

            try
            {
                DataTable table = Db.Query(
                    "SELECT AccountID, Login, PasswordHash, Role, FailedAttempts, IsBlocked " +
                    "FROM dbo.Accounts WHERE Login = @login",
                    Db.Param("@login", login));

                if (table.Rows.Count == 0)
                {
                    result.Status = LoginStatus.InvalidCredentials;
                    result.Message = "Неверный логин или пароль.";
                    return result;
                }

                DataRow row = table.Rows[0];
                int accountId = Convert.ToInt32(row["AccountID"]);
                int failedAttempts = Convert.ToInt32(row["FailedAttempts"]);

                if (Convert.ToBoolean(row["IsBlocked"]))
                {
                    result.Status = LoginStatus.Blocked;
                    result.Message = "Аккаунт заблокирован.";
                    return result;
                }

                if (!PasswordHasher.Verify(password, Convert.ToString(row["PasswordHash"])))
                {
                    failedAttempts = Math.Min(failedAttempts + 1, MaxAttempts);
                    bool block = failedAttempts >= MaxAttempts;

                    Db.Execute(
                        "UPDATE dbo.Accounts SET FailedAttempts = @attempts, IsBlocked = @blocked " +
                        "WHERE AccountID = @id",
                        Db.Param("@attempts", failedAttempts),
                        Db.Param("@blocked", block),
                        Db.Param("@id", accountId));

                    if (block)
                    {
                        result.Status = LoginStatus.BlockedAfterLastAttempt;
                        result.Message = "Неверный пароль. Аккаунт заблокирован.";
                        return result;
                    }

                    result.Status = LoginStatus.InvalidCredentials;
                    result.Message = "Неверный логин или пароль. Осталось попыток: "
                                     + (MaxAttempts - failedAttempts) + ".";
                    return result;
                }

                Db.Execute(
                    "UPDATE dbo.Accounts SET FailedAttempts = 0, LastLogin = SYSDATETIME() " +
                    "WHERE AccountID = @id",
                    Db.Param("@id", accountId));

                result.Status = LoginStatus.Success;
                result.Message = "Вход выполнен.";
                result.AccountId = accountId;
                result.Login = login;
                result.Role = Convert.ToString(row["Role"]);
                return result;
            }
            catch (Exception ex)
            {
                result.Status = LoginStatus.Error;
                result.Message = Db.DescribeError(ex);
                return result;
            }
        }

        internal static bool LoginExists(string login)
        {
            object count = Db.Scalar(
                "SELECT COUNT(*) FROM dbo.Accounts WHERE Login = @login",
                Db.Param("@login", (login ?? string.Empty).Trim()));
            return Convert.ToInt32(count) > 0;
        }

        internal static LoginResult Create(string login, string password, string role)
        {
            LoginResult result = new LoginResult();
            if (Session.AccountId <= 0 || Session.Role != "Администратор")
            {
                result.Status = LoginStatus.Error;
                result.Message = "Только администратор может добавлять пользователей.";
                return result;
            }

            login = (login ?? string.Empty).Trim();

            if (login.Length < 3)
            {
                result.Status = LoginStatus.Error;
                result.Message = "Логин должен быть не короче 3 символов.";
                return result;
            }

            if (password == null || password.Length < 6)
            {
                result.Status = LoginStatus.Error;
                result.Message = "Пароль должен быть не короче 6 символов.";
                return result;
            }

            try
            {
                if (LoginExists(login))
                {
                    result.Status = LoginStatus.AccountExists;
                    result.Message = "Пользователь с таким логином уже существует.";
                    return result;
                }

                Db.Execute(
                    "INSERT INTO dbo.Accounts (Login, PasswordHash, Role) VALUES (@login, @hash, @role)",
                    Db.Param("@login", login),
                    Db.Param("@hash", PasswordHasher.ComputeHash(password)),
                    Db.Param("@role", role));

                result.Status = LoginStatus.Success;
                result.Message = "Аккаунт добавлен.";
                return result;
            }
            catch (Exception ex)
            {
                result.Status = LoginStatus.Error;
                result.Message = Db.DescribeError(ex);
                return result;
            }
        }

        internal static void SetBlocked(int accountId, bool blocked)
        {
            if (Session.AccountId <= 0 || Session.Role != "Администратор")
                throw new UnauthorizedAccessException("Требуются права администратора.");
            Db.Execute(
                "UPDATE dbo.Accounts SET IsBlocked = @blocked, FailedAttempts = @attempts " +
                "WHERE AccountID = @id",
                Db.Param("@blocked", blocked),
                Db.Param("@attempts", blocked ? MaxAttempts : 0),
                Db.Param("@id", accountId));
        }

        internal static DataTable GetAll()
        {
            if (Session.AccountId <= 0 || Session.Role != "Администратор")
                throw new UnauthorizedAccessException("Требуются права администратора.");
            return Db.Query(
                "SELECT AccountID, Login, Role, FailedAttempts, IsBlocked, LastLogin, CreatedAt " +
                "FROM dbo.Accounts ORDER BY Login");
        }
    }
}
