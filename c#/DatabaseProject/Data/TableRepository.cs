using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DatabaseProject.Data
{
    internal static class TableRepository
    {
        internal static void Save(TableDescriptor descriptor, DataTable table,
            out int inserted, out int updated, out int deleted)
        {
            inserted = 0;
            updated = 0;
            deleted = 0;

            using (SqlConnection connection = Db.OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    foreach (DataRow row in table.Rows)
                    {
                        switch (row.RowState)
                        {
                            case DataRowState.Deleted:
                                Execute(connection, transaction, descriptor.DeleteSql,
                                    BuildParameters(descriptor.KeyColumns, row, DataRowVersion.Original, true));
                                deleted++;
                                break;

                            case DataRowState.Added:
                                Execute(connection, transaction, descriptor.InsertSql,
                                    BuildParameters(descriptor.InsertColumns, row, DataRowVersion.Current, false));
                                inserted++;
                                break;

                            case DataRowState.Modified:
                                List<SqlParameter> parameters =
                                    BuildParameters(descriptor.ValueColumns, row, DataRowVersion.Current, false);
                                parameters.AddRange(
                                    BuildParameters(descriptor.KeyColumns, row, DataRowVersion.Current, false));
                                parameters.AddRange(
                                    BuildParameters(descriptor.KeyColumns, row, DataRowVersion.Original, true));
                                Execute(connection, transaction, descriptor.UpdateSql, parameters);
                                updated++;
                                break;
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            table.AcceptChanges();
        }

        internal static string Validate(TableDescriptor descriptor, DataTable table)
        {
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState != DataRowState.Added && row.RowState != DataRowState.Modified)
                {
                    continue;
                }

                foreach (TableColumn column in descriptor.Columns)
                {
                    if (column.IsIdentity || column.IsNullable)
                    {
                        continue;
                    }

                    object value = row[column.Name, DataRowVersion.Current];
                    if (value == null || value == DBNull.Value
                        || (value is string && string.IsNullOrWhiteSpace((string)value)))
                    {
                        return "Заполните поле: " + column.Header + ".";
                    }
                }
            }

            return null;
        }

        private static int Execute(SqlConnection connection, SqlTransaction transaction,
            string sql, List<SqlParameter> parameters)
        {
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddRange(parameters.ToArray());
                return command.ExecuteNonQuery();
            }
        }

        private static List<SqlParameter> BuildParameters(List<TableColumn> columns, DataRow row,
            DataRowVersion version, bool forKey)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();
            foreach (TableColumn column in columns)
            {
                object value = row[column.Name, version];
                string name = forKey ? "@key_" + column.Name : "@" + column.Name;
                parameters.Add(new SqlParameter(name, value ?? DBNull.Value));
            }

            return parameters;
        }
    }
}
