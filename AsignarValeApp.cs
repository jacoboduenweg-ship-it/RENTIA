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
    public partial class AsignarValeApp : Common
    {
        public AsignarValeApp()
        {
            InitializeComponent();
        }

        private void AsignarValeApp_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT CONVERT(varchar(1000), numdistribuidor) + ' - ' + ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') nombrecompleto FROM clientes WHERE tipocliente = 'D'";
            cmbdist.ValueMember = "nombrecompleto";
            cmbdist.DataSource = lDataAccess.Llena_Tabla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string idcliente = cmbdist.Text;
            string[] idsep;
            idsep = idcliente.Split(' ');
            int iddist = Convert.ToInt32(idsep[0]);

            lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE numdistribuidor = '{0}'", iddist);
            lDataAccess.Buscar_Primero();
            int distribuidor = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);


            if (chkUnFolio.Checked)
            {
                lDataAccess.SQL = String.Format(
                    "SELECT * FROM valesvirtuales WHERE folio = {0}",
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
                   "SELECT folio FROM valesvirtuales WHERE folio = {0}",
                   i
                   );

                    lDataAccess.Buscar_Primero();

                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["folio"] is DBNull) //Vale sin usar o sin asignar
                    {
                        lDataAccess.SQL = String.Format(
                     "INSERT INTO valesvirtuales(folio, iddist, fecha, usuario, status) " +
                     "VALUES({0}, {1}, '{2}', '{3}', 'S')",
                     i,
                     Convert.ToInt32(distribuidor),
                     DateFormat(DateTime.Now),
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
                lDataAccess.SQL = String.Format("SELECT folio FROM valesvirtuales WHERE folio = {0}", folioactual);
                lDataAccess.Buscar_Primero();

                if (lDataAccess.Renglon == null || lDataAccess.Renglon["folio"] is DBNull)
                {



                }
                else
                {



                    lDataAccess.SQL = String.Format("UPDATE valesvirtuales SET iddist = NULL WHERE folio = {0}", folioactual);
                    lDataAccess.Ejecutar();
                }
                MessageBox.Show("FOLIOS DEL: " + folioini.ToString() + " AL " + foliofin.ToString() + " HAN SIDO DADOS DE BAJA");



            }
        }
    }
}
