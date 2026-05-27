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
    public partial class CorteDeCaja : Common
    {

        

        public CorteDeCaja()
        {
            InitializeComponent();
        }

        private void CorteDeCaja_Load(object sender, EventArgs e)
        {
            dateFechaCorte.DateTime = DateTime.Now;
            ConsultarSaldos();
        }

        Dictionary<int, decimal> customTotales = new Dictionary<int, decimal>();
        Dictionary<int, decimal> customCantidad = new Dictionary<int, decimal>();
        private void gvDenominaciones_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
        {
            GridView view = sender as GridView;
            if (view == null) return;
            int rowIndex = e.ListSourceRowIndex;
            if (e.Column.FieldName != "colcantidad" && e.Column.FieldName != "coltotal") return;

            if (e.Column.FieldName == "colcantidad")
            {
                if (e.IsGetData)
                {
                    if (!customCantidad.ContainsKey(rowIndex))
                        customCantidad.Add(rowIndex, 0);
                    e.Value = customCantidad[rowIndex];
                }
                if (e.IsSetData)
                {
                    customCantidad[rowIndex] = Convert.ToDecimal(e.Value);
                }
            }

            if (e.Column.FieldName == "coltotal")
            {
                decimal cantidad = Convert.ToDecimal(view.GetListSourceRowCellValue(rowIndex, "colcantidad"));
                decimal nominacion = Convert.ToDecimal(view.GetListSourceRowCellValue(rowIndex, "colnominacion"));
                if (e.IsGetData)
                {
                    if (!customTotales.ContainsKey(rowIndex))
                        customTotales.Add(rowIndex, cantidad * nominacion);
                    e.Value = customTotales[rowIndex];
                }
                if (e.IsSetData)
                {
                    customTotales[rowIndex] = Convert.ToDecimal(e.Value);
                }
            }
        }

        decimal sumTotal, diferencia = 0;
        private void gvDenominaciones_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            GridView view = sender as GridView;
            if (view == null) return;
            if (e.Column.AbsoluteIndex == 2)
            {
                decimal valor = Convert.ToDecimal(gvDenominaciones.GetRowCellValue(e.RowHandle, gvDenominaciones.Columns[2])) *
                Convert.ToDecimal(gvDenominaciones.GetRowCellValue(e.RowHandle, gvDenominaciones.Columns[1]));
                gvDenominaciones.SetRowCellValue(e.RowHandle, gvDenominaciones.Columns[3], valor);
                gvDenominaciones.UpdateCurrentRow();
            }

            CalcularDiferencia();
        }

        private void CalcularDiferencia()
        {
            sumTotal = Convert.ToDecimal(gvDenominaciones.Columns["coltotal"].SummaryItem.SummaryValue);
            diferencia = sumTotal - saldoFinal;
            lblDiferencia.Text = string.Format("{0:c}", diferencia);
        }

        private void gcDenominaciones_ProcessGridKey(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                (gcDenominaciones.FocusedView as ColumnView).FocusedRowHandle++;
                e.Handled = true;
            }
        }
        decimal saldoFinal = 0, saldoInicial = 0, ingresoEfectivo = 0, egresoEfectivo = 0, vales = 0, pagosRecibidos = 0;
        private void btnSaldos_Click(object sender, EventArgs e)
        {
            ConsultarEstatusCorte();
            ConsultarSaldos();
        }

        //bool corteCerrado = false;
        private void ConsultarEstatusCorte()
        {
            lDataAccess.SQL = String.Format(
                "SELECT status, FORMAT(fechacierre, 'dd/MM/yyyy HH:mm') fechacierre, RTRIM(usuario) usuario, " +
                "RTRIM(entrego) entrego, FORMAT(fechaentrega, 'dd/MM/yyyy HH:mm') fechaentrega, " +
                "RTRIM(recibio) recibio, FORMAT(fecharecibido, 'dd/MM/yyyy HH:mm') fecharecibido " +
                "FROM cortecaja " +
                "WHERE idsucursal = {0} " +
                "AND CAST(fechacierre AS DATE) >= '{1}'",
                IdSucursal,
                DateFormat(dateFechaCorte.DateTime),
                DateFormat(dateFechaCorte.DateTime.AddDays(1))
                );

            lDataAccess.Buscar_Primero();
            DataRow dr = lDataAccess.Renglon;
            if (dr != null)
            {
                if (lDataAccess.Renglon["status"].ToString().Equals("C"))
                {
                    //corteCerrado = true;
                    lblEstadoCorte.Text = "CERRADO";
                    lblFechaCierre.Text = dr["fechacierre"].ToString();
                    lblUsuarioCierre.Text = dr["usuario"].ToString();
                    lblUsuarioEntrega.Text = dr["entrego"].ToString();
                    lblFechaEntrega.Text = dr["fechaentrega"].ToString();
                    try
                    {
                        lblUsuarioRecibe.Text = dr["recibio"].ToString();
                        lblFechaRecibe.Text = dr["fecharecibido"].ToString();
                    }
                    catch { }
                }
                else
                    lblEstadoCorte.Text = "---------------";
            }
            else
            {
                lblEstadoCorte.Text = "---------------";
                lblFechaCierre.Text = "---------------";
                lblUsuarioCierre.Text = "---------------";
                lblUsuarioEntrega.Text = "{Usuario que entrega}";
                lblFechaEntrega.Text = "{Fecha de entrega}";
                try
                {
                    lblUsuarioRecibe.Text = "{Usuario que recibe}";
                    lblFechaRecibe.Text = "{Fecha de recepción}";
                }
                catch { }
            }
        }
        decimal bonos = 0;
        private void ConsultarSaldos()
        {
            saldoFinal = diferencia = 0;
            DataRow dr = SaldoInicial(dateFechaCorte.DateTime, dateFechaCorte.DateTime, IdEmpresa, IdSucursal, 1);
            saldoInicial = dr != null && !(dr["SALDOINICIAL"] is DBNull) ? Convert.ToDecimal(dr["SALDOINICIAL"]) : 0;
            lblSaldoInicial.Text = String.Format("{0:c}", saldoInicial);
            saldoFinal += saldoInicial;

            dr = IngresoRetiroDeEfectivo("E", dateFechaCorte.DateTime, dateFechaCorte.DateTime, IdEmpresa, IdSucursal, 1);
            egresoEfectivo = dr != null && !(dr["TOTAL"] is DBNull) ? Convert.ToDecimal(dr["TOTAL"]) : 0;
            lblRetiroEfectivo.Text = String.Format("{0:c}", egresoEfectivo);
            saldoFinal -= egresoEfectivo;

            lDataAccess.SQL = String.Format("SELECT SUM(montobono) monto FROM bonos WHERE idsucursal = {0} AND fechacanje = '{1}' AND status = 'S'", IdSucursal, DateFormat(dateFechaCorte.DateTime));
            lDataAccess.Buscar_Primero();


            if (lDataAccess.Renglon == null || lDataAccess.Renglon["monto"] is DBNull)
            {
                saldoFinal -= 0;
                lblbonos.Text = String.Format("{0:c}", 0.00); 
            }
            else
            {
                bonos = Convert.ToDecimal(lDataAccess.Renglon["monto"]);
                lblbonos.Text = String.Format("{0:c}", lDataAccess.Renglon["monto"].ToString());
                saldoFinal -= Convert.ToDecimal(lDataAccess.Renglon["monto"]);
            }

                dr = Vales(dateFechaCorte.DateTime, dateFechaCorte.DateTime, IdEmpresa, IdSucursal, 1);
            vales = dr != null && !(dr["PRESTAMO"] is DBNull) ? Convert.ToDecimal(dr["PRESTAMO"]) : 0;
            lblVales.Text = String.Format("{0:c}", vales);
            saldoFinal -= vales;

            dr = IngresoRetiroDeEfectivo("M", dateFechaCorte.DateTime, dateFechaCorte.DateTime, IdEmpresa, IdSucursal, 1);
            ingresoEfectivo = dr != null && !(dr["TOTAL"] is DBNull) ? Convert.ToDecimal(dr["TOTAL"]) : 0;
            lblIngresoEfectivo.Text = String.Format("{0:c}", ingresoEfectivo);
            saldoFinal += ingresoEfectivo;

            dr = PagosAbonosVales(dateFechaCorte.DateTime, dateFechaCorte.DateTime, IdEmpresa, IdSucursal, 1);
            pagosRecibidos = dr != null && !(dr["CANTIDAD"] is DBNull) ? Convert.ToDecimal(dr["CANTIDAD"]) : 0;
            lblPagosVales.Text = String.Format("{0:c}", pagosRecibidos);
            saldoFinal += pagosRecibidos;

            lblSaldoFinal.Text = string.Format("{0:c}", saldoFinal);
            LlenaGridDenominaciones();
            LlenaGridDenominaciones();
            CalcularDiferencia();
        }

        private void LlenaGridDenominaciones()
        {
            gcDenominaciones.DataSource = null;
            
            DataTable dt;
            lDataAccess.SQL = String.Format(
                    "SELECT m.orden, ccd.tipomoneda idmoneda, m.descripcion, ccd.moneda nominacion, ccd.cantidad colcantidad, " +
                    "   (ccd.cantidad * ccd.moneda) coltotal " +
                    "FROM cortescajadetalle ccd, monedas m " +
                    "WHERE ccd.tipomoneda = m.idmoneda " +
                    "AND ccd.idsucursal = {0} " +
                    "AND CAST(ccd.fecha AS DATE) = '{1}' " +
                    "ORDER BY m.orden, m.nominacion",
                    IdSucursal,
                    DateFormat(dateFechaCorte.DateTime)
                    );
            dt = lDataAccess.Llena_Tabla();

            if (dt.Rows.Count <= 0)
            {
                this.monedasTableAdapter.Fill(this.dsDatos.monedas);
                dt = this.dsDatos.monedas;
            }

            gcDenominaciones.DataSource = dt;
        }

        private DataRow SaldoInicial(DateTime ipFechaInicial, DateTime ipFechaFinal, string ipEmpresa, string ipSucursal, int ipCaja)
        {
            lDataAccess.SQL = String.Format(
                "SELECT sucursales.razonsocial, " +
                "    cortecaja.fecha, " +
                "    IsNull(cortecaja.saldofinal, cajas.saldo) saldoinicial, " +
                "    IsNull(cortecaja.status, 'A') status " +
                "FROM cajas " +
                "JOIN sucursales " +
                "    ON cajas.idempresa = sucursales.idempresa " +
                "    AND cajas.idsucursal = sucursales.idsucursal " +
                "LEFT JOIN cortecaja " +
                "    ON  cajas.idempresa = cortecaja.idempresa " +
                "    AND cajas.idsucursal = cortecaja.idsucursal " +
                "    AND cajas.idcaja = cortecaja.idcaja " +
                "    AND CAST(fechacierre AS DATE) < '{1}' " +
                //"    AND cortecaja.fecha BETWEEN '{0}' and '{1}' " +
                "WHERE cajas.idempresa = {2} " +
                "AND cajas.idsucursal = {3} " +
                "AND cajas.idcaja = {4}",
                DateFormat(ipFechaInicial),
                DateFormat(ipFechaFinal),
                ipEmpresa,
                ipSucursal,
                ipCaja
                );
            lDataAccess.Buscar_Ultimo();
            return lDataAccess.Renglon;
        }

        private DataRow SaldoInicial(DateTime ipFechaInicial, DateTime ipFechaFinal, string ipEmpresa, string ipSucursal, int ipCaja, string ipFiltro)
        {
            lDataAccess.SQL = String.Format(
                "SELECT sucursales.razonsocial, " +
                "    cortecaja.fecha, " +
                "    IsNull(cortecaja.saldoinicial, cajas.saldo) saldoinicial, " +
                "    IsNull(cortecaja.status, 'A') status " +
                "FROM cajas " +
                "JOIN sucursales " +
                "    ON cajas.idempresa = sucursales.idempresa " +
                "    AND cajas.idsucursal = sucursales.idsucursal " +
                "LEFT JOIN cortecaja " +
                "    ON  cajas.idempresa = cortecaja.idempresa " +
                "    AND cajas.idsucursal = cortecaja.idsucursal " +
                "    AND cajas.idcaja = cortecaja.idcaja " +
                "    AND CAST(fechacierre AS DATE) < '{1}' " +
                //"    AND cortecaja.fecha BETWEEN '{0}' and '{1}' " +
                "WHERE cajas.idempresa = {2} " +
                "AND cajas.idsucursal = {3} " +
                "AND cajas.idcaja = {4}",
                DateFormat(ipFechaInicial),
                DateFormat(ipFechaFinal),
                ipEmpresa,
                ipSucursal,
                ipCaja
                );
            lDataAccess.Buscar_Primero();
            return lDataAccess.Renglon;
        }

        private DataRow IngresoRetiroDeEfectivo(string ipMovimiento, DateTime ipFechaInicial, DateTime ipFechaFinal, string ipEmpresa, string ipSucursal, int ipCaja)
        {
            lDataAccess.SQL = String.Format(
                "SELECT fecha, SUM(ISNULL(cantidad, 0)-ISNULL(cantidaddesc, 0)) TOTAL " +
                "FROM pagos " +
                "WHERE movimiento = '{5}' " +
                "   AND idempresa = {2} " +
                "   AND idsucursal = {3} " +
                "   AND idcaja = {4} " +
                //"   AND CAST(fechacierre AS DATE) < '{1}' " +
                "AND fecha between '{0}' and '{1}' " +
                "GROUP BY fecha",
                DateFormat(ipFechaInicial),
                DateFormat(ipFechaFinal),
                ipEmpresa,
                ipSucursal,
                ipCaja,
                ipMovimiento
                );
            lDataAccess.Buscar_Primero();
            return lDataAccess.Renglon;
        }

        private DataRow Vales(DateTime ipFechaInicial, DateTime ipFechaFinal, string ipEmpresa, string ipSucursal, int ipCaja)
        {
            lDataAccess.SQL = String.Format(
                " SELECT SUM(p.prestamo) prestamo FROM " +
                "(select pd.prestamo prestamo, p.numpagare " +
                "from pagares as p, " +
                "pagaresdetalle as pd, " +
                "vales as v " +
                "where p.idempresa = pd.idempresa " +
                "and p.idpagare = pd.idpagare " +
                "and p.idsucursal = pd.idsucursal " +
                "and pd.idvale = v.idvale " +
                "and p.idempresa = {2} " +
                "and p.idsucursal = {3} " +
                "and p.idcaja = {4} " +
                "and p.fecha between '{0}' and '{1}' " +
                "and p.status <> 'C' " +
                "and p.status <> 'X' " +
                "and p.tipopagare IS NULL " +
                "UNION " +
                "select pd.prestamo prestamo, p.numpagare " +
                "from pagares as p, " +
                "pagaresdetalle as pd, " +
                "valesvirtuales as v " +
                "where p.idempresa = pd.idempresa " +
                "and p.idpagare = pd.idpagare " +
                "and p.idsucursal = pd.idsucursal " +
                "and pd.idvale = v.idvale " +
                "and p.idempresa = {2} " +
                "and p.idsucursal = {3} " +
                "and p.idcaja = {4} " +
                "and p.fecha between '{0}' and '{1}' " +
                "and p.status <> 'C' " +
                "and p.status <> 'X'" +
                "and p.tipoPAGARE = 'E') p",
                DateFormat(ipFechaInicial),
                DateFormat(ipFechaFinal),
                ipEmpresa,
                ipSucursal,
                ipCaja
                );
            lDataAccess.Buscar_Primero();
            return lDataAccess.Renglon;
        }

        private DataRow PagosAbonosVales(DateTime ipFechaInicial, DateTime ipFechaFinal, string ipEmpresa, string ipSucursal, int ipCaja)
        {
            lDataAccess.SQL = String.Format(
                "SELECT ISNULL(SUM(cantidad)-SUM(cantidaddesc), 0) cantidad " +
                "FROM pagospagare " +
                "WHERE CAST(fecha AS DATE) between '{0}' and '{1}' " +
                "AND idempresa = {2} " +
                "AND idsucursal = {3} " +
                "AND idcaja = {4} " +
                "AND concepto IN ('CAPITAL', 'INTERES') ",
                DateFormat(ipFechaInicial),
                DateFormat(ipFechaFinal),
                ipEmpresa,
                ipSucursal,
                ipCaja
                );
            lDataAccess.Buscar_Primero();
            return lDataAccess.Renglon;
        }

        DataSet dsMovimientos;
        DataTable dtMovimientos;

        private DataTable CreaEstructuraTablaMovimientos() {
            DataTable dtMovimiento = new DataTable("MovimientosCaja");
            dtMovimiento.Columns.Add("TipoMovimiento", typeof(String));
            dtMovimiento.Columns.Add("CantidadMovimiento", typeof(Double));
            dtMovimiento.Columns.Add("ConceptoMovimiento", typeof(String));
            dtMovimiento.Columns.Add("UsuarioMovimiento", typeof(String));
            dtMovimiento.Columns.Add("FechaMovimiento", typeof(DateTime));
            dtMovimiento.Columns.Add("NumeroMovimiento", typeof(int));
            return dtMovimiento;
        }

        private void btnRecibir_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format(
                "SELECT status " +
                "FROM cortecaja " +
                "WHERE idsucursal = {0} " +
                "AND CAST(fecha AS DATE) = '{1}'",
                IdSucursal,
                DateFormat(dateFechaCorte.DateTime));
            lDataAccess.Buscar_Primero();
            if (lDataAccess.Renglon == null)
            {
                MessageBox.Show("Para imprimir el corte de caja primero debe haberse CERRADO", "¡ADVERTENCIA!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lDataAccess.SQL = String.Format(
                "UPDATE cortecaja " +
                "SET recibio = '{0}', " +
                "   fecharecibido = '{1}' " +
                "WHERE idsucursal = {2} " +
                "AND CAST(fecha AS DATE) = '{3}'",
                UserName,
                DateTimeFormat(DateTime.Now),
                IdSucursal,
                DateFormat(dateFechaCorte.DateTime));
            lDataAccess.Ejecutar();

            if (lDataAccess.Error.Equals(string.Empty))
            {
                MessageBox.Show("El corte de caja se ha recibido", "CORTE DE CAJA", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ocurrió un error al momento de realizar la recepción del corte de caja.\nFavor de intentar más tarde", "CORTE DE CAJA", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void btnBorrarCorte_Click(object sender, EventArgs e)
        {

            lDataAccess.SQL = String.Format("SELECT idcortecaja FROM cortecaja WHERE fecha > '{0}' AND fecha < '{1}' AND idsucursal = {2}", 
                DateFormat(dateFechaCorte.DateTime), DateFormat(dateFechaCorte.DateTime.AddDays(1)), IdSucursal);
            lDataAccess.Buscar_Primero();
            int IDCORTE = Convert.ToInt32(lDataAccess.Renglon["idcortecaja"]);

            lDataAccess.SQL = String.Format("DELETE FROM cortecaja WHERE idcortecaja = {0}", IDCORTE);
            lDataAccess.Ejecutar();

            lDataAccess.SQL = String.Format("DELETE FROM cortescajadetalle WHERE idcortecaja = {0}", IDCORTE);
            lDataAccess.Ejecutar();

            MessageBox.Show("Corte borrado.");
        }

        private void btnpoliza_Click(object sender, EventArgs e)
        {
            Poliza frmpoliza = new Poliza();
            frmpoliza.ShowDialog();
        }

        private DataTable CreaEstructuraCorteDeCaja()
        {
            DataTable dtDatosCorte = new DataTable("CorteCaja");
            dtDatosCorte.Columns.Add("IdCorte", typeof(string));
            dtDatosCorte.Columns.Add("Usuario", typeof(string));
            dtDatosCorte.Columns.Add("Sucursal", typeof(String));
            dtDatosCorte.Columns.Add("FechaCorte", typeof(DateTime));
            dtDatosCorte.Columns.Add("SaldoInicial", typeof(Double));
            dtDatosCorte.Columns.Add("SaldoFinal", typeof(Double));
            dtDatosCorte.Columns.Add("EgresosEfectivo", typeof(Double));
            dtDatosCorte.Columns.Add("IngresosEfectivo", typeof(Double));
            dtDatosCorte.Columns.Add("TotalVales", typeof(Double));
            dtDatosCorte.Columns.Add("Total", typeof(Double));
            return dtDatosCorte;
        }

        DataSet dsCorte;
        private void btnImprimir_Click(object sender, EventArgs e)
        {

          


            lDataAccess.SQL = String.Format(
                "SELECT status " +
                "FROM cortecaja " +
                "WHERE idsucursal = {0} " +
                "AND CAST(fechacierre AS DATE) = '{1}'",
                IdSucursal,
                DateFormat(dateFechaCorte.DateTime));
            lDataAccess.Buscar_Primero();

            if (lDataAccess.Renglon == null)
            {
                MessageBox.Show("Para imprimir el corte de caja primero debe haberse CERRADO", "¡ADVERTENCIA!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dsCorte = new DataSet("CorteCaja");
            //DataTable dtCorte = CreaEstructuraCorteDeCaja();
            DataTable dtCorte = new DataTable("CorteCaja");
            //DataRow drCorte = dtCorte.NewRow();


            lDataAccess.SQL = String.Format("SELECT ISNULL(SUM(montobono), 0) bonos FROM bonos " +
              "WHERE bfechacanje  >= '{0} 00:00:00.000' AND fechacanje < '{0} 23:59:59.000' " +
              "AND idpagare IS NOT NULL ", DateFormat(dateFechaCorte.DateTime));

            lDataAccess.Buscar_Primero();

            if (lDataAccess.Renglon == null || lDataAccess.Renglon["bonos"] is DBNull)
            {
                lDataAccess.SQL = String.Format("SELECT cortecaja.idsucursal, razonsocial, fecha, saldoinicial, saldofinal, totalcorte, efectivorecibido, diferencia, fechacierre, entrego, fechaentrega, recibio, fecharecibido, 0.0 egresoefectivo, 0.0 ingresoefectivo, 0.0 vales, 0.0 pagos,  0.0 bonos FROM cortecaja, sucursales WHERE cortecaja.idsucursal = sucursales.idsucursal AND CAST(fecha AS DATE) = '{0}' AND cortecaja.idsucursal = {1} GROUP BY cortecaja.idsucursal, razonsocial, fecha, saldoinicial, saldofinal, totalcorte, efectivorecibido, diferencia, fechacierre, entrego, fechaentrega, recibio, fecharecibido", DateFormat(dateFechaCorte.DateTime), IdSucursal);
                dtCorte = lDataAccess.Llena_Tabla();
            }
            else
            {
                lDataAccess.SQL = String.Format(
               "SELECT cortecaja.idsucursal, razonsocial, fecha, saldoinicial, " +
               "saldofinal, totalcorte, efectivorecibido, diferencia, fechacierre,     " +
               "entrego, fechaentrega, recibio, fecharecibido, 0.0 egresoefectivo, " +
               "0.0 ingresoefectivo, 0.0 vales, 0.0 pagos, SUM(bonos.montobono) bonos " +
               "FROM cortecaja, sucursales, bonos " +
               "WHERE cortecaja.idsucursal = sucursales.idsucursal " +
               "AND CAST(fecha AS DATE) = '{0}'" +
               " AND cortecaja.idsucursal = {1} " +
               "AND bonos.fechacanje  >= '{0} 00:00:00.000' " +
               "AND bonos.fechacanje < '{0} 23:59:59.000' " +
               "GROUP BY cortecaja.idsucursal, razonsocial, fecha, saldoinicial, " +
               "saldofinal, totalcorte, efectivorecibido, diferencia, fechacierre,     " +
               "entrego, fechaentrega, recibio, fecharecibido, montobono",
               DateFormat(dateFechaCorte.DateTime),
               IdSucursal);

                dtCorte = lDataAccess.Llena_Tabla();
            }


           

            //#region - Info del reporte -
            //drCorte["IdCorte"] = IdCorteCaja;
            //drCorte["Usuario"] = User;
            //drCorte["Sucursal"] = IdSucursal;
            //drCorte["FechaCorte"] = DateFormat(dateFechaCorte.DateTime);
            //drCorte["SaldoInicial"] = saldoInicial;
            //drCorte["SaldoFinal"] = saldoFinal;
            dtCorte.Rows[0]["egresoefectivo"] = egresoEfectivo;
            dtCorte.Rows[0]["ingresoefectivo"] = ingresoEfectivo;
            dtCorte.Rows[0]["vales"] = vales;
            dtCorte.Rows[0]["pagos"] = pagosRecibidos;
            dtCorte.Rows[0]["diferencia"] = diferencia;
            dtCorte.Rows[0]["bonos"] = bonos;

            //drCorte["Total"] = saldoFinal;

            //dtCorte.Rows.Add(drCorte);
            dtCorte.AcceptChanges();
            dtCorte.TableName = "CorteCaja";
            dsCorte.Tables.Add(dtCorte);
            //#endregion


            DateTime fecha2 = dateFechaCorte.DateTime.AddDays(1);


            lDataAccess.SQL = String.Format(
                "SELECT ccd.idcortecaja, ccd.tipomoneda, ccd.moneda, m.descripcion, ccd.cantidad " +
                "FROM cortescajadetalle ccd, monedas m " +
                "WHERE ccd.tipomoneda = m.idmoneda " +
                "AND fecha >= '{0}' " +
                "AND ccd.idsucursal = {1} " +
                "AND fecha < '{2}'" +
                "ORDER BY orden, nominacion",
                DateFormat(dateFechaCorte.DateTime),
                IdSucursal,
                DateFormat(fecha2));
            DataTable dtDenominaciones = lDataAccess.Llena_Tabla();
            dtDenominaciones.TableName = "Denominaciones";
            dsCorte.Tables.Add(dtDenominaciones);
            dsCorte.AcceptChanges();

            DataTable dtDetallePagosAbonos = new DataTable("PagosAbonosVales");
            lDataAccess.SQL = String.Format(
                "SELECT * FROM f_ResumenPagosAbonos('{0}', {1})",
                DateFormat(dateFechaCorte.DateTime),
                IdSucursal
                );
            dtDetallePagosAbonos = lDataAccess.Llena_Tabla();
            dtDetallePagosAbonos.TableName = "PagosAbonos";
            dsCorte.Tables.Add(dtDetallePagosAbonos);

            DataTable dtDetalleVales = new DataTable("Vales");
            lDataAccess.SQL = String.Format(
                "SELECT * FROM f_ResumenVales('{0}', {1})",
                DateFormat(dateFechaCorte.DateTime),
                IdSucursal
                );
            dtDetalleVales = lDataAccess.Llena_Tabla();
            dtDetalleVales.TableName = "Vales";
            dsCorte.Tables.Add(dtDetalleVales);

            DataTable dtDetalleIngresos = new DataTable("MovimientosIngreso");
            lDataAccess.SQL = String.Format(
                "SELECT * FROM f_ResumenMovimientos('M', {1}, '{0}')",
                DateFormat(dateFechaCorte.DateTime),
                IdSucursal
                );
            dtDetalleIngresos = lDataAccess.Llena_Tabla();
            dtDetalleIngresos.TableName = "MovimientosIngreso";
            dsCorte.Tables.Add(dtDetalleIngresos);

            DataTable dtDetalleEgresos = new DataTable("MovimientosEgreso");
            lDataAccess.SQL = String.Format(
                "SELECT * FROM f_ResumenMovimientos('E', {1}, '{0}')",
                DateFormat(dateFechaCorte.DateTime),
                IdSucursal
                );
            dtDetalleEgresos = lDataAccess.Llena_Tabla();
            dtDetalleEgresos.TableName = "MovimientosEgreso";
            dsCorte.Tables.Add(dtDetalleEgresos);

            dsCorte.AcceptChanges();
            //Reportes.repCorteCaja report = new Reportes.repCorteCaja();
            //report.DataSource = dsCorte;
            //Imprimir(report);

            Imprimir(typeof(Reportes.repCorteCaja), dsCorte);
           // dsCorte.WriteXmlSchema(@"..\..\Reportes\XML\ReporteCorteCaja8.xml");
        }

        string IdCorteCaja { get; set; }
        ValidacionImprimir FrmValImp = new ValidacionImprimir();
        public string nombreusu;
        public bool validado;
        private void btnGuardar_Click(object sender, EventArgs e)
        {

            FrmValImp.ShowDialog();
            validado = FrmValImp.validado2;
            var usuarioo = FrmValImp.txtUser.Text;
            nombreusu = FrmValImp.nombre;

            if (validado)
            {
          


                lDataAccess.SQL = String.Format(
                   "SELECT fechacierre FROM cortecaja WHERE fechacierre = '{0}' AND idsucursal = {1}",
                    DateFormat(dateFechaCorte.DateTime),
                    IdSucursal
                   );

            lDataAccess.Buscar_Primero();

            if (lDataAccess.Renglon == null || lDataAccess.Renglon["fechacierre"] is DBNull)
            {



                lDataAccess.SQL = String.Format(
                 "INSERT INTO cortecaja (idempresa, idsucursal, fecha, idcaja, turno, totalcorte, efectivorecibido, diferencia, status," +
                 "fechacierre, usuario, ultimamodificacion, saldoinicial, saldofinal, entrego, fechaentrega) " +
                 "VALUES ({0}, {1}, '{2}', {3}, 0, {4}, {5}, {6}, 'C'," +
                 "'{2}', '{8}', '{7}', {9}, {10}, '{11}', '{2}');" +
                 "SELECT SCOPE_IDENTITY();",
                 IdEmpresa,
                 IdSucursal,
                 DateTimeFormat(dateFechaCorte.DateTime),
                 1,
                 saldoFinal,
                 sumTotal,
                 diferencia,
                 DateTimeFormat(DateTime.Now),
                 User,
                 saldoInicial,
                 saldoFinal,
                 UserName);

                IdCorteCaja = lDataAccess.EjecutarScalar();
                    if (!lDataAccess.Error.Equals(string.Empty))
                    {
                        MessageBox.Show("Error al intentar guardar la información del Corte de Caja.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        //DETALLE DEL CORTE DE CAJA (DENOMINACIONES)
                        for (int i = 0; i < gvDenominaciones.DataRowCount; i++)
                        {
                            DataRow row = gvDenominaciones.GetDataRow(i);

                            //if (Convert.ToDecimal(row["colcantidad"]) == 0)
                            //    continue;

                            lDataAccess.SQL = String.Format(
                                "INSERT INTO cortescajadetalle (idempresa, idcortecaja, idsucursal, fecha, idcaja, iddetalle," +
                                "cantidad, moneda, tipomoneda, ultimamodificacion) " +
                                "VALUES ({0}, {1}, {2}, '{3}', 1, {4}, {5}, {6}, {7}, '{3}')",
                                IdEmpresa,
                                IdCorteCaja,
                                IdSucursal,
                                DateTimeFormat(dateFechaCorte.DateTime),
                                i + 1,
                                customCantidad[i],
                                row[1],
                                row[4]);

                            lDataAccess.Ejecutar();
                            if (!lDataAccess.Error.Equals(string.Empty))
                            {
                                MessageBox.Show("Error al intentar guardar las denominaciones del Corte de Caja.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                    }



                }
        
            else
            {
                MessageBox.Show("Ya hay un corte de caja con esa fecha, porfavor reviselo");
            }
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrecto.");
            }

            //CREAR CORTE DE CAJA
        }

        private void btnGuardarMovimiento_Click(object sender, EventArgs e)
        {
            dsMovimientos = new DataSet("MovimientosCaja");
            dtMovimientos = CreaEstructuraTablaMovimientos();
            DataRow drMovimiento = dtMovimientos.NewRow();

            if (cbbMovimientos.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un tipo de movimiento de la lista", "ATENCIÓN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (spedCantidadMovimiento.Value <= 0)
            {
                MessageBox.Show("Digite una cantidad válida para registrar el movimiento", "ATENCIÓN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string tipoMovimiento = string.Empty;
            if (cbbMovimientos.SelectedIndex == 0)
            {
                tipoMovimiento = "E";
                drMovimiento["TipoMovimiento"] = "RETIRO DE EFECTIVO";
            }
            else if (cbbMovimientos.SelectedIndex == 1)
            {
                tipoMovimiento = "M";
                drMovimiento["TipoMovimiento"] = "INGRESO DE EFECTIVO";
            }

            lDataAccess.SQL = String.Format(
                    "INSERT INTO pagos(idempresa, idcontrato, idsucursal, cantidad, movimiento, usuario, idcaja, fecha, concepto, ultimamodificacion) " +
                    "VALUES({0}, 0, {1}, {2}, '{3}', '{4}', {5}, '{6}', '{7}', '{8}'); SELECT SCOPE_IDENTITY();",
                    IdEmpresa,
                    IdSucursal,
                    spedCantidadMovimiento.Value,
                    tipoMovimiento,
                    User,
                    1,
                    DateFormat(DateTime.Now),
                    txtConceptoMovimiento.Text,
                    DateFormat(DateTime.Now));
            drMovimiento["NumeroMovimiento"] = lDataAccess.EjecutarScalar();

            if (lDataAccess.Error == string.Empty)
            {
                MessageBox.Show("Se agregó el movimiento de manera correcta", "MENSAJE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                #region - Datos para el Reporte -
                drMovimiento["CantidadMovimiento"] = spedCantidadMovimiento.Value;
                drMovimiento["ConceptoMovimiento"] = txtConceptoMovimiento.Text;
                drMovimiento["UsuarioMovimiento"] = UserName;
                drMovimiento["FechaMovimiento"] = dateFechaCorte.DateTime;
                dtMovimientos.Rows.Add(drMovimiento);
                dtMovimientos.AcceptChanges();
                dsMovimientos.Tables.Add(dtMovimientos);
                dsMovimientos.AcceptChanges();
                 
                Reportes.repMovimientosCaja report = new Reportes.repMovimientosCaja();
                report.DataSource = dsMovimientos;

                Reporteador r = new Reporteador(report);
                r.Show();
                //dsMovimientos.WriteXmlSchema(@"..\..\Reportes\XML\ReporteMovimientos3.xml");

                spedCantidadMovimiento.Value = 0;
                txtConceptoMovimiento.Text = "";

                #endregion
            }
            else
                MessageBox.Show(lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

