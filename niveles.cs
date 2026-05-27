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
    public partial class niveles : Common
    {
        public niveles()
        {
            InitializeComponent();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            int id = 0, orden = 0;
            string nivel = "";

            for(int i = 0; i < dgvniveles.Rows.Count - 1; i++)
            {
                nivel = dgvniveles[1, i].Value.ToString();
                orden = Convert.ToInt32(dgvniveles[2, i].Value);
                id = Convert.ToInt32(dgvniveles[0, i].Value);

                lDataAccess.SQL = String.Format("UPDATE niveles SET nivel = '{0}', orden = {1} WHERE idnivel = {2}", nivel, orden, id);
                lDataAccess.Ejecutar();

                MessageBox.Show("Campos modificados.");
            }

            
        }

        private void Niveles_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT idnivel, nivel, orden FROM niveles";
            dgvniveles.DataSource = lDataAccess.Llena_Tabla();

            dgvniveles.Columns[0].ReadOnly = true;
        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {

            lDataAccess.SQL = String.Format("INSERT INTO niveles(nivel, orden) VALUES('{0}', {1})", txtnivel.Text, Convert.ToInt32(txtorden.Text));
            lDataAccess.Ejecutar();

            MessageBox.Show("Nivel agregado.");
        }
    }
}
