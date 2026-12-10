using Clinic.Login;
using Clinic_Business;
using Clinic_DataAccess;
using System;
using System.Windows.Forms;

namespace Clinic
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            int navigate = 0;

            using (frmSplashScreen splash = new frmSplashScreen())
            {
                splash.ShowDialog();
                navigate = splash.NavigationCode;
            }

            if (navigate == 1)
            {
                Application.Run(new frmConfig());
            }
            else if (navigate == 2)
            {
                try
                {
                    // Initialize existing clinic database.
                    ClinicDatabase.InitializeDatabase();

                    // Initialize radiology tables and billing views.
                    RadiologyDatabase.InitializeRadiologyBilling();

                    // Load country information.
                    clsCountry.GetAllCountriesList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Database initialization failed:\n\n" +
                        ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                Application.Run(new frmLogin());
            }
            else
            {
                Application.Run(new frmConfig());
            }
        }
    }
}