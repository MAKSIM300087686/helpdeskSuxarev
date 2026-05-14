using System;
using System.Windows.Forms;
using HelpDesk.Forms;
using HelpDesk.Security;

namespace HelpDesk
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Сначала показываем форму входа
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK && Session.Current != null)
                {
                    // После успешного входа — главная форма
                    Application.Run(new MainForm());
                }
            }
        }
    }
}
