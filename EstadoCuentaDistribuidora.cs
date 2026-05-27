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
    public partial class EstadoCuentaDistribuidora : Common
    {
        DataSet dsEstadoCuenta;
        DataSet dsReporte = new DataSet("PeriodosPagoPagare");

        public EstadoCuentaDistribuidora()
        {
            InitializeComponent();
        }

        private void EstadoCuentaDistribuidora_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsDatos.v_listadistribuidores' table. You can move, or remove it, as needed.
            this.v_listadistribuidoresTableAdapter.Fill(this.dsDatos.v_listadistribuidores);

            dateFechaCorte.EditValue = DateTime.Now;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dsEstadoCuenta = new DataSet("EstadoDeCuenta");
            DataTable dtDatosEncabezado = CreaEstructuraDatosEncabezado();
            DataRow drDatosEncabezado = dtDatosEncabezado.NewRow();

            var numDistribuidora = Convert.ToInt32(lueDistribuidora.EditValue);
            drDatosEncabezado["DatosDistribuidora"] = lueDistribuidora.Text;
            var fechaCorte = dateFechaCorte.DateTime;
            drDatosEncabezado["Fecha"] = fechaCorte;

            DataRow dr = LimiteDeCredito(numDistribuidora);
            lblLimiteCredito.Text = String.Format("{0:c}", dr == null ? 0 : dr["CREDITO"]);
            drDatosEncabezado["LimiteCredito"] = dr["CREDITO"];

            dr = CreditoDisponible(numDistribuidora);
            lblCreditoDisponible.Text = String.Format("{0:c}", dr == null ? 0 : dr["CREDITODISPONIBLE"]);
            drDatosEncabezado["CreditoDisponible"] = dr["CREDITODISPONIBLE"];

            dtDatosEncabezado.Rows.Add(drDatosEncabezado);
            dtDatosEncabezado.AcceptChanges();
            dsEstadoCuenta.Tables.Add(dtDatosEncabezado);

            gcPagos.DataSource = ObtenerDiasDePago(numDistribuidora, fechaCorte);

            DataTable dt = EstadoDeCuentaClientes(numDistribuidora, fechaCorte);
            MarcarDescuentoOMora(ref dt);
            gcPrestamosClientes.DataSource = dt;
            dsEstadoCuenta.Tables.Add(dt);

            DataTable dtPersonales = EstadoDeCuentaPersonales(numDistribuidora, fechaCorte);
            MarcarDescuentoOMora(ref dtPersonales);
            gcPrestamosPersonales.DataSource = dtPersonales;
            dsEstadoCuenta.Tables.Add(dtPersonales);
            dsEstadoCuenta.AcceptChanges();
        }

        private void MarcarDescuentoOMora(ref DataTable dt)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if (Convert.ToDateTime(dr["FECHAPAGO"]).CompareTo(fechaPago) == 0 || Convert.ToDateTime(dr["FECHAPAGO"]).CompareTo(fechaPago) == 1)
                    dr["TIPO"] = "DESC";
                else
                    dr["TIPO"] = "MORA";
            }
            dt.AcceptChanges();
        }

        private DataRow LimiteDeCredito(int numDistribuidora)
        {
            lDataAccess.SQL = String.Format(
                "SELECT dbo.f_CreditoDistribuidora({0}) credito",
                numDistribuidora
                );
            lDataAccess.Buscar_Primero();
            return lDataAccess.Renglon;
        }

        private DataRow CreditoDisponible(int numDistribuidora)
        {
            lDataAccess.SQL = String.Format(
                "SELECT dbo.f_CreditoDisponible({0}) creditodisponible",
                numDistribuidora
                );
            lDataAccess.Buscar_Primero();
            return lDataAccess.Renglon;
        }

        private DataTable EstadoDeCuentaPersonales(int ipNumDistribuidora, DateTime ipFechaCorte)
        {
            lDataAccess.SQL = String.Format(
                "SELECT v.idcliente, d.nombre, v.idpagare, p.numpagare pagare, v.folio vale, s.razonsocial sucursal, " +
                "    p.idcliente, c.nombre AS nombrecliente, p.fecha, p.vencimiento, dbo.f_NumQuincenas(v.idpagare) numquincenas, " +
                "    pp.numpago, pd.prestamo, ROUND(p.prestamo, 0) AS 'totalprestamo', " +
                "    ROUND(ISNULL(dbo.f_Pagado_NumPago(pp.numpago, v.idpagare), 0), 0) pagado, dbo.f_Saldo_NumPago(pp.numpago, v.idpagare) saldo, dbo.f_PagoMinimo(v.idpagare) 'pagominimo', " +
                "    pp.fechapago, ' ' tipo " +
                "FROM vales v, " +
                "    pagares p, " +
                "    v_listadistribuidores d, " +
                "    w_clientes c, " +
                "    pagaresdetalle pd, " +
                "    sucursales s, " +
                "    pagaresperiodos pp " +
                "WHERE v.idpagare = p.idpagare " +
                "AND v.idcliente = c.idcliente " +
                "AND v.idcliente = d.idcliente " +
                "AND p.idcliente = c.idcliente " +
                "AND p.idpagare = pd.idpagare " +
                "AND p.status     IN('P', 'D') " +
                "AND d.numdistribuidor = {0} " +
                "AND p.serie = s.serie " +
                "AND pp.idpagare = v.idpagare " +
                "AND pp.fechapago <= '{1}' " +
                "AND pp.idrecibo IS NULL " +
                "ORDER BY numdistribuidor, folio",
                ipNumDistribuidora,
                DateTimeFormat(ipFechaCorte)
                );

            return lDataAccess.Llena_Tabla();
        }

        private DataTable EstadoDeCuentaClientes(int ipNumDistribuidora, DateTime ipFechaCorte)
        {
            lDataAccess.SQL = String.Format(
                "SELECT v.idcliente, d.nombre, v.idpagare, p.numpagare pagare, v.folio vale, s.razonsocial sucursal, " +
                "    p.idcliente, c.nombre AS nombrecliente, p.fecha, p.vencimiento, dbo.f_NumQuincenas(v.idpagare) numquincenas, " +
                "    pp.numpago, pd.prestamo, ROUND(p.prestamo, 0) AS 'totalprestamo', " +
                "    ROUND(ISNULL(dbo.f_Pagado_NumPago(pp.numpago, v.idpagare), 0), 0) pagado, dbo.f_Saldo_NumPago(pp.numpago, v.idpagare) saldo, dbo.f_PagoMinimo(v.idpagare) 'pagominimo', " +
                "    pp.fechapago, ' ' tipo " +
                "FROM vales v, " +
                "    pagares p, " +
                "    v_listadistribuidores d, " +
                "    v_clientes c, " +
                "    pagaresdetalle pd, " +
                "    sucursales s, " +
                "    pagaresperiodos pp " +
                "WHERE v.idpagare = p.idpagare " +
                "AND v.idcliente = p.iddistribuidor " +
                "AND v.idcliente = d.idcliente " +
                "AND p.idcliente = c.idcliente " +
                "AND p.idpagare = pd.idpagare " +
                "AND p.status     IN('P', 'D') " +
                "AND d.numdistribuidor = {0} " +
                "AND p.serie = s.serie " +
                "AND pp.idpagare = v.idpagare " +
                "AND pp.fechapago <= '{1}' " +
                "AND pp.idrecibo IS NULL " +
                "ORDER BY numdistribuidor, folio ",
                ipNumDistribuidora,
                DateTimeFormat(ipFechaCorte)
                );

            return lDataAccess.Llena_Tabla();
        }

        DateTime fechaPago;
        private DataTable ObtenerDiasDePago(int ipNumDistribuidora, DateTime ipFechaCorte)
        {
            DataTable dtDiasComision = CrearTablaComisiones();
            try
            {
                ObtenerFechaPago(ipNumDistribuidora, ipFechaCorte);

                lDataAccess.SQL = String.Format(
                    "SELECT dbo.f_PagoTotal({0}, '{1}') pagototal",
                    ipNumDistribuidora,
                    DateFormat(fechaPago)
                    );
                lDataAccess.Buscar_Primero();
                var pagoTotal = Convert.ToDouble(lDataAccess.Renglon["PAGOTOTAL"] is DBNull ? 0 : lDataAccess.Renglon["PAGOTOTAL"]);

                lDataAccess.SQL = String.Format(
                    "SELECT dbo.f_PagoPersonal({0}, '{1}') pago_personal",
                    ipNumDistribuidora,
                    DateFormat(fechaPago)
                    );
                lDataAccess.Buscar_Primero();
                var PagoPersonal = Convert.ToDouble(lDataAccess.Renglon == null || lDataAccess.Renglon["PAGO_PERSONAL"] is DBNull ? 0 : lDataAccess.Renglon["PAGO_PERSONAL"]);

                lDataAccess.SQL = "SELECT * FROM comisiones ORDER BY orden";
                DataTable dtComisiones = lDataAccess.Llena_Tabla();

                DateTime fechaPagoComisiones = new DateTime();//, fechaInicio = new DateTime();
                if (EsDomingoOFestivo(fechaPago))
                {
                    fechaPagoComisiones = fechaPago.AddDays(-1);
                }
                else
                {
                    fechaPagoComisiones = fechaPago;
                }

                //fechaInicio = fechaPagoComisiones;
                foreach (DataRow dr in dtComisiones.Rows)
                {
                    string strDias = string.Empty;
                    DataRow drDiasComision = dtDiasComision.NewRow();

                    DateTime dateNuevaFecha = fechaPagoComisiones;
                    for (int i = Convert.ToInt16(dr["diaini"]); i <= Convert.ToInt16(dr["diafin"]); i++)
                    {
                        dateNuevaFecha = fechaPagoComisiones.AddDays(i);
                        if (EsDomingoOFestivo(dateNuevaFecha))
                        {
                            fechaPagoComisiones = fechaPagoComisiones.AddDays(1);
                            //fechaInicio = fechaInicio.AddDays(1);
                            i--;
                            continue;
                        }

                        if (dr["TIPO"].ToString().Equals("C"))
                        {
                            if (string.IsNullOrEmpty(strDias))
                                strDias = String.Format("{0}", dateNuevaFecha.ToString("dd MMMM"));
                            else
                                strDias += String.Format(", {0}", dateNuevaFecha.ToString("dd MMMM"));
                        }
                        else if (dr["TIPO"].ToString().Equals("P"))
                        {
                            strDias = String.Format("del {0} en adelante", dateNuevaFecha.ToString("dd MMMM"));
                            break;
                        }
                    }
                    //fechaPagoComisiones = fechaInicio;

                    drDiasComision["DIAS"] = strDias;
                    if (dr["TIPO"].ToString().Equals("C"))
                    {
                        drDiasComision["PORCENTAJE"] = String.Format("-{0}%", dr["COMISION"]);
                    }
                    else if (dr["TIPO"].ToString().Equals("P"))
                    {
                        drDiasComision["PORCENTAJE"] = String.Format("+{0}%", dr["COMISION"]);
                    }

                    var porcentaje = Convert.ToDouble(dr["COMISION"]);
                    var pagoComision = 0.0;
                    var totalComision = 0.0;
                    if (dr["TIPO"].ToString().Equals("C"))
                    {
                        pagoComision = pagoTotal * (1 - porcentaje / 100);
                    }
                    else if (dr["TIPO"].ToString().Equals("P"))
                    {
                        pagoComision = pagoTotal * (1 + porcentaje / 100);
                    }

                    totalComision = pagoComision - pagoTotal;
                    drDiasComision["COMISION"] = String.Format("{0:c}", totalComision);
                    drDiasComision["PAGO_CLIENTES"] = String.Format("{0:c}", pagoComision);
                    drDiasComision["PAGO_PERSONAL"] = String.Format("{0:c}", PagoPersonal);
                    drDiasComision["PAGO_TOTAL"] = String.Format("{0:c}", pagoComision + PagoPersonal);

                    dtDiasComision.Rows.Add(drDiasComision);
                    dtDiasComision.AcceptChanges();
                }
            }
            catch { }

            dsEstadoCuenta.Tables.Add(dtDiasComision);
            return dtDiasComision;
        }

        private void ObtenerFechaPago(int ipNumDistribuidora, DateTime ipFechaCorte)
        {
            lDataAccess.SQL = String.Format(
                                "SELECT dbo.f_fechaPago({0}, '{1}') fecha",
                                ipNumDistribuidora,
                                DateFormat(ipFechaCorte)
                                );
            lDataAccess.Buscar_Primero();
            fechaPago = Convert.ToDateTime(lDataAccess.Renglon["FECHA"]);
        }

        private DataTable CrearTablaComisiones()
        {
            DataTable dt = new DataTable("Comisiones");
            DataColumn dcDias = new DataColumn("DIAS", typeof(System.String));
            DataColumn dcPorcentaje = new DataColumn("PORCENTAJE", typeof(System.String));
            DataColumn dcTotalComision = new DataColumn("COMISION", typeof(System.String));
            DataColumn dcPagoClientes = new DataColumn("PAGO_CLIENTES", typeof(System.String));
            DataColumn dcPagoPersonal = new DataColumn("PAGO_PERSONAL", typeof(System.String));
            DataColumn dcPagoTotal = new DataColumn("PAGO_TOTAL", typeof(System.String));

            dt.Columns.AddRange(new DataColumn[] { dcDias, dcPorcentaje, dcTotalComision, dcPagoClientes, dcPagoPersonal, dcPagoTotal });
            return dt;
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            GenerarReporteEstadoDeCuenta();
        }

        private void GenerarReporteEstadoDeCuenta()
        {
            Imprimir(typeof(Reportes.repEstadoDeCuentaDistribuidora), dsEstadoCuenta);
            //Reportes.repEstadoDeCuentaDistribuidora report = new Reportes.repEstadoDeCuentaDistribuidora();
            //report.DataSource = dsEstadoCuenta;

            //Reporteador r = new Reporteador(report);
            //r.Show();
            //dsEstadoCuenta.WriteXmlSchema(@"..\..\Reportes\XML\ReporteEstadoDeCuenta4.XML");
        }

        private void GenerarReporte(int IdPagare)
        {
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
                "AND v.idpagare = {0}",
                IdPagare);

            dt = lDataAccess.Llena_Tabla();

            if(dt.Rows.Count > 0)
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
                IdPagare);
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

        public DataTable CreaEstructuraDatosEncabezado() {
            DataTable dt = new DataTable("DatosEncabezado");
            DataColumn dcDatosDistribuidora = new DataColumn("DatosDistribuidora", typeof(String));
            DataColumn dcLimiteCredito = new DataColumn("LimiteCredito", typeof(Double));
            DataColumn dcCreditoDisponible = new DataColumn("CreditoDisponible", typeof(Double));
            DataColumn dcFecha = new DataColumn("Fecha", typeof(DateTime));
            dt.Columns.AddRange(new DataColumn[] {
                dcDatosDistribuidora,
                dcLimiteCredito,
                dcCreditoDisponible,
                dcFecha});

            return dt;
        }

        private void btnImprimirEdoCta_Click(object sender, EventArgs e)
        {
            var idPagare = gvPrestamosClientes.GetDataRow(gvPrestamosClientes.GetSelectedRows()[0])["IDPAGARE"];
            GenerarReporte((int)idPagare);
        }

        private void btnRecibosIndividuales_Click(object sender, EventArgs e)
        {
            //Reportes.repRecibosIndividuales report = new Reportes.repRecibosIndividuales();
            //report.DataSource = dsEstadoCuenta;
            //Imprimir(report);
            Imprimir(typeof(Reportes.repRecibosIndividuales), dsEstadoCuenta);
        }
    }
}
