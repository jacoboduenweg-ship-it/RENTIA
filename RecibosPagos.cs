using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ValesOro
{
    public partial class RecibosPagos : Common
    {
        DataSet dsReciboPago;
        DataTable dtDatosEncabezado;
        Dictionary<string, string> TipoPago = new Dictionary<string, string>() { { "F", "COMISION" }, { "N", "INTERES" }, { "P", "CAPITAL" } };
        decimal totalValue = 0;
        int selected = 0;
        DateTime fechaCorte;
        DateTime fechaPago;
        String NumRecibo;

        DateTime fechanuevapago;

        private object IdPagare { get; set; }
        private int NumDistribuidora { get; set; }

        public RecibosPagos()
        {
            InitializeComponent();
        }

        private void RecibosPagos_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'dsDatos.v_listadistribuidores' Puede moverla o quitarla según sea necesario.
            this.v_listadistribuidoresTableAdapter.Fill(this.dsDatos.v_listadistribuidores);

            dateFechaCorte.EditValue = DateTime.Now;
            dateFechaPago.EditValue = DateTime.Now;
        }

        private void btnCargarDatos_Click(object sender, EventArgs e)
        {
            

            splashScreenManager1.ShowWaitForm();
            dsReciboPago = new DataSet("ReciboDePago");

            dtDatosEncabezado = CreaEstructuraDatosEncabezado();
            DataRow drDatosEncabezado = dtDatosEncabezado.NewRow();

            NumDistribuidora = Convert.ToInt32(lueDistribuidora.EditValue);
            drDatosEncabezado["DatosDistribuidora"] = lueDistribuidora.Text;

            fechanuevapago = dateFechaCorte.DateTime;
       


            fechaCorte = dateFechaCorte.DateTime;
            drDatosEncabezado["Fecha"] = dateFechaPago.DateTime;

            DataRow dr = LimiteDeCredito(NumDistribuidora);
            //lblLimiteCredito.Text = String.Format("{0:c}", dr == null ? 0 : dr["CREDITO"]);
            drDatosEncabezado["LimiteCredito"] = dr["CREDITO"];

            dr = CreditoDisponible(NumDistribuidora);
            //lblCreditoDisponible.Text = String.Format("{0:c}", dr == null ? 0 : dr["CREDITODISPONIBLE"]);
            drDatosEncabezado["CreditoDisponible"] = dr["CREDITODISPONIBLE"];

            dtDatosEncabezado.Rows.Add(drDatosEncabezado);
            dtDatosEncabezado.AcceptChanges();
            //dsReciboPago.Tables.Add(dtDatosEncabezado);

            ObtenerFechaPago(NumDistribuidora, fechaCorte);
            //gcPrestamosClientes.DataSource = ObtenerDiasDePago(numDistribuidora, fechaCorte);



            DataTable dt = EstadoDeCuentaClientes(NumDistribuidora, fechaCorte);
            MarcarDescuentoOMora(ref dt);
            gcPrestamosClientes.DataSource = dt;
            //dsReciboPago.Tables.Add(dt);
           


            splashScreenManager1.CloseWaitForm();
            gvPrestamosClientes.SelectAll();
            CalcularDiferenciaTotalAPagar();
        }

        private void MarcarDescuentoOMora(ref DataTable dt)
        {
            int cantidadDias = 0;
            string desc_mora = string.Empty;

            foreach (DataRow dr in dt.Rows)
            {
                string idcl = "";
                lDataAccess.SQL = String.Format("SELECT idsucursal FROM sucursales WHERE razonsocial = '{0}'", dr[5].ToString());
                lDataAccess.Buscar_Primero();
                string idsuc = lDataAccess.Renglon["idsucursal"].ToString();

                lDataAccess.SQL = String.Format("SELECT idcliente FROM pagares WHERE numpagare = {0} AND idsucursal = {1} AND fecha > '2020-05-08'", Convert.ToInt32(dr[3]), idsuc);
                lDataAccess.Buscar_Primero();
                int cliente1 = 0;

                if (lDataAccess.Renglon == null || lDataAccess.Renglon["idcliente"] is DBNull)
                {

                }
                else
                {
                    cliente1 = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);
                    lDataAccess.SQL = String.Format("SELECT tipocliente FROM clientes WHERE idcliente = {0}", cliente1);
                    lDataAccess.Buscar_Primero();


                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["tipocliente"] is DBNull)
                    {
                        idcl = "NO DIST.";
                    }
                    else
                    {
                        idcl = lDataAccess.Renglon["tipocliente"].ToString();
                    }

                    lDataAccess.SQL = String.Format("SELECT tipocliente FROM clientes WHERE idcliente = {0}", cliente1);
                    lDataAccess.Buscar_Primero();


                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["tipocliente"] is DBNull)
                    {
                        idcl = "NO DIST.";
                    }
                    else
                    {
                        idcl = lDataAccess.Renglon["tipocliente"].ToString();
                    }
                }

       



              
                    cantidadDias = (fechaCorte - Convert.ToDateTime(dr["FECHAPAGO"])).Days;

                //cantidadDias++;
                foreach (DateTime date in EachDay(Convert.ToDateTime(dr["FECHAPAGO"]), fechaCorte))
                {
                    if (EsDomingoOFestivo(date))
                        cantidadDias--;
                }
                dr["DIAS"] = cantidadDias;

                lDataAccess.SQL = String.Format(
                    "SELECT * FROM comisiones " +
                    "WHERE {0} BETWEEN diaini AND diafin",
                    cantidadDias
                    );
                lDataAccess.Buscar_Primero();
                double comision = Convert.ToDouble(lDataAccess.Renglon["COMISION"]);

                double total_desc_mora = Convert.ToDouble(dr["PAGOMINIMO"]) * (comision / 100);
                dr["TOTALDESCMORA"] = total_desc_mora;

                double total_pagar = 0;

                DateTime FECHA = Convert.ToDateTime(dr["FECHAPAGO"]);
                DateTime FECHA2 = fechaPago;

                if (Convert.ToDateTime(dr["FECHAPAGO"]).CompareTo(fechaPago) == 0 || Convert.ToDateTime(dr["FECHAPAGO"]).CompareTo(fechaPago) == 1)
                {
                    if(idcl == "D")
                    {
                        desc_mora = String.Format("DESC - {0}%", 0);
                        total_pagar = Convert.ToDouble(dr["PAGOMINIMO"]);
                    }
                    else
                    {
                        desc_mora = String.Format("DESC - {0}%", comision);
                        total_pagar = Convert.ToDouble(dr["PAGOMINIMO"]) - total_desc_mora;
                    }
                    
                }
                else
                {
                    if(idcl == "D")
                    {
                        desc_mora = String.Format("MORA - {0}%", 0);
                        total_pagar = Convert.ToDouble(dr["PAGOMINIMO"]);
                    }
                    else
                    {
                        desc_mora = String.Format("MORA - {0}%", comision);
                        total_pagar = Convert.ToDouble(dr["PAGOMINIMO"]) + total_desc_mora;
                    }
                    
                }
                dr["TOTALPAGAR"] = total_pagar;
                dr["TIPO"] = desc_mora;
            
            }
            dt.AcceptChanges();
        }

        public DataTable CreaEstructuraDatosEncabezado()
        {
            DataTable dt = new DataTable("DatosEncabezado");
            DataColumn dcDatosDistribuidora = new DataColumn("DatosDistribuidora", typeof(String));
            DataColumn dcLimiteCredito = new DataColumn("LimiteCredito", typeof(Double));
            DataColumn dcCreditoDisponible = new DataColumn("CreditoDisponible", typeof(Double));
            DataColumn dcFecha = new DataColumn("Fecha", typeof(DateTime));
            DataColumn dcSucursal = new DataColumn("Sucursal", typeof(String));
            dt.Columns.AddRange(new DataColumn[] {
                dcDatosDistribuidora,
                dcLimiteCredito,
                dcCreditoDisponible,
                dcFecha,
                dcSucursal
            });

            return dt;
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

        private DataTable EstadoDeCuentaClientes(int ipNumDistribuidora, DateTime ipFechaCorte)
        {
            DateTime fechacien = ipFechaCorte.AddDays(-100);

            lDataAccess.SQL = String.Format(
                "SELECT v.idcliente, d.nombre, v.idpagare, p.numpagare pagare, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) vale, " +
                "s.razonsocial sucursal, p.idcliente, c.nombre AS nombrecliente, p.fecha, p.vencimiento, " +
                "dbo.f_NumQuincenas(v.idpagare) numquincenas, pp.numpago, pd.prestamo, " +
                "ROUND(p.prestamo, 0) AS 'totalprestamo', ROUND(ISNULL(dbo.f_Pagado_NumPago(pp.numpago, v.idpagare), 0), 0) " +
                "pagado, dbo.f_Saldo_NumPago(pp.numpago, v.idpagare) saldo, " +
                "dbo.f_PagoMinimo(v.idpagare, pp.numpago) 'pagominimo', pp.fechapago, ' ' tipo, 0 dias, 0.0 totaldescmora, " +
                "0.0 totalpagar FROM vales v, pagares p, v_listadistribuidores d, w_clientes c, " +
                "pagaresdetalle pd, sucursales s, pagaresperiodos pp WHERE v.idpagare = p.idpagare " +
                "AND v.idcliente = d.idcliente AND p.idcliente = c.idcliente AND p.idpagare = pd.idpagare " +
                "AND p.status IN('P', 'D') AND d.numdistribuidor = {0} AND p.idsucursal = s.idsucursal " +
                "AND pp.idpagare = v.idpagare AND pp.fechapago <= '{1}' AND pp.fechapago >= '{2}' " +
                "AND pp.idrecibo IS NULL AND p.tipopagare IS NULL " +
                "UNION " +
                "SELECT v.idcliente, d.nombre, v.idpagare, " +
                "p.numpagare pagare, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) vale, s.razonsocial sucursal, p.idcliente, c.nombre AS nombrecliente, " +
                "p.fecha, p.vencimiento, dbo.f_NumQuincenas(v.idpagare) numquincenas, pp.numpago, pd.prestamo, " +
                "ROUND(p.prestamo, 0) AS 'totalprestamo', " +
                "ROUND(ISNULL(dbo.f_Pagado_NumPago(pp.numpago, v.idpagare), 0), 0) pagado, " +
                "dbo.f_Saldo_NumPago(pp.numpago, v.idpagare) saldo, dbo.f_PagoMinimo(v.idpagare, pp.numpago) 'pagominimo', " +
                "pp.fechapago, ' ' tipo, 0 dias, 0.0 totaldescmora, 0.0 totalpagar FROM valesvirtuales v, pagares p, " +
                "v_listadistribuidores d, w_clientes c, pagaresdetalle pd, sucursales s, pagaresperiodos pp W" +
                "HERE v.idpagare = p.idpagare AND v.iddist = d.idcliente AND p.idcliente = c.idcliente " +
                "AND p.idpagare = pd.idpagare AND p.status IN('P', 'D') AND d.numdistribuidor = {0} " +
                "AND p.idsucursal = s.idsucursal AND pp.idpagare = v.idpagare AND pp.fechapago <= '{1}' " +
                "AND pp.fechapago >= '{2}'AND pp.idrecibo IS NULL ORDER BY vale",
                ipNumDistribuidora,
                DateTimeFormat(ipFechaCorte),
                DateTimeFormat(fechacien)
                );

            return lDataAccess.Llena_Tabla();
        }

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

                foreach (DataRow dr in dtComisiones.Rows)
                {
                    string strDias = string.Empty;
                    DataRow drDiasComision = dtDiasComision.NewRow();
                    for (int i = Convert.ToInt16(dr["diaini"]); i <= Convert.ToInt16(dr["diafin"]); i++)
                    {
                        DateTime dateNuevaFecha = fechaPago.AddDays(i);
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
                    if (dr["TIPO"].ToString().Equals("C"))
                    {
                        pagoComision = pagoTotal * (1 - porcentaje / 100);
                    }
                    else if (dr["TIPO"].ToString().Equals("P"))
                    {
                        pagoComision = pagoTotal * (1 + porcentaje / 100);
                    }
                    drDiasComision["PAGO_CLIENTES"] = String.Format("{0:c}", pagoComision);
                    drDiasComision["PAGO_PERSONAL"] = String.Format("{0:c}", PagoPersonal);
                    drDiasComision["PAGO_TOTAL"] = String.Format("{0:c}", pagoComision + PagoPersonal);

                    dtDiasComision.Rows.Add(drDiasComision);
                    dtDiasComision.AcceptChanges();
                }
            }
            catch { }

            dsReciboPago.Tables.Add(dtDiasComision);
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
            if (lDataAccess.Renglon == null || lDataAccess.Renglon["FECHA"] is DBNull) //Vale sin usar o sin asignar
            {
                MessageBox.Show("Todavia no hay pagos generados, cargue otra fecha porfavor.");
            }
            else
            {
                fechaPago = Convert.ToDateTime(lDataAccess.Renglon["FECHA"]);
            }
                
        }

        private DataTable CrearTablaComisiones()
        {
            DataTable dt = new DataTable("Comisiones");
            DataColumn dcDias = new DataColumn("DIAS", typeof(System.String));
            DataColumn dcPorcentaje = new DataColumn("PORCENTAJE", typeof(System.String));
            DataColumn dcPagoClientes = new DataColumn("PAGO_CLIENTES", typeof(System.String));
            DataColumn dcPagoPersonal = new DataColumn("PAGO_PERSONAL", typeof(System.String));
            DataColumn dcPagoTotal = new DataColumn("PAGO_TOTAL", typeof(System.String));

            dt.Columns.AddRange(new DataColumn[] { dcDias, dcPorcentaje, dcPagoClientes, dcPagoPersonal, dcPagoTotal });
            return dt;
        }

        private void spinPagado_EditValueChanged(object sender, EventArgs e)
        {
            CalcularDiferenciaTotalAPagar();
        }

        private void CalcularDiferenciaTotalAPagar()
        {

            decimal sumTotal = Convert.ToDecimal(gvPrestamosClientes.Columns["totalpagar"].SummaryItem.SummaryValue);
            decimal diferencia = sumTotal - spinPagado.Value;
            spinFaltante.Value = diferencia;
        }

        private void spinPagado_MouseUp(object sender, MouseEventArgs e)
        {
            spinPagado.SelectAll();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (spinFaltante.Value > 0)
            {
                MessageBox.Show("No se puede aplicar el pago.\nVerifique el faltante o excedente de pago", "Pagos de Distribuidoras", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int[] selectedRows = gvPrestamosClientes.GetSelectedRows();
            if (selectedRows.Count() <= 0)
            {
                MessageBox.Show("No hay ningún pagaré seleccionado para aplicar pago.\nVerifique y seleccione los pagos correspondientes", "Pagos de Distribuidoras", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lDataAccess.SQL = "SELECT dbo.f_NumRecibo() numrecibo";
            lDataAccess.Buscar_Primero();
            NumRecibo = lDataAccess.Renglon["NUMRECIBO"].ToString();

            lDataAccess.SQL = String.Format(
                "SELECT dbo.f_IdClienteDistribuidora({0}) idcliente",
                NumDistribuidora
                );
            lDataAccess.Buscar_Primero();
            var IdClienteDistribuidora = lDataAccess.Renglon["IDCLIENTE"];






            for (int i = 0; i < selectedRows.Length; i++)
            {




                int index = selectedRows[i];
                if (index >= 0)
                {
                    var row = gvPrestamosClientes.GetDataRow(index);
                    IdPagare = row["idpagare"];
                    var numpago = row["numpago"];
                    lDataAccess.SQL = String.Format("SELECT idrecibo FROM pagaresperiodos WHERE idpagare = {0} AND numpago = {1}", IdPagare, numpago);
                    lDataAccess.Buscar_Primero();
                    var result = lDataAccess.Renglon["idrecibo"];

                    if (String.IsNullOrEmpty(result.ToString()))
                    {
                       
                        #region - GUARDAR PAGO -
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
                        DateFormat(/*DateTime.Now*/dateFechaPago.DateTime)
                    );

                        var IdRecibo = lDataAccess.EjecutarScalar();
                        int idDetalle = 1;

                        for (int j = 0; j < selectedRows.Length; j++)
                        {
                            index = selectedRows[j];
                            if (index >= 0)
                            {
                                row = gvPrestamosClientes.GetDataRow(index);
                                IdPagare = row["idpagare"];

                                decimal prestamo = Convert.ToDecimal(row["prestamo"]);
                                decimal totalDescMora = Convert.ToDecimal(row["totaldescmora"]);
                                decimal totalPagar = Convert.ToDecimal(row["totalpagar"]);

                                lDataAccess.SQL = String.Format(
                                    "SELECT dbo.f_CapitalPagadoPagare({0}) capitalpagado",
                                    row["idpagare"]);
                                lDataAccess.Buscar_Primero();
                                decimal capitalPagado = Convert.ToDecimal(lDataAccess.Renglon["capitalpagado"]);

                                decimal capital = 0, interes = 0, comision = 0, diferenciaCapitales = 0;

                                comision = totalDescMora;
                                if (capitalPagado < prestamo)
                                {
                                    diferenciaCapitales = prestamo - capitalPagado;
                                    if (diferenciaCapitales > totalPagar)
                                        capital = totalPagar;
                                    else
                                    {
                                        capital = diferenciaCapitales;
                                        interes = totalPagar - capital;
                                    }
                                }
                                else
                                {
                                    capital = 0;
                                    interes = totalPagar;
                                }

                                decimal cantidad = 0;
                                decimal IVA = 0;
                                foreach (var s in TipoPago)
                                {
                                    if (s.Key.Equals("F"))
                                    {
                                        cantidad = totalDescMora;
                                        IVA = 0;
                                    }
                                    else if (s.Key.Equals("P"))
                                    {
                                        cantidad = capital;
                                        IVA = 0;
                                    }
                                    else if (s.Key.Equals("N"))
                                    {
                                        cantidad = interes;

                                        lDataAccess.SQL = String.Format(
                                            "SELECT dbo.f_IVA({0}) iva",
                                            IdSucursal
                                            );
                                        lDataAccess.Buscar_Primero();
                                        IVA = Convert.ToDecimal(lDataAccess.Renglon["IVA"]);
                                    }

                                    lDataAccess.SQL = String.Format(
                                       "select idcliente from pagares where idpagare = {0}", IdPagare);
                                    lDataAccess.Buscar_Primero();
                                    int idclient = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

                                    lDataAccess.SQL = String.Format(
                                        "INSERT INTO recibosdetalle(idrecibo, idempresa, idpagare, idsucursal, concepto, iva, cantidad, monto, descuento, cantidaddesc, " +
                                        "movimiento, ultimamodificacion, iddetalle) " +
                                        "VALUES ({0}, {1}, {2}, {3}, '{4}', {5}, 1, {6}, {7}, {8}, " +
                                        "'{9}', GETDATE(), {10})",
                                        IdRecibo,
                                        IdEmpresa,
                                        IdPagare,
                                        IdSucursal,
                                        s.Value,
                                        IVA,
                                        cantidad,
                                        0,
                                        0,
                                        s.Key,
                                        idDetalle
                                        );
                                    lDataAccess.Ejecutar();

                                    idDetalle++;

                                    lDataAccess.SQL = String.Format(
                                        "INSERT INTO pagospagare" +
                                        "(idempresa, " +
                                        "idpagare, " +
                                        "idsucursal, " +
                                        "cantidad, " +
                                        "descuento, " +
                                        "cantidaddesc, " +
                                        "movimiento, " +
                                        "usuario, " +
                                        "idcaja, " +
                                        "fecha, " +
                                        "turno, " +
                                        "tipomovimiento, " +
                                        "iva, " +
                                        "concepto, " +
                                        "tipo, " +
                                        "numrecibo, " +
                                        "ultimamodificacion, " +
                                        "idcliente, " +
                                        "numpago, " +
                                        "fechapago, " +
                                        "fechavencimiento, " +
                                        "tipocomision, " +
                                        "quincenas, " +
                                        "pagooriginal) " +
                                        "VALUES ({0}, " +
                                        "{1}, " +
                                        "{2}, " +
                                        "{3}, " +
                                        "{4}, " +
                                        "{5}, " +
                                        "'{6}', " +
                                        "'{7}', " +
                                        "1, " +
                                        "'{17}', " +
                                        "1, " +
                                        "'I', " +
                                        "{8}, " +
                                        "'{9}', " +
                                        "'P', " +
                                        "{16}," +
                                        " GETDATE(), " +
                                        "{10}, " +
                                        "{11}, " +
                                        "'{17}', " +
                                        "'{12}', " +
                                        "'{13}', " +
                                        "{14}, " +
                                        "{15})",
                                 /*0*/  IdEmpresa,
                                 /*1*/  IdPagare,
                                 /*2*/  IdSucursal,
                                 /*3*/  cantidad,
                                 /*4*/  0,
                                 /*5*/  0,
                                 /*6*/  s.Key,
                                 /*7*/  User,
                                 /*8*/  IVA,
                                 /*9*/  s.Value,
                                 /*10*/ idclient,
                                 /*11*/ row["numpago"],
                                 /*12*/ DateTimeFormat(Convert.ToDateTime(row["fechapago"])),
                                 /*13*/ 'C',
                                 /*14*/ row["numquincenas"],
                                 /*15*/ row["pagominimo"],
                                 /*16*/ NumRecibo,
                                 /*17*/ DateTimeFormat(DateTime.Now/*dateFechaPago.DateTime*/)
                                        );
                                    lDataAccess.Ejecutar();

                                    lDataAccess.SQL = String.Format(
                                        "UPDATE pagaresperiodos " +
                                        "SET idrecibo = {0} " +
                                        "WHERE idpagare = {1} " +
                                        "AND numpago = {2}",
                                        IdRecibo,
                                        IdPagare,
                                        row["numpago"]
                                        );
                                    lDataAccess.Ejecutar();



                                    //if (gvPrestamosClientes.GetRowCellValue(i, "numpago").ToString() == gvPrestamosClientes.GetRowCellValue(i, "numquincenas").ToString())
                                    //{
                                    //    lDataAccess.SQL = String.Format("UPDATE pagares SET status = 'C' WHERE idpagare = {0}", IdPagare);
                                    //    lDataAccess.Ejecutar();
                                    //}










                                }
                            }
                        }


                        MessageBox.Show("La información del pago realizado se guardó con éxito", "PAGOS Y ABONOS", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        btnImprimir.Enabled = true;

                        #endregion
                        break;
                    }
                    else
                    {
                        MessageBox.Show("Hay uno o varios pagares que ya fueron registrados sus pagos");
                        break;
                    }



                }
            }
            int numpagare = 0;
            int idpagare2 = 0;
            int numpago2 = 0;
            int quincenas = 0;
            int sucur = 0;
            
            for (int i = 0; i < selectedRows.Length; i++)
            {
                int index = selectedRows[i];
                if (index >= 0)
                {
                    var row = gvPrestamosClientes.GetDataRow(index);
                    numpagare = Convert.ToInt32(row["idpagare"]);
                    numpago2 = Convert.ToInt32(row["numpago"]);
                    quincenas = Convert.ToInt32(row["numquincenas"]);

                    //numpagare = Convert.ToInt32(gvPrestamosClientes.GetRowCellValue(i, "pagare"));


                    //if(selectedRows)
                    if (numpago2 == quincenas)
                    {

                        lDataAccess.SQL = String.Format("SELECT idsucursal FROM pagares WHERE idpagare = {0}", numpagare);
                        lDataAccess.Buscar_Primero();
                        sucur = Convert.ToInt32(lDataAccess.Renglon["idsucursal"]);



                        lDataAccess.SQL = String.Format("SELECT idpagare FROM pagares WHERE idpagare = {0} AND idsucursal = {1}", numpagare, sucur);
                        lDataAccess.Buscar_Primero();
                        idpagare2 = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);


                        lDataAccess.SQL = String.Format("UPDATE pagares SET status = 'C' WHERE idpagare = {0}", idpagare2);
                        lDataAccess.Ejecutar();

                        //MessageBox.Show("pagare en el ultimo pago" + numpagare.ToString());

                    }
                }
            }



        }

        private void gvPrestamosClientes_CustomSummaryCalculate(object sender, DevExpress.Data.CustomSummaryEventArgs e)
        {
            GridSummaryItem summary = e.Item as GridSummaryItem;
            if (summary.FieldName == "totalpagar")
            {
                if (e.SummaryProcess == CustomSummaryProcess.Start)
                {
                    totalValue = 0;
                    selected = 0;
                }

                if (e.SummaryProcess == CustomSummaryProcess.Calculate)
                {
                    if (gvPrestamosClientes.IsRowSelected(e.RowHandle))
                    {
                        totalValue += Convert.ToDecimal(e.FieldValue);
                        selected++;
                    }
                }

                if (e.SummaryProcess == CustomSummaryProcess.Finalize)
                {
                    e.TotalValue = totalValue;
                    e.TotalValueReady = true;
                }
            }

            if (summary.FieldName == "vale")
            {
                if (e.SummaryProcess == CustomSummaryProcess.Start)
                {
                    selected = 0;
                }

                if (e.SummaryProcess == CustomSummaryProcess.Calculate)
                {
                    if (gvPrestamosClientes.IsRowSelected(e.RowHandle))
                    {
                        selected++;
                    }
                }

                if (e.SummaryProcess == CustomSummaryProcess.Finalize)
                {
                    e.TotalValue = selected;
                    e.TotalValueReady = true;
                }
            }
        }

        private void gvPrestamosClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            gvPrestamosClientes.UpdateSummary();
            CalcularDiferenciaTotalAPagar();
        }

        private void spinFaltante_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = sender as SpinEdit;
            if (spin.Value > 0)
            {
                spin.Properties.Appearance.ForeColor = Color.Red;
                lblDiferencia.Text = "FALTANTE EN PESOS:";
            }
            else
            {
                spin.Properties.Appearance.ForeColor = Color.Black;
                lblDiferencia.Text = "CAMBIO EN PESOS:";
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {

            lDataAccess.SQL = String.Format("SELECT numrecibo FROM recibos");
            lDataAccess.Buscar_Ultimo();
            var numrecibo = lDataAccess.Renglon["numrecibo"];

            lDataAccess.SQL = String.Format("SELECT idcliente FROM recibos WHERE numrecibo = {0}",
                                            Convert.ToInt32(numrecibo));
            lDataAccess.Buscar_Primero();
            int iddist = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

            lDataAccess.SQL = String.Format("SELECT numdistribuidor FROM clientes WHERE idcliente = {0}", iddist);
            lDataAccess.Buscar_Primero();
            int numdist = Convert.ToInt32(lDataAccess.Renglon["numdistribuidor"]);


            ObtenerDatosEncabezado(numrecibo.ToString(), numdist);
            ObtenerDatosDetalleRecibo(numrecibo.ToString());
            
            Imprimir(typeof(Reportes.repReciboPago), dsReciboPago);
            //dsReciboPago.WriteXmlSchema(@"..\..\Reportes\XML\ReporteReciboPago7.XML");

            btnImprimir.Enabled = false;

            gcPrestamosClientes.DataSource = null;
        }

        private void ObtenerDatosDetalleRecibo(string ipNumRecibo)
        {

            SqlCommand comm = new SqlCommand();
            //Aumentamos a 2 minutos el tiempo de espera de la ejecución
            comm.CommandTimeout = 300;

            lDataAccess.SQL = String.Format(
                            "SELECT pp.idpagare, pp.usuario ,numrecibo, pp.fechavencimiento, p.numpagare, v.folio vale, " +
                            "pd.prestamo, c.nombre cliente, " +
                            "CAST(numpago AS VARCHAR) + ' DE ' + CAST(dbo.f_NumQuincenas(pp.idpagare) AS VARCHAR) numpago, " +
                            "dbo.f_TextoDescMora(numrecibo, pp.idpagare) tipo, " +
                            "dbo.f_ComisionRecibo(numrecibo, pp.idpagare) cantidad, " +
                            "(ISNULL(dbo.f_CapitalRecibo(numrecibo, pp.idpagare), 0) + ISNULL(dbo.f_InteresRecibo(numrecibo, pp.idpagare), 0)) pago " +

                            "FROM pagospagare pp, vales v, pagares p, w_clientes c, pagaresdetalle pd " +
                            "WHERE numrecibo = {0} " +
                            "AND pp.idpagare = v.idpagare " +
                            "AND pp.idpagare = p.idpagare " +
                            "AND pp.idpagare = v.idpagare " +
                            "AND p.idcliente = c.idcliente " +
                            "AND pp.idpagare = pd.idpagare " +
                            "UNION " +
                            "SELECT pp.idpagare, pp.usuario ,numrecibo, pp.fechavencimiento, p.numpagare, v.folio vale, pd.prestamo, c.nombre cliente, CAST(numpago AS VARCHAR) + ' DE ' + CAST(dbo.f_NumQuincenas(pp.idpagare) AS VARCHAR) numpago, dbo.f_TextoDescMora(numrecibo, pp.idpagare) tipo, dbo.f_ComisionRecibo(numrecibo, pp.idpagare) cantidad, (dbo.f_CapitalRecibo(numrecibo, pp.idpagare) + dbo.f_InteresRecibo(numrecibo, pp.idpagare)) pago FROM pagospagare pp, valesvirtuales v, pagares p, w_clientes c, pagaresdetalle pd " +
                            "WHERE numrecibo = {0} AND pp.idpagare = v.idpagare AND pp.idpagare = p.idpagare AND pp.idpagare = v.idpagare AND p.idcliente = c.idcliente AND pp.idpagare = pd.idpagare " +
                            "GROUP BY pp.idpagare, numrecibo, fechavencimiento, numpagare, folio, numpago, nombre, pd.prestamo, pp.usuario " +
                            "ORDER BY numpagare",
                            ipNumRecibo

                            );

          


             DataTable dt = lDataAccess.Llena_Tabla();
            dt.TableName = "DatosDetalleRecibo";
            //dsReciboPago.Tables.Add(dt);

            //dt = dt.Copy();
            dsReciboPago.Tables.Add(dt);
        }

        private void btnReimprimirRecibos_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format("SELECT idcliente FROM recibos WHERE numrecibo = {0}",
                                            Convert.ToInt32(txtNumRecibo.Text));
            lDataAccess.Buscar_Primero();
            int iddist = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

            lDataAccess.SQL = String.Format("SELECT numdistribuidor FROM clientes WHERE idcliente = {0}", iddist);
            lDataAccess.Buscar_Primero();
            int numdist = Convert.ToInt32(lDataAccess.Renglon["numdistribuidor"]);

            dsReciboPago = new DataSet("ReciboDePago");
            ObtenerDatosEncabezado(txtNumRecibo.Text, numdist);
            ObtenerDatosDetalleRecibo(txtNumRecibo.Text);

            dsReciboPago.AcceptChanges();

            Imprimir(typeof(Reportes.repReciboPago), dsReciboPago);
            //dsReciboPago.WriteXmlSchema(@"..\..\Reportes\XML\ReporteReciboPago10.XML");
        }

        private void ObtenerDatosEncabezado(string ipNumRecibo, int numdist)
        {



            lDataAccess.SQL = String.Format(
                            "SELECT idrecibo, numrecibo, fecha, r.idcliente, c.numdistribuidor, " +
                            "    c.nombre datosdistribuidora, dbo.f_CreditoDistribuidora(c.numdistribuidor) limitecredito, " +
                            "    dbo.f_CreditoDisponible({1}) creditodisponible ," +
                            "(dbo.f_CreditoDistribuidora(c.numdistribuidor) - (dbo.f_CreditoDisponible({1}))) adeudototal " +
                            "FROM recibos r, v_listadistribuidores c " +
                            "WHERE numrecibo = {0} " +
                            "AND r.idcliente = c.idcliente",
                            ipNumRecibo,
                            numdist
                            );
            dtDatosEncabezado = lDataAccess.Llena_Tabla();
            //dsReciboPago.Tables.Add(dtDatosEncabezado);

            //dtDatosEncabezado = dtDatosEncabezado.Copy();
            dsReciboPago.Tables.Add(dtDatosEncabezado);
        }

        private void lueDistribuidora_EditValueChanged(object sender, EventArgs e)
        {

        }

     

        public bool validado;

        private void gvPrestamosClientes_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
       




        }


        private void gvPrestamosClientes_MouseDown(object sender, MouseEventArgs e)
        {



        }

        private void gvPrestamosClientes_DoubleClick(object sender, EventArgs e)
        {
            ValidacionImprimir FrmValImp = new ValidacionImprimir();
            ValidacionA FrmVal = new ValidacionA();
            FrmVal.ShowDialog();
            validado = FrmVal.validado2;
            if (validado == true)
            {
                gvPrestamosClientes.OptionsBehavior.Editable = true;
               

            }
            else
            {
                gvPrestamosClientes.OptionsBehavior.Editable = false;
            }
         
            decimal sumTotal = Convert.ToDecimal(gvPrestamosClientes.Columns["totalpagar"].SummaryItem.SummaryValue);
            decimal diferencia = sumTotal - spinPagado.Value;
            spinFaltante.Value = diferencia;



          


        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            ValidacionA FrmVal = new ValidacionA();
            FrmVal.ShowDialog();
            validado = FrmVal.validado2;
            if (validado == true)
            {

                DescuentosGen desc = new DescuentosGen();
                desc.ShowDialog();
            
            }
        }
        

        private void GvPrestamosClientes_EditFormShowing(object sender, EditFormShowingEventArgs e)
        {

        }
      

       

        private void SimpleButton2_Click(object sender, EventArgs e)
        {
            
            MessageBox.Show("Para aplicar el descuento se necesita autorizacion de un administrador.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ValidacionA FrmVal = new ValidacionA();
            FrmVal.ShowDialog();
            validado = FrmVal.validado2;
            if (validado == true)
            {

                if (rdbcantidad.Checked == true)
                {
   
                    decimal montodesc = Convert.ToDecimal(txtcantidad.Text);

                    decimal descuento = montodesc / (gvPrestamosClientes.DataRowCount);

             

                decimal total = 0;

                for (int i = 0; i < gvPrestamosClientes.DataRowCount; i++)
                {
                    total = Convert.ToDecimal(gvPrestamosClientes.GetRowCellValue(i, "totalpagar")) - descuento;

                    gvPrestamosClientes.SetRowCellValue(i, "totalpagar", total);


                }


            }
                if (rdbporcentaje.Checked == true)
                {
                    decimal descporcentaje = Math.Round(Convert.ToDecimal(txtporcentaje.Text) / 100, 2);
                    decimal total = 0;
                    for (int i = 0; i < gvPrestamosClientes.DataRowCount; i++)
                    {
                        decimal descpor = Convert.ToDecimal(gvPrestamosClientes.GetRowCellValue(i, "totalpagar")) * descporcentaje;
                        total = Convert.ToDecimal(gvPrestamosClientes.GetRowCellValue(i, "totalpagar")) - descpor;
                        gvPrestamosClientes.SetRowCellValue(i, "totalpagar", total);
                    }
                }



            }
            txtcantidad.Text = "";
            txtporcentaje.Text = "";
        }

        private void Rdbcantidad_CheckedChanged(object sender, EventArgs e)
        {
            txtcantidad.Enabled = true;
            txtporcentaje.Enabled = false;
        }

        private void Rdbporcentaje_CheckedChanged(object sender, EventArgs e)
        {
            txtcantidad.Enabled = false;
            txtporcentaje.Enabled = true;
        }

        private void Txtporcentaje_TextChanged(object sender, EventArgs e)
        {

        }

        private void SimpleButton3_Click(object sender, EventArgs e)
        {
            ValidacionA FrmVal = new ValidacionA();
            FrmVal.ShowDialog();
            validado = FrmVal.validado2;
            if (validado)
            {

                DialogResult Result;
                Result = MessageBox.Show("Esta a punto de cancelar el recibo numero: " + txtrecibo.Text + " ¿Esta seguro?", "¿Esta seguro?", MessageBoxButtons.YesNo);

                if (Result == DialogResult.Yes)
                {
                    lDataAccess.SQL = String.Format("SELECT fecha FROM recibos WHERE numrecibo = {0}", Convert.ToInt32(txtrecibo.Text));
                    lDataAccess.Buscar_Primero();
                    string fecha = DateFormat(Convert.ToDateTime(lDataAccess.Renglon["fecha"]));
                    string hoy = DateFormat(DateTime.Now);
                    if (hoy == fecha)
                    {
                        lDataAccess.SQL = String.Format("SELECT idrecibo FROM recibos WHERE numrecibo = {0}", Convert.ToInt32(txtrecibo.Text));
                        lDataAccess.Buscar_Primero();


                        int idrecibo = Convert.ToInt32(lDataAccess.Renglon["idrecibo"]);
                        int numrecibo = Convert.ToInt32(txtrecibo.Text);



                        lDataAccess.SQL = String.Format("UPDATE recibos SET status = 'C' WHERE idrecibo = {0}", idrecibo);
                        lDataAccess.Ejecutar();


                        lDataAccess.SQL = String.Format("UPDATE pagaresperiodos SET idrecibo = NULL WHERE idrecibo = {0}", idrecibo);
                        lDataAccess.Ejecutar();

                        lDataAccess.SQL = String.Format("DELETE FROM pagospagare WHERE numrecibo = {0}", numrecibo);
                        lDataAccess.Ejecutar();

                        MessageBox.Show("Recibo Cancelado.");
                    }
                    else
                    {
                        MessageBox.Show("La fecha del recibo debe ser igual a la del dia de hoy.");
                    }
                   
                }


            }


           
           
           
        }
    }
}

