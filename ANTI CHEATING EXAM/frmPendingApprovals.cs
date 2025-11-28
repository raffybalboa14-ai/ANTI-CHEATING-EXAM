using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using AntiCheatExamSystem;

namespace ANTI_CHEATING_EXAM
{
    public partial class frmPendingApprovals : Form
    {
        public frmPendingApprovals()
        {
            InitializeComponent();
            this.Load += FrmPendingApprovals_Load;
        }

        private void FrmPendingApprovals_Load(object sender, EventArgs e)
        {
            LoadPendingUsers();
        }

        /// <summary>
        /// Load all pending registrations into DataGridView
        /// </summary>
        private void LoadPendingUsers()
        {
            try
            {
                string query = @"
                    SELECT ID, Role, LastName, FirstName, MiddleName, UserID, Gender, PhoneNumber, 
                           Department, YearAndSection, ProgramAndSection, Username, Password, DateRegistered
                    FROM tblPendingRegistrations
                    ORDER BY DateRegistered DESC";

                DataTable dt = DataAccess.ExecuteSelect(query);
                dvgPending.DataSource = dt;

                // Rename columns for readability
                dvgPending.Columns["ID"].HeaderText = "ID";
                dvgPending.Columns["UserID"].HeaderText = "User ID";
                dvgPending.Columns["LastName"].HeaderText = "Last Name";
                dvgPending.Columns["FirstName"].HeaderText = "First Name";
                dvgPending.Columns["MiddleName"].HeaderText = "Middle Name";
                dvgPending.Columns["DateRegistered"].HeaderText = "Registered Date";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading pending users: " + ex.Message);
            }
        }

        /// <summary>
        /// Approve selected pending user and move to main tables
        /// </summary>
        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (dvgPending.CurrentRow == null) return;

            DataGridViewRow row = dvgPending.CurrentRow;
            string role = row.Cells["Role"].Value.ToString();

            try
            {
                using (OleDbConnection con = new OleDbConnection(DataAccess.ConnStr))
                {
                    con.Open();
                    OleDbCommand cmd;

                    if (role == "Professor")
                    {
                        string query = @"
                        INSERT INTO tblProfessors
                        (LastName, MiddleName, FirstName, EmployeeID, Gender, PhoneNumber, Department, ProgramAndSection, Username, [Password], DateRegistered)
                        VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

                        cmd = new OleDbCommand(query, con);
                        cmd.Parameters.AddWithValue("?", row.Cells["LastName"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["MiddleName"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["FirstName"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["UserID"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["Gender"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["PhoneNumber"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["Department"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["ProgramAndSection"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["Username"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["Password"].Value);
                        cmd.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;
                    }
                    else // Student
                    {
                        string query = @"
                        INSERT INTO tblStudents
                        (LastName, FirstName, MiddleName, StudentID, Gender, PhoneNumber, YearAndSection, ProgramAndSection, Username, [Password], DateRegistered)
                        VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

                        cmd = new OleDbCommand(query, con);
                        cmd.Parameters.AddWithValue("?", row.Cells["LastName"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["FirstName"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["MiddleName"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["UserID"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["Gender"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["PhoneNumber"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["YearAndSection"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["ProgramAndSection"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["Username"].Value);
                        cmd.Parameters.AddWithValue("?", row.Cells["Password"].Value);
                        cmd.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;
                    }

                    cmd.ExecuteNonQuery();

                    // Delete from pending
                    OleDbCommand delCmd = new OleDbCommand("DELETE FROM tblPendingRegistrations WHERE ID = ?", con);
                    delCmd.Parameters.AddWithValue("?", row.Cells["ID"].Value);
                    delCmd.ExecuteNonQuery();

                    con.Close();
                }

                MessageBox.Show("User approved successfully!");
                LoadPendingUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error approving user: " + ex.Message);
            }
        }

        /// <summary>
        /// Reject selected pending user
        /// </summary>
        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dvgPending.CurrentRow == null) return;

            DataGridViewRow row = dvgPending.CurrentRow;

            try
            {
                using (OleDbConnection con = new OleDbConnection(DataAccess.ConnStr))
                {
                    con.Open();
                    OleDbCommand delCmd = new OleDbCommand("DELETE FROM tblPendingRegistrations WHERE ID = ?", con);
                    delCmd.Parameters.AddWithValue("?", row.Cells["ID"].Value);
                    delCmd.ExecuteNonQuery();
                    con.Close();
                }

                MessageBox.Show("User rejected successfully!");
                LoadPendingUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error rejecting user: " + ex.Message);
            }
        }
    }
}
