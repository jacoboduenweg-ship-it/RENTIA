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
    public partial class Bobeda : Common
    {
        public Bobeda()
        {
            InitializeComponent();
        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
        }

        private void btnreporte_Click(object sender, EventArgs e)
        {

        }

     
        private void Bobeda_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT saldoboveda, fecha " +
                                           "FROM boveda " +
                                           "WHERE status = 'S'" +
                                           "ORDER BY fecha";
            lDataAccess.Buscar_Ultimo();

            decimal saldo = Convert.ToDecimal(lDataAccess.Renglon["saldoboveda"]);
            lblsaldoactual.Text = saldo.ToString("C");
        }

        private void btnbuscar_Click_1(object sender, EventArgs e)
        {

            if (rdbbovedamasdias.Checked == true)
            {
                lDataAccess.SQL = String.Format("SELECT idmovimiento, " +
                                                            "fecha, " +
                                                            "cantidad, " +
                                                            "concepto, " +
                                                            "saldoboveda, " +
                                                            "usuario  " +
                                                            "FROM boveda " +
                                                            "WHERE " +
                                                            "status = 'S' " +
                                                            "AND movimiento = 'I' " +
                                                            "AND fecha BETWEEN '{0}' AND '{1}'",
                                                            DateFormat(fechaini.Value),
                                                            DateFormat(fechafin.Value));
                dgvingresos.DataSource = lDataAccess.Llena_Tabla();

                lDataAccess.SQL = String.Format("SELECT idmovimiento, " +
                                                            "fecha, " +
                                                            "cantidad, " +
                                                            "concepto, " +
                                                            "saldoboveda, " +
                                                            "usuario  " +
                                                            "FROM boveda " +
                                                            "WHERE " +
                                                            "status = 'S' " +
                                                            "AND movimiento = 'E' " +
                                                            "AND fecha BETWEEN '{0}' AND '{1}'",
                                                            DateFormat(fechaini.Value),
                                                            DateFormat(fechafin.Value));
                dgvegresos.DataSource = lDataAccess.Llena_Tabla();







                decimal totalingreso = 0;
                decimal totalegresos = 0;

                for (int i = 0; i < dgvingresos.Rows.Count - 1; i++)
                {

                    totalingreso += Convert.ToDecimal(dgvingresos[2, i].Value);
                }
                for (int i = 0; i < dgvegresos.Rows.Count - 1; i++)
                {


                    dgvegresos[2, i].Value = Convert.ToDecimal(dgvegresos[2, i].Value) * -1;
                    totalegresos += Convert.ToDecimal(dgvegresos[2, i].Value) * -1;
                }
                lblingresostotal.Text = totalingreso.ToString("C");
                lblegresostotal.Text = (totalegresos * -1).ToString("C");
            }





            if (rdbcajamasdias.Checked == true)
            {
                lDataAccess.SQL = String.Format("SELECT fecha FECHA, " +
                                              "concepto CONCEPTO, " +
                                              "usuario USUARIO, " +
                                              "cantidad CANTIDAD, " +
                                              "ROUND(ISNULL(descuento, 0.00), 2) DESCUENTO, " +
                                              "ISNULL(cantidaddesc, 0.00) CANTIDAD_DESC, " +
                                              "cantidad TOTAL, " +
                                              "ISNULL(iva, 0.00) IVA, " +
                                              "cantidad TOTAL_A_PAGAR " +
                                              "FROM pagos " +
                                              "WHERE movimiento = 'M' " +
                                              "AND fecha BETWEEN '{0}' AND '{1}'",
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
                                  "AND fecha BETWEEN '{0}' AND '{1}'",
                                  DateFormat(fechaini.Value),
                                  DateFormat(fechafin.Value));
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

            }

        }

        private void btnreporte_Click_1(object sender, EventArgs e)
        {

            if (rdbcajamasdias.Checked == true)
            {
                ReporteBobeda reportebobeda = new ReporteBobeda();





                for (int i = 0; i < dgvingresos.Rows.Count - 1; i++)
                {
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


            if (rdbbovedamasdias.Checked == true)
            {
                ReporteCaja reporteCaja = new ReporteCaja();

                if (dgvingresos.Rows.Count != 1)
                {



                    for (int i = 0; i < dgvingresos.Rows.Count - 1; i++)
                    {
                        Datoscajas datoscajas = new Datoscajas();
                        //reporteCaja.datoscaja.Clear();

                        datoscajas.fechaini = (DateTime)fechaini.Value;
                        datoscajas.fechafin = (DateTime)fechafin.Value;

                        datoscajas.fechaingreso = (DateTime)dgvingresos.Rows[i].Cells[1].Value;
                        datoscajas.cantidadingreso = (decimal)dgvingresos.Rows[i].Cells[2].Value;
                        datoscajas.conceptoingreso = (string)dgvingresos.Rows[i].Cells[3].Value;
                        datoscajas.saldobovedaingreso = (decimal)dgvingresos.Rows[i].Cells[4].Value;
                        datoscajas.usuarioingreso = (string)dgvingresos.Rows[i].Cells[5].Value;

                        datoscajas.saldofinalingreso = (string)lblingresostotal.Text;
                        reporteCaja.datoscaja.Add(datoscajas);

                    }
                }
                if (dgvegresos.Rows.Count != 1)
                {



                    for (int i = 0; i < dgvegresos.Rows.Count - 1; i++)
                    {
                        datoscajaegreso datoscajas2 = new datoscajaegreso();
                        //reporteCaja.datoscaja.Clear();

                        datoscajas2.fechaini = (DateTime)fechaini.Value;
                        datoscajas2.fechafin = (DateTime)fechafin.Value;

                        datoscajas2.fechaegreso = (DateTime)dgvegresos.Rows[i].Cells[1].Value;
                        datoscajas2.cantidadegreso = (decimal)dgvegresos.Rows[i].Cells[2].Value;
                        datoscajas2.conceptoegreso = (string)dgvegresos.Rows[i].Cells[3].Value;
                        datoscajas2.saldobovedaegreso = (decimal)dgvegresos.Rows[i].Cells[4].Value;
                        datoscajas2.usuarioegreso = (string)dgvegresos.Rows[i].Cells[5].Value;

                        datoscajas2.saldofinalegreso = (string)lblegresostotal.Text;
                        reporteCaja.datoscajaegreso.Add(datoscajas2);
                    }
                }
                reporteCaja.Show();

            }

        }

        private void btnbuscar2_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format("SELECT idmovimiento, " +
                                           "fecha, " +
                                           "cantidad, " +
                                           "concepto, " +
                                           "saldoboveda, " +
                                           "usuario  " +
                                           "FROM boveda " +
                                           "WHERE fecha = '{0}'" +
                                           "AND status = 'S'",
                                           DateFormat(fecha.Value));
            dgvundia.DataSource = lDataAccess.Llena_Tabla();
            lDataAccess.Buscar_Primero();
            decimal saldoinicial = Convert.ToDecimal(lDataAccess.Renglon["saldoboveda"]);
            lblinicial.Text = String.Format("{0:c}", saldoinicial);
            lDataAccess.Buscar_Ultimo();
            decimal saldofinal = Convert.ToDecimal(lDataAccess.Renglon["saldoboveda"]);
            lblfinal.Text = String.Format("{0:c}", saldofinal);
            lblfecha.Text = DateFormat(fecha.Value);
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            ReporteIngresoEgreso reporteIngresoEgreso = new ReporteIngresoEgreso();
            DatosIngresosEgresos datosIngresosEgresos = new DatosIngresosEgresos();

            datosIngresosEgresos.fecha = (DateTime)fecha.Value;
            datosIngresosEgresos.saldoini = (string)lblinicial.Text;
            datosIngresosEgresos.saldofin = (string)lblfinal.Text;

            reporteIngresoEgreso.datosIngresosEgresos.Add(datosIngresosEgresos);
            reporteIngresoEgreso.Show();
        }

        private void btnguardaringreso_Click(object sender, EventArgs e)
        {
            string movimiento = "";
            DateTime fecha = DateTime.Now;
            decimal saldo = 0;

            if (rdbingreso.Checked == true)
            {
                movimiento = "I";
            }
            if (rdbegreso.Checked == true)
            {
                movimiento = "E";
            }





            lDataAccess.SQL = "SELECT saldoboveda, fecha " +
                                        "FROM boveda " +
                                        "WHERE status = 'S'" +
                                        "ORDER BY fecha";
            lDataAccess.Buscar_Ultimo();
            if (lDataAccess.Renglon == null || lDataAccess.Renglon["saldoboveda"] is DBNull)
            {
                saldo = 0;

            }
            else
            {
                saldo = Convert.ToDecimal(lDataAccess.Renglon["saldoboveda"]);
            }

            if (rdbingreso.Checked == true)
            {
                saldo += Convert.ToDecimal(txtcantidad.Text);
            }
            if (rdbegreso.Checked == true)
            {
                saldo -= Convert.ToDecimal(txtcantidad.Text);
            }
            lDataAccess.SQL = String.Format("INSERT INTO boveda (idempresa, idsucursal, " +
                                            "idpago, cantidad, movimiento, usuario, " +
                                            "fecha, concepto, ultimamodificacion, saldoboveda, status) " +
                                            "VALUES ({0}, {1}, {2}, {3}, '{4}', '{5}', '{6}', '{7}', '{8}', {9}, " +
                                            "'{10}')",
                                             IdEmpresa,
                                             IdSucursal,
                                             0,
                                             Convert.ToDecimal(txtcantidad.Text),
                                             movimiento,
                                             UserName,
                                             DateFormat(DateTime.Now),
                                             txtconcepto.Text,
                                             DateFormat(DateTime.Now),
                                             saldo,
                                             "S"
                                             );
            lDataAccess.Ejecutar();

            lDataAccess.SQL = "SELECT saldoboveda, fecha " +
                                           "FROM boveda " +
                                           "WHERE status = 'S'" +
                                           "ORDER BY fecha";
            lDataAccess.Buscar_Ultimo();

            saldo = Convert.ToDecimal(lDataAccess.Renglon["saldoboveda"]);
            lblsaldoactual.Text = saldo.ToString("C");

            MessageBox.Show("Movimiento guardado con exito.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);


            lDataAccess.SQL = "SELECT idmovimiento FROM boveda";
            lDataAccess.Buscar_Ultimo();
            var idmov = lDataAccess.Renglon["idmovimiento"];



            movimientobobeda movimientobobeda = new movimientobobeda();
            DatosMovimientos datosMovimientos = new DatosMovimientos();

            datosMovimientos.cantidad = (decimal)Convert.ToDecimal(txtcantidad.Text);
            datosMovimientos.concepto = (string)txtconcepto.Text;
            datosMovimientos.fecha = (DateTime)DateTime.Now;
            if (rdbegreso.Checked == true)
            {
                datosMovimientos.movimiento = (string)"EGRESO";
                datosMovimientos.movtitulo = (string)"EGRESO";
            }
            if (rdbingreso.Checked == true)
            {
                datosMovimientos.movimiento = (string)"INGRESO";
                datosMovimientos.movtitulo = (string)"INGRESO";
            }
            datosMovimientos.usuario = (string)UserName;
            datosMovimientos.idmovimiento = (int)Convert.ToInt32(idmov);

            movimientobobeda.DatosMovimientos.Add(datosMovimientos);
            movimientobobeda.Show();



            txtcantidad.Text = "";
            txtconcepto.Text = "";
        }
    }
}
