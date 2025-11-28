using System;
using System.Data.OleDb;
using System.Windows.Forms;
using ANTI_CHEATING_EXAM;

namespace AntiCheatExamSystem
{
    public partial class frmRoleSelect : Form
    {
        public frmRoleSelect()
        {
            InitializeComponent();
        }

        private void frmRoleSelect_Load(object sender, EventArgs e)
        {
            this.Text = "Login Portal";
            ShowPanel(panelAdminLogin);
        }

        // PANEL SWITCHER
        private void ShowPanel(Panel panel)
        {
            panelAdminLogin.Visible = false;
            panelProfessorLogin.Visible = false;
            panelStudentLogin.Visible = false;

            panel.Visible = true;
            panel.BringToFront();
        }

        // SWITCH TABS
        private void lblAdmin_Click(object sender, EventArgs e) => ShowPanel(panelAdminLogin);
        private void lblProfessor_Click(object sender, EventArgs e) => ShowPanel(panelProfessorLogin);
        private void lblStudent_Click(object sender, EventArgs e) => ShowPanel(panelStudentLogin);

        // BACK BUTTON
        private void button2_Click(object sender, EventArgs e)
        {
            Form1 mainForm = new Form1();
            this.Hide();
            mainForm.Show();
            mainForm.FormClosed += (s, args) => this.Close();
        }



        // =============================================
        //           ADMIN LOGIN FIXED CODE
        // =============================================
        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            string username = txtAdminUsername.Text.Trim();
            string password = txtAdminPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string hashedPassword = SecurityHelper.HashSHA256(password);

                string sql = "SELECT Username, EmployeeID FROM tblAdmin WHERE Username=? AND [Password]=?";

                var dt = DataAccess.ExecuteSelect(sql,
                    new OleDbParameter("?", username),
                    new OleDbParameter("?", hashedPassword));

                if (dt.Rows.Count > 0)
                {
                    // 🔵 SAVE SESSION DATA
                    AdminSession.Username = dt.Rows[0]["Username"].ToString();

                    if (dt.Columns.Contains("EmployeeID"))
                        AdminSession.EmployeeID = dt.Rows[0]["EmployeeID"].ToString();

                    // admin name (display)
                    AdminSession.FullName = AdminSession.Username;

                    // Login success
                    MessageBox.Show("Login successful!", "Admin Login",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Redirect
                    frmAdminDashboard dashboard = new frmAdminDashboard();
                    this.Hide();
                    dashboard.Show();
                    dashboard.FormClosed += (s, args) => this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid credentials.",
                        "Admin Login",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during login: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void panelAdminLogin_Paint(object sender, PaintEventArgs e) { }
        private void panelProfessorLogin_Paint(object sender, PaintEventArgs e) { }
        private void panelStudentLogin_Paint(object sender, PaintEventArgs e) { }
    }
}
