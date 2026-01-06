using System;
using System.Linq;
using System.Windows.Forms;
using BankApiWinforms.Data;
using User = BankApiWinforms.Data.DataStore.User;
using Account = BankApiWinforms.Data.DataStore.Account;

namespace BankApiWinforms.Forms
{
    public partial class AccountForm : Form
    {
        private TextBox txtSearchName;
        private ComboBox cmbUsers;
        private ComboBox cmbAccountType;
        private Button btnAddAccount;
        private DataGridView dgvAccounts;

        public AccountForm()
        {
            InitializeComponent();
            InitializeComponents();
            LoadAccountTypes();
            LoadUsers();
            LoadAccounts();
        }

        private void InitializeComponents()
        {
            this.Text = "Accounts";
            this.Size = new System.Drawing.Size(750, 450);

            // Search Name
            txtSearchName = new TextBox { Location = new System.Drawing.Point(20, 20), Width = 200 };
            txtSearchName.TextChanged += TxtSearchName_TextChanged;

            // Users Combo
            cmbUsers = new ComboBox { Location = new System.Drawing.Point(240, 20), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            // Account Type Combo
            cmbAccountType = new ComboBox { Location = new System.Drawing.Point(460, 20), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };

            // Add Account Button
            btnAddAccount = new Button { Text = "Add", Location = new System.Drawing.Point(600, 18), Width = 80 };
            btnAddAccount.Click += BtnAddAccount_Click;

            // Accounts Grid
            dgvAccounts = new DataGridView
            {
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(700, 320),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvAccounts.Columns.Add("AccountNumber", "Account #");
            dgvAccounts.Columns.Add("UserName", "User");
            dgvAccounts.Columns.Add("AccountType", "Type");
            dgvAccounts.Columns.Add("Balance", "Balance");

            Controls.Add(txtSearchName);
            Controls.Add(cmbUsers);
            Controls.Add(cmbAccountType);
            Controls.Add(btnAddAccount);
            Controls.Add(dgvAccounts);
        }

        private void LoadAccountTypes()
        {
            cmbAccountType.Items.Clear();
            cmbAccountType.Items.Add("Checking");
            cmbAccountType.Items.Add("Savings");
            cmbAccountType.SelectedIndex = 0;
        }

        private void LoadUsers(string filter = "")
        {
            var users = DataStore.Users
            .Where(u => string.IsNullOrEmpty(filter)
                    || u.FullName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();

            cmbUsers.DataSource = null;
            cmbUsers.DataSource = users;
            cmbUsers.DisplayMember = "FullName";
        }

        private void LoadAccounts()
        {
            dgvAccounts.Rows.Clear();
            foreach (var acc in DataStore.Accounts)
            {
                dgvAccounts.Rows.Add(acc.AccountNumber, acc.User.FullName, acc.AccountType, acc.Balance.ToString("C"));
            }
        }

        private void TxtSearchName_TextChanged(object sender, EventArgs e)
        {
            LoadUsers(txtSearchName.Text);
        }

        private void BtnAddAccount_Click(object sender, EventArgs e)
        {
            if (cmbUsers.SelectedItem == null)
            {
                MessageBox.Show("Select a user", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = (User)cmbUsers.SelectedItem;
            var type = cmbAccountType.SelectedItem.ToString();

            DataStore.AddAccount(user, type);
            LoadAccounts();
        }
    }
}
