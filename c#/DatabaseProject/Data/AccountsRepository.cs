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
                // A transaction prevents concurrent login attempts from overwriting each other's counters.
                using (SqlConnection connection = Db.OpenConnection())
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    using (SqlCommand command = new SqlCommand(
                        "SELECT AccountID, PasswordHash, Role, FailedAttempts, IsBlocked " +
                        "FROM dbo.Accounts WITH (UPDLOCK, ROWLOCK) WHERE Login = @login",
                        connection, transaction))
                    {
                        command.Parameters.AddWithValue("@login", login);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                result.Status = LoginStatus.InvalidCredentials;
                                result.Message = "Неверный логин или пароль.";
                                reader.Close();
                                transaction.Commit();
                                return result;
                            }

                            int accountId = Convert.ToInt32(reader["AccountID"]);
                            int attempts = Convert.ToInt32(reader["FailedAttempts"]);
                            bool isBlocked = Convert.ToBoolean(reader["IsBlocked"]);
                            string passwordHash = Convert.ToString(reader["PasswordHash"]);
                            string role = Convert.ToString(reader["Role"]);
                            reader.Close();

                            if (isBlocked || attempts >= MaxAttempts)
                            {
                                if (!isBlocked)
                                {
                                    using (SqlCommand blockCommand = new SqlCommand(
                                        "UPDATE dbo.Accounts SET FailedAttempts = @attempts, IsBlocked = 1 " +
                                        "WHERE AccountID = @id", connection, transaction))
                                    {
                                        blockCommand.Parameters.AddWithValue("@attempts", MaxAttempts);
                                        blockCommand.Parameters.AddWithValue("@id", accountId);
                                        blockCommand.ExecuteNonQuery();
                                    }
                                }

                                transaction.Commit();
                                result.Status = LoginStatus.Blocked;
                                result.Message = "Аккаунт заблокирован.";
                                return result;
                            }

                            if (!PasswordHasher.Verify(password, passwordHash))
                            {
                                attempts = Math.Min(attempts + 1, MaxAttempts);
                                bool block = attempts >= MaxAttempts;

                                using (SqlCommand updateCommand = new SqlCommand(
                                    "UPDATE dbo.Accounts SET FailedAttempts = @attempts, IsBlocked = @blocked " +
                                    "WHERE AccountID = @id", connection, transaction))
                                {
                                    updateCommand.Parameters.AddWithValue("@attempts", attempts);
                                    updateCommand.Parameters.AddWithValue("@blocked", block);
                                    updateCommand.Parameters.AddWithValue("@id", accountId);
                                    updateCommand.ExecuteNonQuery();
                                }

                                transaction.Commit();
                                result.Status = block ? LoginStatus.BlockedAfterLastAttempt
                                                      : LoginStatus.InvalidCredentials;
                                result.Message = block ? "Неверный пароль. Аккаунт заблокирован."
                                                       : "Неверный логин или пароль. Осталось попыток: " +
                                                         (MaxAttempts - attempts) + ".";
                                return result;
                            }

                            using (SqlCommand successCommand = new SqlCommand(
                                "UPDATE dbo.Accounts SET FailedAttempts = 0, LastLogin = SYSDATETIME() " +
                                "WHERE AccountID = @id", connection, transaction))
                            {
                                successCommand.Parameters.AddWithValue("@id", accountId);
                                successCommand.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            result.Status = LoginStatus.Success;
                            result.Message = "Вход выполнен.";
                            result.AccountId = accountId;
                            result.Login = login;
                            result.Role = role;
                            return result;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Status = LoginStatus.Error;
                result.Message = Db.DescribeError(ex);
                return result;
            }
        }

        internal static LoginResult RegisterCaptchaFailure(string login)
        {
            try
            {
                DataTable rows = Db.Query(
                    "UPDATE dbo.Accounts SET FailedAttempts = CASE WHEN FailedAttempts < 3 THEN FailedAttempts + 1 ELSE 3 END, " +
                    "IsBlocked = CASE WHEN FailedAttempts >= 2 THEN 1 ELSE IsBlocked END " +
                    "OUTPUT inserted.FailedAttempts, inserted.IsBlocked WHERE Login = @login",
                    Db.Param("@login", (login ?? string.Empty).Trim()));

                if (rows.Rows.Count == 0)
                    return new LoginResult { Status = LoginStatus.InvalidCredentials, Message = "Неверная капча или логин." };

                int attempts = Convert.ToInt32(rows.Rows[0]["FailedAttempts"]);
                bool blocked = Convert.ToBoolean(rows.Rows[0]["IsBlocked"]);
                return new LoginResult
                {
                    Status = blocked ? LoginStatus.Blocked : LoginStatus.InvalidCredentials,
                    Message = blocked ? "Аккаунт заблокирован." : "Неверная капча. Осталось попыток: " + (MaxAttempts - attempts) + "."
                };
            }
            catch (Exception ex)
            {
                return new LoginResult { Status = LoginStatus.Error, Message = Db.DescribeError(ex) };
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
