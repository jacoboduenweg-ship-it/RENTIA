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
    public partial class AsignarVales : Common
    {
        public AsignarVales()
        {
            InitializeComponent();
        }

        public AsignarVales(ulong ipNumVale)
        {
            InitializeComponent();
            txtFolioInicial.Text = txtFolioFinal.Text = ipNumVale.ToString();
        }

        private void AsignarVales_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsDatos.v_listadistribuidores' table. You can move, or remove it, as needed.
            this.v_listadistribuidoresTableAdapter.Fill(this.dsDatos.v_listadistribuidores);
        }

        private void chkUnFolio_CheckedChanged(object sender, EventArgs e)
        {
         
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (chkUnFolio.Checked)
            {
                lDataAccess.SQL = String.Format(
                    "SELECT * FROM vales WHERE folio = {0}",
                    Convert.ToInt32(txtFolioInicial.Text)
                );
            }
            else
            {
               

                prgAsignacionVales.Position = 0;
                prgAsignacionVales.Properties.Maximum = Convert.ToInt32(txtFolioFinal.Text) - Convert.ToInt32(txtFolioInicial.Text);
                prgAsignacionVales.Properties.Minimum = 0;
                for (UInt64 i = Convert.ToUInt64(txtFolioInicial.Text); i <= Convert.ToUInt64(txtFolioFinal.Text); i++)
                {
                    lDataAccess.SQL = String.Format(
                   "SELECT folio FROM vales WHERE folio = {0}",
                   i
                   );

                    lDataAccess.Buscar_Primero();

                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["folio"] is DBNull) //Vale sin usar o sin asignar
                    {
                        lDataAccess.SQL = String.Format(
                     "INSERT INTO dbo.vales(idempresa, idcliente, fecha, folio, usuario, status) " +
                     "VALUES({0}, {1}, '{2}', {3}, '{4}', 'A')",
                     IdEmpresa,
                     Convert.ToUInt64(cbbDistribuidoras.EditValue),
                     DateFormat(DateTime.Now),
                     i,
                     User);
                        lDataAccess.Ejecutar();

                        //VALIDAR FOLIOS QUE YA HAYAN SIDO ASIGNADOS

                        System.Threading.Thread.Sleep(100);
                        prgAsignacionVales.PerformStep();
                        prgAsignacionVales.Update();
                        MessageBox.Show(String.Format("VALE CON FOLIO: {0}, ASIGNADO CORRECTAMENTE", i));
                    }
                    else
                    {
                        MessageBox.Show(String.Format("EL VALE CON EL FOLIO: {0} YA FUE ASIGNADO A OTRO DISTRIBUIDOR. \n PORFAVOR REVISELO.", i));
                    }

                 
                }

               
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {

            int folioini = 0, foliofin = 0;

            folioini = Convert.ToInt32(txtFolioInicial.Text);
            foliofin = Convert.ToInt32(txtFolioFinal.Text);

            

            for (int folioactual = folioini; folioactual <= foliofin; folioactual++)
            {
                lDataAccess.SQL = String.Format("SELECT folio FROM vales WHERE folio = {0}", folioactual);
                lDataAccess.Buscar_Primero();

                if (lDataAccess.Renglon == null || lDataAccess.Renglon["folio"] is DBNull)
                {


                   
                }
                else
                {
            
                   

                    lDataAccess.SQL = String.Format("UPDATE vales SET idcliente = NULL WHERE folio = {0}", folioactual);
                    lDataAccess.Ejecutar();
                }
                MessageBox.Show("FOLIOS DEL: " + folioini.ToString() + " AL " + foliofin.ToString() + " HAN SIDO DADOS DE BAJA");



            }

        }

        private void chkUnFolio_CheckedChanged_1(object sender, EventArgs e)
        {
            txtFolioFinal.Enabled = !chkUnFolio.Checked;
        }
    }
}
