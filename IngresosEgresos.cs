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
    public partial class IngresosEgresos : Common
    {
        public IngresosEgresos()
        {
            InitializeComponent();
        }

        private void Btnbuscar_Click(object sender, EventArgs e)
        {


            lDataAccess.SQL = String.Format("SELECT p.fecha FECHA, " +
                                             "p.concepto CONCEPTO, " +
                                             "p.usuario USUARIO, " +
                                             "p.cantidad CANTIDAD, " +
                                             "ROUND(ISNULL(descuento, 0.00), 2) DESCUENTO, " +
                                             "ISNULL(cantidaddesc, 0.00) CANTIDAD_DESC, " +
                                             "p.cantidad TOTAL, " +
                                             "ISNULL(p.iva, 0.00) IVA, " +
                                             "p.cantidad TOTAL_A_PAGAR," +
                                             "s.razonsocial Sucursal " +
                                             "FROM pagos p, sucursales s " +
                                             "WHERE movimiento = 'M' AND " +
                                             "p.idsucursal = s.idsucursal " +
                                             "AND p.fecha BETWEEN '{0}' AND '{1}'",
                                             DateFormat(fechaini.Value),
                                             DateFormat(fechafin.Value));
            dgvingresos.DataSource = lDataAccess.Llena_Tabla();

            lDataAccess.SQL = String.Format("SELECT fecha FECHA, " +
                              "concepto CONCEPTO, " +
                              "usuario USUARIO, " +
                              "cantidad CANTIDAD, " +
                              "ISNULL(descuento, 0.00) DESCUENTO, " +
                              "ISNULL(cantidaddesc, 0.00) CANTIDAD_DESC, " +
                              "cantidad TOTAL, " +
                              "ISNULL(iva, 0.00) IVA, " +
                              "cantidad TOTAL_A_PAGAR " +
                              "FROM pagos " +
                              "WHERE movimiento = 'E' " +
                              "AND idsucursal = {2}" +
                                          "AND fecha BETWEEN '{0}' AND '{1}'",
                                          DateFormat(fechaini.Value),
                                          DateFormat(fechafin.Value),
                                          IdSucursal);
            dgvegresos.DataSource = lDataAccess.Llena_Tabla();

            decimal totalingreso = 0;
            decimal totalegresos = 0;

            for (int i = 0; i < dgvingresos.Rows.Count - 1; i++)
            {

                totalingreso += Convert.ToDecimal(dgvingresos[8, i].Value);
            }
            for (int i = 0; i < dgvegresos.Rows.Count - 1; i++)
            {


                dgvegresos[8, i].Value = Convert.ToDecimal(dgvegresos[8, i].Value) * -1;
                totalegresos += Convert.ToDecimal(dgvegresos[8, i].Value) * -1;
            }
            lblingresostotal.Text = totalingreso.ToString("C");
            lblegresostotal.Text = totalegresos.ToString("C");


            dgvingresos.Sort(dgvingresos.Columns[9], ListSortDirection.Ascending);

        }
        public int egresos = 0;
        public int ingresos = 0;
        private void Btnreporte_Click(object sender, EventArgs e)
        {


            ReporteBobeda reportebobeda = new ReporteBobeda();





            for (int i = 0; i < dgvingresos.Rows.Count - 1; i++)
            {
                ingresos = 1;
                DatosBobeda datosbobeda = new DatosBobeda();

                datosbobeda.fechaini = (DateTime)fechaini.Value;
                datosbobeda.fechafin = (DateTime)fechafin.Value;
                datosbobeda.sumatotalingreso = (string)lblingresostotal.Text;
                datosbobeda.sumatotalegreso = (string)lblegresostotal.Text;
                datosbobeda.fechapagoingreso = (DateTime)dgvingresos.Rows[i].Cells[0].Value;
                datosbobeda.conceptoingreso = (string)dgvingresos.Rows[i].Cells[1].Value;
                datosbobeda.usuarioingreso = (string)dgvingresos.Rows[i].Cells[2].Value;
                datosbobeda.cantidadingreso = (decimal)dgvingresos.Rows[i].Cells[3].Value;
                datosbobeda.descuentoingreso = (decimal)dgvingresos.Rows[i].Cells[4].Value;
                datosbobeda.cantdescingreso = (decimal)dgvingresos.Rows[i].Cells[5].Value;
                datosbobeda.totalingreso = (decimal)dgvingresos.Rows[i].Cells[6].Value;
                datosbobeda.ivaingreso = (decimal)dgvingresos.Rows[i].Cells[7].Value;
                datosbobeda.totalpagaringreso = (decimal)dgvingresos.Rows[i].Cells[8].Value;


                reportebobeda.datosBobeda.Add(datosbobeda);
                //reportebobeda.datosBobeda.Add(datosbobeda);

            }

            for (int i = 0; i < dgvegresos.Rows.Count - 1; i++)
            {
                egresos = 1;
                DatosBobeda datosbobeda = new DatosBobeda();

                datosbobeda.fechaini = (DateTime)fechaini.Value;
                datosbobeda.fechafin = (DateTime)fechafin.Value;
                datosbobeda.sumatotalingreso = (string)lblingresostotal.Text;
                datosbobeda.sumatotalegreso = (string)lblegresostotal.Text;


                datosbobeda.fechapagoegreso = (DateTime)dgvegresos.Rows[i].Cells[0].Value;
                datosbobeda.conceptoegreso = (string)dgvegresos.Rows[i].Cells[1].Value;
                datosbobeda.usuarioegreso = (string)dgvegresos.Rows[i].Cells[2].Value;
                datosbobeda.cantidadegreso = (decimal)dgvegresos.Rows[i].Cells[3].Value;
                datosbobeda.descuentoegreso = (decimal)dgvegresos.Rows[i].Cells[4].Value;
                datosbobeda.cantdescegreso = (decimal)dgvegresos.Rows[i].Cells[5].Value;
                datosbobeda.totalegreso = (decimal)dgvegresos.Rows[i].Cells[6].Value;
                datosbobeda.ivaegreso = (decimal)dgvegresos.Rows[i].Cells[7].Value;
                datosbobeda.totalpagaregreso = (decimal)dgvegresos.Rows[i].Cells[8].Value;


                reportebobeda.datosBobeda.Add(datosbobeda);
                //reportebobeda.datosBobeda.Add(datosbobeda);

            }

            reportebobeda.Show();
        }
    }
}
