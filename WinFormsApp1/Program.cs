using System;
using System.Globalization;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var culture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            ApplicationConfiguration.Initialize();

            while (true)
            {
                using (var loginForm = new FrmLogin())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                        break;
                }

                using (var mainForm = new FrmMain())
                {
                    Application.Run(mainForm);

                    if (!mainForm.IsLoggedOut)
                        break;
                }
            }
        }
    }
}
