using System;
using System.Data;
using System.Windows.Forms;
using AntiCheatExamSystem;

namespace ANTI_CHEATING_EXAM
{
    public partial class frmAdminDashboard : Form
    {
        public frmAdminDashboard()
        {
            InitializeComponent();
            this.Load += FrmAdminDashboard_Load;
        }

        private void FrmAdminDashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardCounts();    // load counts for professors, students
            LoadRecentRegistrations(); // load recent registrations
            object pending = DataAccess.ExecuteScalar("SELECT COUNT(*) FROM tblPendingRegistrations");
            lblReqCount.Text = pending.ToString();
        }

        private void LoadDashboardCounts()
        {
            try
            {
                object prof = DataAccess.ExecuteScalar("SELECT COUNT(*) FROM tblProfessors");
                object stud = DataAccess.ExecuteScalar("SELECT COUNT(*) FROM tblStudents");
                object pending = DataAccess.ExecuteScalar("SELECT COUNT(*) FROM tblPendingRegistrations");
                lblReqCount.Text = pending.ToString();

                lblProfCount.Text = SafeToString(prof);
                lblStudCount.Text = SafeToString(stud);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading statistics: " + ex.Message);
            }
        }

        private string SafeToString(object value)
        {
            if (value == null || value == DBNull.Value)
                return "0";
            return value.ToString();
        }

        /// <summary>
        /// Loads the latest registrations for professors and students into dgvProfessors
        /// </summary>
        private void LoadRecentRegistrations()
        {
            try
            {
                // Query professors: EmployeeID as UserID
                string profQuery = @"
SELECT EmployeeID AS UserID,
       LastName & ', ' & FirstName & IIF(MiddleName IS NULL OR MiddleName='', '', ' ' & MiddleName) AS FullName,
       DateRegistered
FROM tblProfessors
ORDER BY DateRegistered DESC";

                DataTable dtProf = DataAccess.ExecuteSelect(profQuery);
                dtProf.Columns.Add("Role", typeof(string));
                foreach (DataRow row in dtProf.Rows)
                    row["Role"] = "Professor";

                // Query students: StudentID as UserID
                string studQuery = @"
            SELECT StudentID AS UserID,
                   LastName & ', ' & FirstName & IIF(MiddleName IS NULL OR MiddleName='', '', ' ' & MiddleName) AS FullName,
                   DateRegistered
            FROM tblStudents
            ORDER BY DateRegistered DESC";

                DataTable dtStud = DataAccess.ExecuteSelect(studQuery);
                dtStud.Columns.Add("Role", typeof(string));
                foreach (DataRow row in dtStud.Rows)
                    row["Role"] = "Student";

                // Merge both tables
                DataTable dtAll = dtProf.Clone(); // clone structure
                foreach (DataRow row in dtProf.Rows)
                    dtAll.ImportRow(row);
                foreach (DataRow row in dtStud.Rows)
                    dtAll.ImportRow(row);

                // Sort descending by DateRegistered
                DataView dv = dtAll.DefaultView;
                dv.Sort = "DateRegistered DESC";

                dgvProfessors.DataSource = dv.ToTable();

                // Rename columns for display
                dgvProfessors.Columns["UserID"].HeaderText = "ID";
                dgvProfessors.Columns["FullName"].HeaderText = "Name";
                dgvProfessors.Columns["Role"].HeaderText = "Role";
                dgvProfessors.Columns["DateRegistered"].HeaderText = "Registered Date";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading recent registrations: " + ex.Message);
            }
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form1 main = new Form1();
                this.Hide();
                main.Show();
                main.FormClosed += (s, args) => this.Close();
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnPendingApprovals_Click(object sender, EventArgs e)
        {
            frmPendingApprovals pendingForm = new frmPendingApprovals();
            pendingForm.ShowDialog(); // modal, so the admin can't interact with the dashboard until closed
        }

        private void panelCardRequests_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelCardProfessors_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
