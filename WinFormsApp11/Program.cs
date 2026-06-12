using System;
using System.Windows.Forms;
using WinFormsApp1;

namespace WinFormsApp11
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаємо форму, тепер вона в тому ж namespace
            Application.Run(new Form1());
        }
    }
}