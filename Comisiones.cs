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
   
    public partial class Comisiones : Common
    {
      
        int idcominsion = 0;
        public Comisiones()
        {
            InitializeComponent();
        }

        private void Comisiones_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT idcomision, diaini, comision, diafin, tipo, orden FROM comisiones";
            dgvcomisiones.DataSource = lDataAccess.Llena_Tabla();
        }

        private void Btnreporte_Click(object sender, EventArgs e)
        {
           

                lDataAccess.SQL = string.Format("SELECT idcomision FROM comisiones WHERE idcomision = {0}", idcominsion);
                lDataAccess.Buscar_Primero();
                int idcomision = Convert.ToInt32(lDataAccess.Renglon["idcomision"]);

                lDataAccess.SQL = String.Format("UPDATE comisiones SET diaini = {0}, comision = {1}, tipo = '{2}', diafin = {3}, orden = {4} WHERE idcomision = {5}", Convert.ToInt32(txtini.Text), Convert.ToDecimal(txtcomision.Text), txtorden.Text, Convert.ToInt32(txtfin.Text), Convert.ToInt32(txttipo.Text), idcomision);
                lDataAccess.Ejecutar();

            lDataAccess.SQL = "SELECT idcomision, diaini, comision, diafin, tipo, orden FROM comisiones";
            dgvcomisiones.DataSource = lDataAccess.Llena_Tabla();

            MessageBox.Show("Comisones actualziadas con exito");
           
        }

        private void Dgvcomisiones_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void Dgvcomisiones_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtcomision.Text = dgvcomisiones.CurrentRow.Cells["comision"].Value.ToString();
            txtfin.Text = dgvcomisiones.CurrentRow.Cells["diafin"].Value.ToString();
            txtini.Text = dgvcomisiones.CurrentRow.Cells["diaini"].Value.ToString();
            txtorden.Text = dgvcomisiones.CurrentRow.Cells["tipo"].Value.ToString();
            txttipo.Text = dgvcomisiones.CurrentRow.Cells["orden"].Value.ToString();
           
            idcominsion = Convert.ToInt32(dgvcomisiones.CurrentRow.Cells["idcomision"].Value.ToString());

            txtcomision.ReadOnly = false;
            txtfin.ReadOnly = false;
            txtini.ReadOnly = false;
            txtorden.ReadOnly = false;
            txttipo.ReadOnly = false;
        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {
            txtcomision.Text = "";
            txtfin.Text = "";
            txtini.Text = "";
            txtorden.Text = "";
            txttipo.Text = "";
        
        }
    }
}
