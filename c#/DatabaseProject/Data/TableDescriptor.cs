using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DatabaseProject.Data
{
    internal enum ColumnKind
    {
        Text,
        Number,
        Date,
        DateTime,
        Bool,
        Lookup,
        Choice
    }

    internal sealed class LookupSource
    {
        internal LookupSource(string sql, string valueMember, string displayMember)
        {
            Sql = sql;
            ValueMember = valueMember;
            DisplayMember = displayMember;
        }

        internal string Sql { get; private set; }

        internal string ValueMember { get; private set; }

        internal string DisplayMember { get; private set; }
    }

    internal sealed class TableColumn
    {
        internal TableColumn(
            string name,
            string header,
            bool isKey = false,
            bool isIdentity = false,
            bool isNullable = true,
            ColumnKind kind = ColumnKind.Text,
            string format = null,
            string[] choices = null,
            LookupSource lookup = null)
        {
            Name = name;
            Header = header;
            IsKey = isKey;
            IsIdentity = isIdentity;
            IsNullable = isNullable;
            Kind = kind;
            Format = format;
            Choices = choices;
            Lookup = lookup;
        }

        internal string Name { get; private set; }

        internal string Header { get; private set; }

        internal bool IsKey { get; private set; }

        internal bool IsIdentity { get; private set; }

        internal bool IsNullable { get; private set; }

        internal ColumnKind Kind { get; private set; }

        internal string Format { get; private set; }

        internal string[] Choices { get; private set; }

        internal LookupSource Lookup { get; private set; }
    }

    internal sealed class TableDescriptor
    {
        internal TableDescriptor(string table, string title, params TableColumn[] columns)
        {
            Table = table;
            Title = title;
            Columns = new List<TableColumn>(columns);
        }

        internal string Table { get; private set; }

        internal string Title { get; private set; }

        internal List<TableColumn> Columns { get; private set; }

        internal List<TableColumn> KeyColumns
        {
            get { return Columns.Where(c => c.IsKey).ToList(); }
        }

        internal List<TableColumn> ValueColumns
        {
            get { return Columns.Where(c => !c.IsKey && !c.IsIdentity).ToList(); }
        }

        internal List<TableColumn> InsertColumns
        {
            get { return Columns.Where(c => !c.IsIdentity).ToList(); }
        }

        internal string SelectSql
        {
            get
            {
                return "SELECT " + string.Join(", ", Columns.Select(c => c.Name).ToArray())
                       + " FROM dbo." + Table;
            }
        }

        internal string InsertSql
        {
            get
            {
                List<TableColumn> columns = InsertColumns;
                StringBuilder names = new StringBuilder();
                StringBuilder values = new StringBuilder();
                for (int i = 0; i < columns.Count; i++)
                {
                    if (i > 0)
                    {
                        names.Append(", ");
                        values.Append(", ");
                    }

                    names.Append(columns[i].Name);
                    values.Append("@").Append(columns[i].Name);
                }

                return "INSERT INTO dbo." + Table + " (" + names + ") VALUES (" + values + ")";
            }
        }

        internal string UpdateSql
        {
            get
            {
                List<TableColumn> values = Columns.Where(c => !c.IsIdentity).ToList();
                StringBuilder set = new StringBuilder();
                for (int i = 0; i < values.Count; i++)
                {
                    if (i > 0)
                    {
                        set.Append(", ");
                    }

                    set.Append(values[i].Name).Append(" = @").Append(values[i].Name);
                }

                return "UPDATE dbo." + Table + " SET " + set + " WHERE " + KeyFilter();
            }
        }

        internal string DeleteSql
        {
            get { return "DELETE FROM dbo." + Table + " WHERE " + KeyFilter(); }
        }

        private string KeyFilter()
        {
            return string.Join(" AND ", KeyColumns.Select(c => c.Name + " = @key_" + c.Name).ToArray());
        }
    }
}
