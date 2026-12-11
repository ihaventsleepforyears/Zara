using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DatabaseProject.Data;

namespace DatabaseProject.Forms
{
    internal partial class TableForm : Form
    {
        private readonly TableDescriptor _descriptor;
        private DataTable _table;

        public TableForm()
            : this(TableCatalog.Clients)
        {
        }

        internal TableForm(TableDescriptor descriptor)
        {
            _descriptor = descriptor;
            InitializeComponent();

            Text = descriptor.Title;
            BuildColumns();
            LoadData();

            btnAdd.Click += btnAdd_Click;
            btnSave.Click += btnSave_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnSearch.Click += btnSearch_Click;
            txtSearch.KeyDown += txtSearch_KeyDown;
            dataGridViewMain.DataError += dataGridViewMain_DataError;
        }

        private void BuildColumns()
        {
            dataGridViewMain.AutoGenerateColumns = false;
            dataGridViewMain.Columns.Clear();

            foreach (TableColumn column in _descriptor.Columns)
            {
                DataGridViewColumn gridColumn;

                if (column.Kind == ColumnKind.Lookup)
                {
                    DataGridViewComboBoxColumn combo = new DataGridViewComboBoxColumn();
                    combo.DataSource = Db.Query(column.Lookup.Sql);
                    combo.ValueMember = column.Lookup.ValueMember;
                    combo.DisplayMember = column.Lookup.DisplayMember;
                    gridColumn = combo;
                }
                else if (column.Kind == ColumnKind.Choice)
                {
                    DataGridViewComboBoxColumn combo = new DataGridViewComboBoxColumn();
                    combo.Items.AddRange(column.Choices);
                    gridColumn = combo;
                }
                else if (column.Kind == ColumnKind.Bool)
                {
                    gridColumn = new DataGridViewCheckBoxColumn();
                }
                else
                {
                    gridColumn = new DataGridViewTextBoxColumn();
                }

                gridColumn.Name = column.Name;
                gridColumn.DataPropertyName = column.Name;
                gridColumn.HeaderText = column.Header;
                gridColumn.ReadOnly = column.IsIdentity;

                if (column.Format != null)
                {
                    gridColumn.DefaultCellStyle.Format = column.Format;
                }

                dataGridViewMain.Columns.Add(gridColumn);
            }
        }

        private void LoadData()
        {
            _table = Db.Query(_descriptor.SelectSql);
            dataGridViewMain.DataSource = _table;
            lblStatus.Text = "Записей: " + _table.Rows.Count;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _table.Rows.Add(_table.NewRow());

            int lastRow = dataGridViewMain.Rows.Count - 1;
            if (lastRow >= 0)
            {
                dataGridViewMain.CurrentCell = dataGridViewMain.Rows[lastRow].Cells[0];
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewMain.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись.");
                return;
            }

            DataRowView rowView = dataGridViewMain.CurrentRow.DataBoundItem as DataRowView;
            if (rowView != null)
            {
                rowView.Row.Delete();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            dataGridViewMain.EndEdit();

            string error = TableRepository.Validate(_descriptor, _table);
            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            try
            {
                int inserted;
                int updated;
                int deleted;
                TableRepository.Save(_descriptor, _table, out inserted, out updated, out deleted);

                LoadData();
                MessageBox.Show("Сохранено.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(Db.DescribeError(ex));
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string value = txtSearch.Text.Trim();

            if (value.Length == 0)
            {
                _table.DefaultView.RowFilter = "";
                lblStatus.Text = "Записей: " + _table.Rows.Count;
                return;
            }

            string escaped = value.Replace("'", "''");
            StringBuilder filter = new StringBuilder();

            foreach (TableColumn column in _descriptor.Columns)
            {
                if (column.Kind != ColumnKind.Text)
                {
                    continue;
                }

                if (filter.Length > 0)
                {
                    filter.Append(" OR ");
                }

                filter.Append("CONVERT([").Append(column.Name)
                      .Append("], 'System.String') LIKE '%").Append(escaped).Append("%'");
            }

            if (filter.Length == 0)
            {
                MessageBox.Show("В этой таблице нечего искать.");
                return;
            }

            _table.DefaultView.RowFilter = filter.ToString();
            lblStatus.Text = "Найдено: " + _table.DefaultView.Count;
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void dataGridViewMain_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }
    }
}
