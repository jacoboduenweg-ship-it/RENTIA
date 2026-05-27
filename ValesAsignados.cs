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
    public partial class ValesAsignados : Common
    {
        public ValesAsignados()
        {
            InitializeComponent();
        }

        private void ValesAsignados_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT ISNULL(CONVERT(varchar(1000), numdistribuidor), 0) " +
                              "+ ' - ' + ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') " +
                              "+ ' ' + ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') " +
                              "nombrecompleto FROM clientes " +
                              "WHERE tipocliente = 'D' AND idcliente <> 8 ORDER BY numdistribuidor";
            listdist.DisplayMember = "nombrecompleto";
            listdist.DataSource = lDataAccess.Llena_Tabla();
        }

        private void Listdist_SelectedValueChanged(object sender, EventArgs e)
        {
            dgv2.Rows.Clear();

            string idcliente = listdist.Text;
            string[] idsep;
            idsep = idcliente.Split(' ');
            int iddist = Convert.ToInt32(idsep[0]);

            lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE numdistribuidor = {0}", iddist);

            lDataAccess.Buscar_Primero();


            int id = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);


            lDataAccess.SQL = String.Format("SELECT fecha FROM vales WHERE idcliente = {0} GROUP BY fecha"
                                            , id);

            dgvfolios.DataSource = lDataAccess.Llena_Tabla();
            int folioini = 0;
            int foliofin = 0;

            for (int i = 0; i < dgvfolios.Rows.Count - 1; i++)
            {
               
                
                DateTime fechas = Convert.ToDateTime(dgvfolios[0, i].Value);

                lDataAccess.SQL = String.Format("SELECT folio FROM vales WHERE idcliente = {0} AND fecha = '{1}'", id, DateFormat(fechas));
                lDataAccess.Buscar_Primero();
                folioini = Convert.ToInt32(lDataAccess.Renglon["folio"]);

                lDataAccess.Buscar_Ultimo();
                foliofin = Convert.ToInt32(lDataAccess.Renglon["folio"]);

                dgv2.Rows.Insert(0, folioini + " - " + foliofin, DateFormat(fechas));
            }

            //dgvfolios.Rows.Clear();
            dgv2.Sort(dgv2.Columns["fecha"], ListSortDirection.Descending);
        }

 
    }
}
