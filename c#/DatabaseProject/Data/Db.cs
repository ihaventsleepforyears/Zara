using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DatabaseProject.Data
{
    internal static class Db
    {
        internal static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["BeautySalonDB"];
                if (settings == null)
                {
                    throw new InvalidOperationException(
                        "В App.config не найдена строка подключения с именем BeautySalonDB.");
                }

                return settings.ConnectionString;
            }
        }

        internal static SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        internal static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    DataTable result = new DataTable();
                    adapter.Fill(result);
                    return result;
                }
            }
        }

        internal static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }

                return command.ExecuteNonQuery();
            }
        }

        internal static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }

                return command.ExecuteScalar();
            }
        }

        internal static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        internal static string DescribeError(Exception ex)
        {
            SqlException sqlException = ex as SqlException;
            if (sqlException == null)
            {
                return ex.Message;
            }

            if (sqlException.Number == -2 || sqlException.Number == 53 || sqlException.Number == 4060)
            {
                return "Нет подключения к базе данных. Проверьте строку подключения в App.config.";
            }

            if (sqlException.Number == 2627 || sqlException.Number == 2601)
            {
                return "Такая запись уже есть.";
            }

            if (sqlException.Number == 547)
            {
                return "Запись связана с другими таблицами.";
            }

            return sqlException.Message;
        }
    }
}
