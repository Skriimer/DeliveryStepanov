using System;
using System.Windows.Forms;

namespace DeliveryStepanov
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            using (LoginForm login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                    Application.Run(new MainForm(login.User));
            }
        }
    }
}
