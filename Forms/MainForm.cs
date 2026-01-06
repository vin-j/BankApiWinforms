using System;
using System.Windows.Forms;

namespace BankApiWinforms.Forms
{
    public partial class MainForm : Form
    {
        private Button btnUsers;
        private Button btnAccounts;
        private Button btnTransactions;

        public MainForm()
        {
            InitializeComponent();
            InitializeButtons();
        }

        private void InitializeButtons()
        {
            // Users Button
            btnUsers = new Button();
            btnUsers.Text = "Users";
            btnUsers.Size = new System.Drawing.Size(150, 40);
            btnUsers.Location = new System.Drawing.Point(50, 30);
            btnUsers.Click += BtnUsers_Click;
            this.Controls.Add(btnUsers);

            // Accounts Button
            btnAccounts = new Button();
            btnAccounts.Text = "Accounts";
            btnAccounts.Size = new System.Drawing.Size(150, 40);
            btnAccounts.Location = new System.Drawing.Point(50, 90);
            btnAccounts.Click += BtnAccounts_Click;
            this.Controls.Add(btnAccounts);

            // Transactions Button
            btnTransactions = new Button();
            btnTransactions.Text = "Transactions";
            btnTransactions.Size = new System.Drawing.Size(150, 40);
            btnTransactions.Location = new System.Drawing.Point(50, 150);
            btnTransactions.Click += BtnTransactions_Click;
            this.Controls.Add(btnTransactions);
        }

        private void BtnUsers_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Open Users Form here");
            UserForm usersForm = new UserForm();
            usersForm.ShowDialog(); // Modal form
        }

        private void BtnAccounts_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Open Accounts Form here");
            AccountForm accountsform = new AccountForm();
            accountsform.ShowDialog(); // Modal form
        }

        private void BtnTransactions_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Open Transactions Form here");
            TransactionsForm transactionsform = new TransactionsForm();
            transactionsform.ShowDialog();
        }
    }
}
