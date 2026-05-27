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
    public partial class cambiarstatus : Common
    {
        public cambiarstatus()
        {
            InitializeComponent();
        }

        private void btnCargarDatos_Click(object sender, EventArgs e)
        {
            int vale = Convert.ToInt32(txtvale.Text);
            int pagare = 0;
            string statusletro = "";

            string status = "";

            if (rdbactivo.Checked)
            {
                status = "D";
                statusletro = "ACTIVADO";
            }
            else
            {
                if (rbdcancelado.Checked)
                {
                    status = "C";
                    statusletro = "CANCELADO";
                }
            }

            if (rdbelect.Checked == true)
            {
                lDataAccess.SQL = $"SELECT idpagare FROM valesvirtuales WHERE folio = {vale}";
                lDataAccess.Buscar_Primero();

                pagare = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);
            }
            else
            {
                lDataAccess.SQL = $"SELECT idpagare FROM vales WHERE folio = {vale}";
                lDataAccess.Buscar_Primero();

                pagare = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);
            }

            

            if (rdbactivo.Checked)
            {
                lDataAccess.SQL = $"UPDATE pagares SET status = '{status}', nombrecancelo = NULL WHERE idpagare = {pagare}";
            }
            else
            {
                if (rbdcancelado.Checked)
                {
                    lDataAccess.SQL = $"UPDATE pagares SET status = '{status}', nombrecancelo = '{UserName}' WHERE idpagare = {pagare}";
                }
            }

           

            lDataAccess.Ejecutar();

            MessageBox.Show($"vale {vale} cambiado a status {statusletro}");

        }
    }
}
