using System;
using System.Windows.Forms;

namespace SportClubManager
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Инициализация базы данных
            Data.DbInitializer.Initialize();

            // Запуск формы авторизации
            Application.Run(new Forms.LoginForm());
        }
    }
}