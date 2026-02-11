using static System.Windows.Forms.DataFormats;

namespace snowfallInTheVillage
{
    /// <summary>
    /// Основной класс
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Точка входа
        /// </summary>
        [STAThread]
        public static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new MainForm());
            var mainForm = new MainForm();
            Application.Run(mainForm);
        }
    }
}