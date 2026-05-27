using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ValesOro
{
    public partial class SeleccionarSucursal : Common
    {
        int option = 0;
        public SeleccionarSucursal(int ipOption)
        {
            InitializeComponent();
            option = ipOption;
        }

        private void SeleccionarSucursal_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsDatos.v_sucursales' table. You can move, or remove it, as needed.
            this.v_sucursalesTableAdapter.Fill(this.dsDatos.v_sucursales);
            // TODO: This line of code loads data into the 'dsDatos.v_sucursales' table. You can move, or remove it, as needed.
            this.v_sucursalesTableAdapter.Fill(this.dsDatos.v_sucursales);
            try
            {
                lbSucursales.SelectedValue = IdSucursal;
            }
            catch
            {
                lbSucursales.SelectedIndex = 0;
            }
        }

        private void lbSucursales_DoubleClick(object sender, EventArgs e)
        {
            var sucursalSeleccionada = lbSucursales.SelectedValue;
            IdSucursal = sucursalSeleccionada.ToString();
            if (option == 1)
            {
                (this.ParentForm as Principal).SetOfficeData();
            }
            this.Close();
        }
    }
}
