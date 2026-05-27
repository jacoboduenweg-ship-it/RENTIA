using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ValesOro.Properties;

namespace ValesOro
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if(Settings.Default.IdSucursal.Equals(string.Empty))
            {
                SeleccionarSucursal frmSeleccionarSucursal = new SeleccionarSucursal(0);
                frmSeleccionarSucursal.ShowDialog();
            }

            Login frmLogin = new Login();
            frmLogin.Show();

            Application.Run();
        }
    }
}
