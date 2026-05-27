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
    public partial class Cajas : Common
    {
        public Cajas()
        {
            InitializeComponent();
        }

        private void Cajas_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsDatos.cajas' table. You can move, or remove it, as needed.
            this.cajasTableAdapter.FillByIdSucursal(this.dsDatos.cajas, Convert.ToInt16(IdSucursal));

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

        }
    }
}
