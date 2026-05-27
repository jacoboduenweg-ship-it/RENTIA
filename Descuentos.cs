using DevExpress.XtraGrid.Columns;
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
    public partial class Descuentos : Common
    {
       

        public string numpagare;
        public string numpago;
        public string totalpago;
        public string comision;
        public int numdist;
        public int numquincenas;

        public Descuentos()
        {
            InitializeComponent();
        }

        private void RIReporte(int idpagare)
        {
            lDataAccess.SQL = String.Format("SELECT idpagare FROM pagares WHERE numpagare = {0}", idpagare);
            lDataAccess.Buscar_Primero();
            int idpagare2 = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);

            DataSet dsReporte = new DataSet("PeriodosPagoPagare");
            DataTable dt = new DataTable("DatosEncabezado");
            lDataAccess.SQL = String.Format(
                "SELECT p.iddistribuidor, d.numdistribuidor, d.nombre nombredistribuidor, d.nombresimple, p.numpagare idpagare, v.idvale, " +
                "    UPPER(FORMAT(p.fecha, 'dd-MMMM-yyyy', 'es-MX')) fecha, v.folio, " +
                "    UPPER(FORMAT(p.vencimiento, 'dd-MMMM-yyyy', 'es-MX')) vencimiento, p.prestamo, '' prestamoTexto, UPPER(p.usuario) usuario, p.realizoprestamo, CONCAT(RTRIM(p.serie), RTRIM(p.numpagare)) pagare, " +
                "    s.razonsocial, p.idcliente, c.nombre, c.domicilio, c.telefono, c.numidentificacion " +
                "FROM vales v, v_listadistribuidores d, pagares p, v_sucursales s, v_clientes c " +
                "WHERE v.idcliente = d.idcliente " +
                "AND v.idpagare = p.idpagare " +
                "AND p.idsucursal = s.idsucursal " +
                "AND p.idcliente = c.idcliente " +
                "AND p.numpagare = {0}",
                idpagare);

            dt = lDataAccess.Llena_Tabla();

            if (dt.Rows.Count > 0)
            {
                string NumATexto = EnLetrasMoneda(dt.Rows[0]["PRESTAMO"].ToString());
                dt.Rows[0]["PRESTAMOTEXTO"] = NumATexto;
            }
            dt.AcceptChanges();
            dsReporte.Tables.Add(dt);

            dt = new DataTable("PeriodosPagos");
            lDataAccess.SQL = String.Format(
                "SELECT numpago, " +
                "UPPER(FORMAT(fechapago, 'dd-MMMM-yyyy', 'es-MX')) fechapago, " +
                "pago, montoprestamototal, 0 saldo " +
                "FROM pagaresperiodos " +
                "WHERE idpagare = {0}",
                idpagare2);
            dt = lDataAccess.Llena_Tabla();

            var saldo = Convert.ToDecimal(dt.Rows[0]["MONTOPRESTAMOTOTAL"]);
            foreach (DataRow dr in dt.Rows)
            {
                saldo -= Convert.ToDecimal(dr["PAGO"]);
                dr["SALDO"] = saldo;
            }
            dt.AcceptChanges();

            dsReporte.Tables.Add(dt);
            dsReporte.AcceptChanges();

            Reportes.repPeriodosPagoPagare report = new Reportes.repPeriodosPagoPagare();
            report.DataSource = dsReporte;
            Imprimir(report);

            //dsReporte.WriteXmlSchema(@"..\..\Reportes\XML\ReportePagare3.xml");
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void Descuentos_Load(object sender, EventArgs e)
        {

            DataTable table = new DataTable();
            table.Columns.Add("Numero pagare", typeof(int));
            table.Columns.Add("Cantidad", typeof(decimal));
            table.Columns.Add("Concepto", typeof(string));
            table.Columns.Add("Numero de pago", typeof(string));

            


            int pagare = Convert.ToInt32(numpagare);

            lDataAccess.SQL = String.Format("SELECT idpagare FROM pagares WHERE numpagare = {0}",
                pagare);
            lDataAccess.Buscar_Primero();
            var idpagare = lDataAccess.Renglon["idpagare"];

            decimal capital = 0, interes = 0, difcapital = 0, pago = 0;

            pago = Convert.ToDecimal(totalpago);

            lDataAccess.SQL = String.Format("SELECT prestamo FROM pagaresdetalle WHERE idpagare = {0}",
                idpagare);
            lDataAccess.Buscar_Primero();
            decimal prestamo = Convert.ToDecimal(lDataAccess.Renglon["prestamo"]);

            lDataAccess.SQL = String.Format("SELECT SUM(cantidad) cantidadcapital FROM pagospagare WHERE idpagare = {0} AND concepto = 'CAPITAL'",
                idpagare);
            lDataAccess.Buscar_Primero();
            decimal capitaltotal = Convert.ToDecimal(lDataAccess.Renglon["cantidadcapital"]);

            



            if (capitaltotal < prestamo)
            {
                difcapital = prestamo - capitaltotal;
                if (difcapital > pago)
                {
                    capital = pago;
                }
                else
                {
                    capital = difcapital;
                    interes = pago - capital;
                }
            }
            else
            {
                capital = 0;
                interes = pago;
            }



            table.Rows.Add(pagare, Convert.ToDecimal(comision), "Comision", numpago);
            table.Rows.Add(pagare, Convert.ToDecimal(capital), "Capital", numpago);
            table.Rows.Add(pagare, Convert.ToDecimal(interes), "Interes", numpago);
            gcdescuentos.DataSource = table;

            lblcomision.Text = comision;
            lblcapital.Text = capital.ToString();
            lblinteres.Text = interes.ToString();
        }

      
        private void gcdescuentos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                lblcomision.Text = gvdesceuntos.GetRowCellValue(0, "Cantidad").ToString();
                lblcapital.Text = gvdesceuntos.GetRowCellValue(1, "Cantidad").ToString();
                lblinteres.Text = gvdesceuntos.GetRowCellValue(2, "Cantidad").ToString();
            }
        }

        private void btnaceptar_Click_1(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT dbo.f_NumRecibo() numrecibo";
            lDataAccess.Buscar_Primero();
            int NumRecibo = Convert.ToInt32(lDataAccess.Renglon["NUMRECIBO"]);

            lDataAccess.SQL = String.Format(
               "SELECT dbo.f_IdClienteDistribuidora({0}) idcliente",
               numdist
               );
            lDataAccess.Buscar_Primero();
            var IdClienteDistribuidora = lDataAccess.Renglon["IDCLIENTE"];

            lDataAccess.SQL = String.Format(
                       "INSERT INTO recibos(idempresa, idsucursal, numrecibo, fecha, idcliente, usuario, ultimamodificacion," +
                       "status, turno, idcaja, tipomovimiento) " +
                       "VALUES({0}, {1}, {2}, '{6}', {3}, '{4}', '{5}'," +
                       "'P', 1, 1, 'I');" +
                       "SELECT SCOPE_IDENTITY();",
                       IdEmpresa,
                       IdSucursal,
                       NumRecibo,
                       IdClienteDistribuidora,
                       User,
                       DateFormat(DateTime.Now),
                       DateFormat(DateTime.Now));

            lDataAccess.Ejecutar();

            lDataAccess.SQL = ("SELECT idrecibo FROM recibos ORDER BY idrecibo");

            lDataAccess.Buscar_Ultimo();

            var IdRecibo = lDataAccess.Renglon["idrecibo"];

            int pagare = Convert.ToInt32(numpagare);

            lDataAccess.SQL = String.Format("SELECT idpagare FROM pagares WHERE numpagare = {0}",
                pagare);
            lDataAccess.Buscar_Primero();
            var IdPagare = lDataAccess.Renglon["idpagare"];

            string concepto = "", mov = "", cantidad = "";
            int IVA = 0;

            int iddetalle = 1;
            for (int i = 0; i < gvdesceuntos.RowCount; i++)
            {

                if (i == 0)
                { concepto = "COMISION"; mov = "F"; cantidad = lblcomision.Text; }

                if (i == 1)
                { concepto = "CAPITAL"; mov = "P"; cantidad = lblcapital.Text; }

                if (i == 2)
                { concepto = "INTERES"; mov = "N"; IVA = 16; cantidad = lblinteres.Text; }

                lDataAccess.SQL = String.Format("INSERT INTO recibosdetalle(idrecibo, idempresa, idpagare, idsucursal, concepto, iva, cantidad, monto, descuento, cantidaddesc, " +
                                                        "movimiento, ultimamodificacion, iddetalle) " +
                                                        "VALUES ({0}, {1}, {2}, {3}, '{4}', {5}, 1, {6}, {7}, {8}, " +
                                                        "'{9}', GETDATE(), {10})",
                                                        IdRecibo,
                                                        IdEmpresa,
                                                        IdPagare,
                                                        IdSucursal,
                                                        concepto,
                                                        IVA,
                                                        Convert.ToDecimal(cantidad),
                                                        0,
                                                        0,
                                                        mov,
                                                        1,
                                                        iddetalle
                                                        );
                lDataAccess.Ejecutar();
                iddetalle++;

                lDataAccess.SQL = String.Format("SELECT pago FROM pagaresperiodos WHERE idpagare = {0} AND numpago = {1}",
                    IdPagare,
                    numpago);
                lDataAccess.Buscar_Primero();
                var pagomin = lDataAccess.Renglon["pago"];
                lDataAccess.SQL = String.Format(
                                            "INSERT INTO pagospagare(idempresa, idpagare, idsucursal, cantidad, descuento, cantidaddesc, " +
                                            "movimiento, usuario, idcaja, fecha, turno, tipomovimiento, iva, concepto, tipo, numrecibo, ultimamodificacion, " +
                                            "idcliente, numpago, fechapago, fechavencimiento, tipocomision, quincenas, pagooriginal) " +
                                            "VALUES ({0}, {1}, {2}, {3}, {4}, {5}, " +
                                            "'{6}', '{7}', 1, '{17}', 1, 'I', {8}, '{9}', 'P', {16}, GETDATE(), " +
                                            "{10}, {11}, '{17}', '{12}', '{13}', {14}, {15})",
                                            IdEmpresa,
                                            IdPagare,
                                            IdSucursal,
                                            Convert.ToDecimal(cantidad),
                                            0,
                                            0,
                                            mov,
                                            User,
                                            IVA,
                                            concepto,
                                            IdClienteDistribuidora,
                                            numpago,
                                            DateTimeFormat(DateTime.Now),
                                            'C',
                                            numquincenas,
                                            pagomin,
                                            NumRecibo,
                                            DateTimeFormat(DateTime.Now
                                            )
                                            );
                lDataAccess.Ejecutar();

                lDataAccess.SQL = String.Format(
                                           "UPDATE pagaresperiodos " +
                                           "SET idrecibo = {0}," +
                                           
                                           "WHERE idpagare = {1} " +
                                           "AND numpago = {2}",
                                           IdRecibo,
                                           IdPagare,
                                           numpago
                                           );
                lDataAccess.Ejecutar();

            }


            MessageBox.Show("Pago guardado con exito.", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RIReporte(Convert.ToInt32(numpagare));
            this.Close();

        }
    }
}
