using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid;
using DevExpress.Data;

namespace ValesOro
{
    public partial class Pagares : Common
    {
        public Pagares()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            GetDebitHistory();

           
        }

        void GetDebitHistory()
        {
            lDataAccess.SQL = String.Format(
            "SELECT * " +
            "FROM f_HistorialPagares({0})",
            Convert.ToInt32(lkeClientes.EditValue));

            gcHistorialPagares.DataSource = lDataAccess.Llena_Tabla();
        }

        private void Pagares_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'dsDatos.w_Clientes' Puede moverla o quitarla según sea necesario.
            this.w_ClientesTableAdapter.Fill(this.dsDatos.w_Clientes);

        }

        private void gvHistorialPagares_DoubleClick(object sender, EventArgs e)
        {

   
            DXMouseEventArgs ea = e as DXMouseEventArgs;
            GridView gv = sender as GridView;
            GridHitInfo info = gv.CalcHitInfo(ea.Location);

            if (info.InRow || info.InRowCell)
            {
                var row = gv.GetDataRow(info.RowHandle);
                var idPagare = row["idpagare"];

                //Periodos de Pago
                //lDataAccess.SQL = String.Format(
                //    "SELECT p.fecha, interes, pago, p.numpago, " +
                //    "(ISNULL(CAST(p.idrecibo AS VARCHAR), ' - ') +  " +
                //    "' - ' + (CAST(r.ultimamodificacion AS VARCHAR))) recibo" +
                //    " FROM pagaresperiodos p, recibosdetalle r " +
                //    "WHERE p.idpagare = {0} " +
                //    "AND r.idrecibo = p.idrecibo " +
                //    "GROUP BY r.ultimamodificacion, p.fecha, interes, p.pago, p.numpago, p.idrecibo",
                //Convert.ToInt32(idPagare));

                lDataAccess.SQL = String.Format("SELECT p.fecha, interes, pago, p.numpago, ISNULL(CAST(p.idrecibo AS VARCHAR), ' - ') recibo FROM pagaresperiodos p WHERE p.idpagare = {0}", Convert.ToInt32(idPagare));

                gcPeriodosPago.DataSource = lDataAccess.Llena_Tabla();

                //Detalle de Pagos
                lDataAccess.SQL = String.Format(
                "SELECT * " +
                "FROM f_PagosPagare({0})",
                Convert.ToInt32(idPagare));
                gcDetallePagos.DataSource = lDataAccess.Llena_Tabla();
            }
        }

        decimal capital = 0;
        private void gvDetallePagos_CustomSummaryCalculate(object sender, DevExpress.Data.CustomSummaryEventArgs e)
        {
            GridSummaryItem summary = e.Item as GridSummaryItem;
            if (summary.FieldName == "concepto")
            {
                if (e.SummaryProcess == CustomSummaryProcess.Start)
                {
                    capital = 0;
                }

                if (e.SummaryProcess == CustomSummaryProcess.Calculate)
                {
                    var row = gvDetallePagos.GetDataRow(e.RowHandle);
                    if (row["concepto"].Equals("CAPITAL"))
                    {
                        capital += Convert.ToDecimal(row["pago"]);
                    }
                }

                if (e.SummaryProcess == CustomSummaryProcess.Finalize)
                {
                    e.TotalValue = capital;
                    e.TotalValueReady = true;
                }
            }
        }

        private void GvHistorialPagares_RowStyle(object sender, RowStyleEventArgs e)
        {
            for (int i = 0; i <= gvHistorialPagares.RowCount - 1; i++)
            {

                if (gvHistorialPagares.GetRowCellValue(i, "status").ToString() == "C")
                {
                    
                    e.Appearance.BackColor = Color.Gray;
                    e.Appearance.BackColor2 = Color.Gray;
                }
                if (gvHistorialPagares.GetRowCellValue(i, "status").ToString() == "P")
                {
                 
                    e.Appearance.BackColor = Color.Green;
                    e.Appearance.BackColor2 = Color.Green;
                }
              
            }
        }

        private void GvPeriods_RowStyle(object sender, RowStyleEventArgs e)
        {
            for (int i = 0; i <= gvPeriods.RowCount - 1; i++)
            {
                string VALOR = gvPeriods.GetRowCellValue(i, "recibo").ToString();
                if (gvPeriods.GetRowCellValue(i, "recibo").ToString() != " - ")
                {
                    e.Appearance.BackColor = Color.Gray;
                    e.Appearance.BackColor2 = Color.Gray;
                }

            }

        }
    }
}
