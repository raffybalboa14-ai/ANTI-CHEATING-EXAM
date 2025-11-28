using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace AntiCheatExamSystem
{
    public partial class frmTempAdminCreator : Form
    {
        public frmTempAdminCreator()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();
            string employeeID = txtID.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(employeeID))
            {
                MessageBox.Show("Please fill in all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedPassword = SecurityHelper.HashSHA256(password);

            string sql = "INSERT INTO tblAdmin (Username, [Password], EmployeeID, CreatedAt) VALUES (?,?,?,?)";

            try
            {
                using (var con = new OleDbConnection(DataAccess.ConnStr))
                using (var cmd = new OleDbCommand(sql, con))
                {
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = username;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = hashedPassword;
                    cmd.Parameters.Add("?", OleDbType.VarChar).Value = employeeID;
                    cmd.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("TEMP ADMIN CREATED!\nYou can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtUser.Clear();
                txtPass.Clear();
                txtID.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating admin: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
