using System;
using System.Linq;
using System.Windows.Forms;
using BankApiWinforms.Data;
using static BankApiWinforms.Data.DataStore;
using User = BankApiWinforms.Data.DataStore.User;


namespace BankApiWinforms.Forms
{
    public partial class UserForm : Form
    {
        private DataGridView dgvUsers;
        private TextBox txtFullName;
        private TextBox txtUsername;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;

        private User selectedUser;

        public UserForm()
        {
            InitializeComponent();
            InitializeControls();
            LoadUsers();
        }

        private void InitializeControls()
        {
            Text = "Users";
            Size = new System.Drawing.Size(550, 380);

            Label lblName = new Label { Text = "Full Name", Left = 20, Top = 20 };
            Label lblUser = new Label { Text = "Username", Left = 20, Top = 55 };

            txtFullName = new TextBox { Left = 120, Top = 18, Width = 200 };
            txtUsername = new TextBox { Left = 120, Top = 53, Width = 200 };

            btnAdd = new Button { Text = "Add", Left = 320, Top = 18, Width = 80 };
            btnUpdate = new Button { Text = "Update", Left = 320, Top = 53, Width = 80 };
            btnDelete = new Button { Text = "Delete", Left = 410, Top = 53, Width = 80 };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;

            dgvUsers = new DataGridView
            {
                Left = 20,
                Top = 100,
                Width = 500,
                Height = 220,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            dgvUsers.Columns.Add("Id", "ID");
            dgvUsers.Columns.Add("FullName", "Full Name");
            dgvUsers.Columns.Add("Username", "Username");

            dgvUsers.CellClick += DgvUsers_CellClick;

            Controls.AddRange(new Control[]
            {
                lblName, txtFullName,
                lblUser, txtUsername,
                btnAdd, btnUpdate, btnDelete,
                dgvUsers
            });
        }

        private void LoadUsers()
        {
            dgvUsers.Rows.Clear();
            foreach (var u in DataStore.Users)
            {
                dgvUsers.Rows.Add(u.Id, u.FullName, u.Username);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("All fields required");
                return;
            }

            DataStore.AddUser(txtFullName.Text.Trim(), txtUsername.Text.Trim());
            ClearForm();
            LoadUsers();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUser == null) return;

            selectedUser.FullName = txtFullName.Text.Trim();
            selectedUser.Username = txtUsername.Text.Trim();

            ClearForm();
            LoadUsers();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUser == null) return;

            DataStore.Users.Remove(selectedUser);
            ClearForm();
            LoadUsers();
        }

        private void DgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvUsers.Rows[e.RowIndex].Cells[0].Value);
            selectedUser = DataStore.Users.First(u => u.Id == id);

            txtFullName.Text = selectedUser.FullName;
            txtUsername.Text = selectedUser.Username;
        }

        private void ClearForm()
        {
            txtFullName.Clear();
            txtUsername.Clear();
            selectedUser = null;
            dgvUsers.ClearSelection();
        }
    }
}