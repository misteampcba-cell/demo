using System;
using System.Windows.Forms;

namespace ScheduleApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var dbHelper = new DatabaseHelper();
            dbHelper.InitializeDatabase();

            Application.Run(new MainForm());
        }
    }
}
