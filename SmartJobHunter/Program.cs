using System;
using System.Windows.Forms;

namespace SmartJobHunter
{
    internal static class Program
    {
        /// <summary>
        /// Головна точка входу для додатку.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запуск головної форми, яку ми створили раніше
            Application.Run(new MainForm());
        }
    }
}