using System;
using System.Windows.Forms;

namespace AntiCheatExamSystem
{
    public partial class Form1 : Form
    {
        public string SelectedAction = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // optional startup setup
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            SelectedAction = "Login";
            this.DialogResult = DialogResult.OK;  // tell Program.cs to continue
            this.Close();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            SelectedAction = "SignUp";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
