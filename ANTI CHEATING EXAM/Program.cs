using System;
using System.Windows.Forms;

namespace AntiCheatExamSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Run the app normally — start with Form1
            Application.Run(new Form1());
        }
    }
}
