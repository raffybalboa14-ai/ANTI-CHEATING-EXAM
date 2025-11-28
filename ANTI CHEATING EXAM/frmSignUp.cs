using System;
using System.Windows.Forms;

namespace AntiCheatExamSystem
{
    public partial class frmSignUp : Form
    {
        public frmSignUp()
        {
            InitializeComponent();
        }

        private void frmSignUp_Load(object sender, EventArgs e)
        {
            this.Text = "Sign Up Form";
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Optional — avoid red lines in Designer
        }

        // ✅ Professor button — go to Professor Registration
        private void btnProfessor_Click(object sender, EventArgs e)
        {
            frmProfRegistration profForm = new frmProfRegistration();
            this.Hide();
            profForm.Show();
            profForm.FormClosed += (s, args) => this.Close();
        }

        // ✅ Student button — go to Student Registration
        private void btnStudent_Click(object sender, EventArgs e)
        {
            frmStudentRegistration studentForm = new frmStudentRegistration();
            this.Hide();
            studentForm.Show();
            studentForm.FormClosed += (s, args) => this.Close();
        }

        // ✅ Back button — return to Form1 (main login screen)
        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 mainForm = new Form1();
            this.Hide();
            mainForm.Show();
            mainForm.FormClosed += (s, args) => this.Close();
        }

        // ✅ Sign Up button — confirm registration (you can add DB connection later)
        private void btnSignUp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Optionally return to the main login form after signing up
            Form1 mainForm = new Form1();
            this.Hide();
            mainForm.Show();
            mainForm.FormClosed += (s, args) => this.Close();
        }

        private void frmSignUp_Load_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            {
                frmRoleSelect roleSelect = new frmRoleSelect();
                this.Hide();
                roleSelect.Show();
                roleSelect.FormClosed += (s, args) => this.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
