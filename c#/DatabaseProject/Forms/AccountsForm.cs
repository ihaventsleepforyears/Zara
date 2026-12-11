using System;
using System.Data;
using System.Windows.Forms;
using DatabaseProject.Data;

namespace DatabaseProject.Forms
{
    internal partial class AccountsForm : Form
    {
        private DataTable _accounts;

        public AccountsForm()
        {
            InitializeComponent();

            cmbRole.SelectedIndex = 1;

            BuildColumns();
            LoadAccounts();

            btnRefresh.Click += btnRefresh_Click;
            btnAdd.Click += btnAdd_Click;
            btnBlock.Click += btnBlock_Click;
        }

        private void BuildColumns()
        {
            dataGridViewAccounts.AutoGenerateColumns = false;
            dataGridViewAccounts.Columns.Clear();

            AddColumn("AccountID", "Код", 50);
            AddColumn("Login", "Логин", 120);
            AddColumn("Role", "Роль", 120);
            AddColumn("FailedAttempts", "Попыток", 70);
            AddColumn("IsBlocked", "Заблокирован", 90);
            AddColumn("LastLogin", "Последний вход", 130, "dd.MM.yyyy HH:mm");
            AddColumn("CreatedAt", "Создан", 130, "dd.MM.yyyy HH:mm");
        }

        private void AddColumn(string name, string header, int width, string format = null)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.DataPropertyName = name;
            column.HeaderText = header;
            column.Width = width;
            column.FillWeight = width;
            column.ReadOnly = true;

            if (format != null)
            {
                column.DefaultCellStyle.Format = format;
            }

            dataGridViewAccounts.Columns.Add(column);
        }

        private void LoadAccounts()
        {
            _accounts = AccountsRepository.GetAll();
            dataGridViewAccounts.DataSource = _accounts;
            lblStatus.Text = "Записей: " + _accounts.Rows.Count;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAccounts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            LoginResult result = AccountsRepository.Create(
                txtLogin.Text, txtPassword.Text, Convert.ToString(cmbRole.SelectedItem));

            MessageBox.Show(result.Message);

            if (result.Status == LoginStatus.Success)
            {
                txtLogin.Clear();
                txtPassword.Clear();
                LoadAccounts();
            }
        }

        private void btnBlock_Click(object sender, EventArgs e)
        {
            if (dataGridViewAccounts.CurrentRow == null)
            {
                MessageBox.Show("Выберите аккаунт.");
                return;
            }

            DataRowView rowView = dataGridViewAccounts.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
            {
                return;
            }

            int accountId = Convert.ToInt32(rowView["AccountID"]);
            bool blocked = Convert.ToBoolean(rowView["IsBlocked"]);

            if (accountId == Session.AccountId)
            {
                MessageBox.Show("Нельзя заблокировать самого себя.");
                return;
            }

            if (MessageBox.Show("Изменить блокировку аккаунта?",
                    "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                AccountsRepository.SetBlocked(accountId, !blocked);
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Db.DescribeError(ex));
            }
        }
    }
}
