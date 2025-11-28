using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace AntiCheatExamSystem
{
    public partial class frmStudentRegistration : Form
    {
        OleDbConnection con = new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\My PC\source\repos\ANTI CHEATING EXAM\AntiCheatDB1.accdb");

        public frmStudentRegistration()
        {
            InitializeComponent();
        }

        private void frmStudentRegistration_Load(object sender, EventArgs e)
        {
            this.Text = "Student Registration";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                    string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Please complete all fields!");
                    return;
                }

                if (txtPassword.Text != txtConfirmPass.Text)
                {
                    MessageBox.Show("Passwords do not match!");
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

                    cmd.Parameters.AddWithValue("?", "Student");
                    cmd.Parameters.AddWithValue("?", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", txtMiddleName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("?", txtStudentID.Text.Trim()); // UserID
                    cmd.Parameters.AddWithValue("?", cmbGenderStud.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("?", txtPhoneNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("?", ""); // NO department for students
                    cmd.Parameters.AddWithValue("?", cmbyearandlevel.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("?", cmbprogramandsec.SelectedItem?.ToString() ?? "");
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
