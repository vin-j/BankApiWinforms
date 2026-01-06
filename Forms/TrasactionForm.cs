using System;
using System.Linq;
using System.Windows.Forms;
using BankApiWinforms.Data;
using User = BankApiWinforms.Data.DataStore.User;
using Account = BankApiWinforms.Data.DataStore.Account;

namespace BankApiWinforms.Forms
{
    public partial class TransactionsForm : Form
    {
        private TextBox txtSearchAccount;
        private ComboBox cmbAccounts;
        private TextBox txtAmount;
        private Button btnDeposit;
        private Button btnWithdraw;
        private DataGridView dgvTransactions;

        public TransactionsForm()
        {
            InitializeComponent();
            InitializeComponents();
            LoadAccounts();
            LoadAllTransactions();
            //LoadTransactions();
        }

        private void InitializeComponents()
        {
            this.Text = "Transactions";
            this.Size = new System.Drawing.Size(800, 500);

            // Search Account
            txtSearchAccount = new TextBox
            {
                Location = new System.Drawing.Point(20, 20),
                Width = 200
            };
            txtSearchAccount.TextChanged += TxtSearchAccount_TextChanged;

            // Accounts ComboBox
            cmbAccounts = new ComboBox
            {
                Location = new System.Drawing.Point(240, 20),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Amount TextBox
            txtAmount = new TextBox
            {
                Location = new System.Drawing.Point(460, 20),
                Width = 100
            };

            // Deposit Button
            btnDeposit = new Button
            {
                Text = "Deposit",
                Location = new System.Drawing.Point(580, 18),
                Width = 80
            };
            btnDeposit.Click += BtnDeposit_Click;

            // Withdraw Button
            btnWithdraw = new Button
            {
                Text = "Withdraw",
                Location = new System.Drawing.Point(680, 18),
                Width = 80
            };
            btnWithdraw.Click += BtnWithdraw_Click;

            // Transactions Grid
            dgvTransactions = new DataGridView
            {
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(740, 370),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvTransactions.Columns.Add("Id", "ID");
            dgvTransactions.Columns.Add("AccountNumber", "Account #");
            dgvTransactions.Columns.Add("UserName", "User");
            dgvTransactions.Columns.Add("Type", "Type");
            dgvTransactions.Columns.Add("Amount", "Amount");
            dgvTransactions.Columns.Add("Balance", "Balance");
            dgvTransactions.Columns.Add("Date", "Date");

            // Add controls
            Controls.Add(txtSearchAccount);
            Controls.Add(cmbAccounts);
            Controls.Add(txtAmount);
            Controls.Add(btnDeposit);
            Controls.Add(btnWithdraw);
            Controls.Add(dgvTransactions);
        }

        private void LoadAccounts(string filter = "")
        {
            var accounts = DataStore.Accounts
                .Where(a => string.IsNullOrEmpty(filter) || a.AccountNumber.ToString().Contains(filter))
                .ToList();

            cmbAccounts.DataSource = null;
            cmbAccounts.DataSource = accounts;
            cmbAccounts.DisplayMember = "AccountNumber";
        }


        private void LoadAllTransactions()
        {
            dgvTransactions.Rows.Clear();

            // Group transactions by account
            var grouped = DataStore.Transactions
                .GroupBy(t => t.AccountNumber)
                .ToList();

            foreach (var group in grouped)
            {
                var account = DataStore.Accounts
                    .FirstOrDefault(a => a.AccountNumber == group.Key);

                if (account == null)
                    continue;

                // Order transactions oldest → newest
                var transactions = group
                    .OrderBy(t => t.Date)
                    .ToList();

                // Start from account balance
                decimal runningBalance = account.Balance;

                // Walk backwards to calculate history
                for (int i = transactions.Count - 1; i >= 0; i--)
                {
                    var t = transactions[i];

                    dgvTransactions.Rows.Insert(0,
                        t.Id,
                        t.AccountNumber,
                        account.User.FullName,
                        t.Type,
                        t.Amount.ToString("C"),
                        runningBalance.ToString("C"),
                        t.Date
                    );

                    // Reverse apply transaction
                    if (t.Type == "Deposit")
                        runningBalance -= t.Amount;
                    else if (t.Type == "Withdrawal")
                        runningBalance += t.Amount;
                }
            }
        }


        private void TxtSearchAccount_TextChanged(object sender, EventArgs e)
        {
            LoadAccounts(txtSearchAccount.Text);
        }

        private void BtnDeposit_Click(object sender, EventArgs e)
        {
            PerformTransaction("Deposit");
        }

        private void BtnWithdraw_Click(object sender, EventArgs e)
        {
            PerformTransaction("Withdrawal");
        }

        private void PerformTransaction(string type)
        {
            if (cmbAccounts.SelectedItem == null)
            {
                MessageBox.Show("Select an account", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Enter a valid amount", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var account = (Account)cmbAccounts.SelectedItem;

            if (type == "Withdrawal" && account.Balance < amount)
            {
                MessageBox.Show("Insufficient balance", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update account balance
            account.Balance += (type == "Deposit" ? amount : -amount);

            // Add transaction to DataStore
            DataStore.AddTransaction(account, type, amount);

            LoadAllTransactions();
            txtAmount.Clear();
        }

        
    }
}
