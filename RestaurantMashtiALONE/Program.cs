using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DomainModle.Storage;

namespace RestaurantMashtiALONE
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("fa-IR");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                IStorage storage = new SqlServerStorage();
                storage.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database initialization failed. Check the SQL Server connection.\n\n" + ex.Message);
                return;
            }
            Application.Run(new frmLogin());
        }
    }
}
