using static System.Windows.Forms.DataFormats;

namespace snowfallInTheVillage
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new MainForm());
            var mainForm = new MainForm();
            Application.Run(mainForm);
            mainForm.FormClosing += (s, e) =>
            {
                e.Cancel = true;
                mainForm.Hide();
            };
        }
    }
}