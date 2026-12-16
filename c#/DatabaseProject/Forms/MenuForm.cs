using System;
using System.Windows.Forms;
using DatabaseProject.Data;

namespace DatabaseProject.Forms
{
    internal partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();

            lblUser.Text = "Пользователь: " + Session.Login + " (" + Session.Role + ")";
            btnLogout.Click += btnLogout_Click;

            AddTableButton(TableCatalog.Clients);
            AddTableButton(TableCatalog.Employees);
            AddTableButton(TableCatalog.Services);
            AddTableButton(TableCatalog.EmployeeServices);
            AddTableButton(TableCatalog.Appointments);
            AddTableButton(TableCatalog.AppointmentServices);
            AddTableButton(TableCatalog.Payments);
            AddTableButton(TableCatalog.Products);
            AddTableButton(TableCatalog.InventoryMovements);

            if (Session.Role != "Администратор")
                return;

            Button btnAccounts = new Button();
            btnAccounts.Text = "Аккаунты";
            btnAccounts.Width = 170;
            btnAccounts.Height = 30;
            btnAccounts.Click += btnAccounts_Click;
            flowButtons.Controls.Add(btnAccounts);
        }

        private void AddTableButton(TableDescriptor descriptor)
        {
            Button button = new Button();
            button.Text = descriptor.Title;
            button.Width = 170;
            button.Height = 30;
            button.Click += delegate { OpenTable(descriptor); };
            flowButtons.Controls.Add(button);
        }

        private void OpenTable(TableDescriptor descriptor)
        {
            try
            {
                TableForm form = new TableForm(descriptor);
                form.MdiParent = this;
                form.WindowState = FormWindowState.Maximized;
                form.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Db.DescribeError(ex));
            }
        }

        private void btnAccounts_Click(object sender, EventArgs e)
        {
            if (Session.AccountId <= 0 || Session.Role != "Администратор")
                return;
            try
            {
                AccountsForm form = new AccountsForm();
                form.MdiParent = this;
                form.WindowState = FormWindowState.Maximized;
                form.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Db.DescribeError(ex));
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Close();
        }
    }
}
