using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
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
    public partial class Colonias : Common
    {
        public Colonias()
        {
            InitializeComponent();
        }

        private void Colonias_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsDatos.colonias' table. You can move, or remove it, as needed.
            this.coloniasTableAdapter.Fill(this.dsDatos.colonias);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            ColumnView v = (ColumnView)gcColonias.FocusedView;
            if (!(v.PostEditor() && v.UpdateCurrentRow())) return;

            try
            {
                coloniasTableAdapter.Update(dsDatos.colonias);
                MessageBox.Show("Cambios guardados de forma exitosa", "COLONIAS", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void gvColonias_InitNewRow(object sender, DevExpress.XtraGrid.Views.Grid.InitNewRowEventArgs e)
        {
            GridView gv = sender as GridView;
            var maxIdColonia = dsDatos.colonias.Max(id => id.idcolonia);
            gv.SetRowCellValue(e.RowHandle, gv.Columns[4], IdEmpresa);
            gv.SetRowCellValue(e.RowHandle, gv.Columns[5], DateTime.Now);
            gv.SetRowCellValue(e.RowHandle, gv.Columns[0], (maxIdColonia + 1));
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea borrar los datos del registro seleccionado?", "BORRAR REGISTRO", MessageBoxButtons.YesNo) !=
              DialogResult.Yes)
                return;

            try
            {
                gvColonias.DeleteRow(gvColonias.FocusedRowHandle);
                coloniasTableAdapter.Update(dsDatos.colonias);

                MessageBox.Show("Registro Borrado de forma exitosa", "REGISTRO ELIMINADO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
