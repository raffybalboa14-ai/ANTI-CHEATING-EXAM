using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace AntiCheatExamSystem
{
    public partial class frmProfRegistration : Form
    {
        OleDbConnection con = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\My PC\source\repos\ANTI CHEATING EXAM\AntiCheatDB1.accdb");

        public frmProfRegistration()
        {
            InitializeComponent();
        }

        private void frmProfRegistration_Load(object sender, EventArgs e)
        {
            this.Text = "Professor Registration";

            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            cmbGender.Items.Add("Non-binary");
            cmbGender.Items.Add("Prefer not to say");

            cmbDepartment.Items.Add("Information Technology");
            cmbDepartment.Items.Add("Computer Science");
            cmbDepartment.Items.Add("Engineering");
            cmbDepartment.Items.Add("Business Administration");
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtEmployeeID.Text) ||
                    string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    cmbGender.SelectedIndex == -1 ||
                    cmbDepartment.SelectedIndex == -1)
                {
                    MessageBox.Show("Please complete all fields.", "Warning");
                    return;
                }

                if (txtPassword.Text != txtConfirmPass.Text)
                {
                    MessageBox.Show("Passwords do not match!", "Error");
                    return;
                }

                string sql = @"
        INSERT INTO tblPendingAccounts
        (Role, LastName, MiddleName, FirstName, UserID, Gender, PhoneNumber,
         Department, YearAndSection, ProgramAndSection, Username, [Password], DateRegistered)
        VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

                using (OleDbConnection con = new OleDbConnection(DataAccess.ConnStr))
                {
                    con.Open();
                    OleDbCommand cmd = new OleDbCommand(sql, con);

                    cmd.Parameters.AddWithValue("?", "Professor");
                    cmd.Parameters.AddWithValue("?", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", txtMiddleName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", txtEmployeeID.Text.Trim()); // UserID
                    cmd.Parameters.AddWithValue("?", cmbGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("?", txtPhoneNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("?", cmbDepartment.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("?", "");  // YearAndSection (Professors do not have)
                    cmd.Parameters.AddWithValue("?", "");  // ProgramAndSection
                    cmd.Parameters.AddWithValue("?", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("?", txtPassword.Text.Trim());
                    cmd.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Registration submitted! Waiting for admin approval.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            frmSignUp f = new frmSignUp();
            this.Hide();
            f.Show();
            f.FormClosed += (s, args) => this.Close();
        }
    }
}
