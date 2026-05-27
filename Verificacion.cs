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
    public partial class Verificacion : Common
    {
        public int idpagar;
        public int vv;
        public Verificacion()
        {
            InitializeComponent();
        }

        private void Verificacion_Load(object sender, EventArgs e)
        {
            txtUser.Text = "";
            txtPassword.Text = "";
            MessageBox.Show("Para realizar la reimpresion de recibos es necesario la autorizacion de un usuario ADMINISTRADOR");
        }
        private void RIReporte(int idpagare)
        {
            lDataAccess.SQL = String.Format("SELECT idpagare FROM pagares WHERE idpagare = {0}", idpagare);
            lDataAccess.Buscar_Primero();
            int idpagare2 = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);

            DataSet dsReporte = new DataSet("PeriodosPagoPagare");
            DataTable dt = new DataTable("DatosEncabezado");


            if (vv == 0)
            {
                lDataAccess.SQL = String.Format(
                "SELECT p.iddistribuidor, d.numdistribuidor, d.nombre nombredistribuidor, d.nombresimple, p.numpagare idpagare, v.idvale, " +
                "    UPPER(FORMAT(p.fecha, 'dd-MMMM-yyyy', 'es-MX')) fecha, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, " +
                "    UPPER(FORMAT(p.vencimiento, 'dd-MMMM-yyyy', 'es-MX')) vencimiento, p.prestamo, '' prestamoTexto, UPPER(p.usuario) usuario, p.realizoprestamo, CONCAT(RTRIM(p.serie), RTRIM(p.numpagare)) pagare, " +
                "    s.razonsocial + ' ' + s.domicilio AS razonsocial , p.idcliente, c.nombre, c.domicilio, c.telefono, c.numidentificacion " +
                "FROM vales v, v_listadistribuidores d, pagares p, sucursales s, v_clientes c " +
                "WHERE v.idcliente = d.idcliente " +
                "AND v.idpagare = p.idpagare " +
                "AND p.idsucursal = s.idsucursal " +
                "AND p.idcliente = c.idcliente " +
                "AND p.idpagare = {0}",
                idpagare);

            dt = lDataAccess.Llena_Tabla();
            }
            if (vv == 1)
            {
                lDataAccess.SQL = String.Format(
             "SELECT p.iddistribuidor, d.numdistribuidor, d.nombre nombredistribuidor, d.nombresimple, p.numpagare idpagare, v.idvale, " +
             "    UPPER(FORMAT(p.fecha, 'dd-MMMM-yyyy', 'es-MX')) fecha, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, " +
             "    UPPER(FORMAT(p.vencimiento, 'dd-MMMM-yyyy', 'es-MX')) vencimiento, p.prestamo, '' prestamoTexto, UPPER(p.usuario) usuario, p.realizoprestamo, CONCAT(RTRIM(p.serie), RTRIM(p.numpagare)) pagare, " +
             "    s.razonsocial + ' ' + s.domicilio AS razonsocial , p.idcliente, c.nombre, c.domicilio, c.telefono, c.numidentificacion " +
             "FROM valesvirtuales v, v_listadistribuidores d, pagares p, sucursales s, v_clientes c " +
             "WHERE v.iddist = d.idcliente " +
             "AND v.idpagare = p.idpagare " +
             "AND p.idsucursal = s.idsucursal " +
             "AND p.idcliente = c.idcliente " +
             "AND p.idpagare = {0}",
             idpagare);

                dt = lDataAccess.Llena_Tabla();
            }

         

            if (dt.Rows.Count > 0)
            {
                decimal prestamoo = Convert.ToDecimal(dt.Rows[0]["PRESTAMO"]);

                string NumATexto = EnLetrasMoneda(Math.Round(prestamoo, 2).ToString("N2"));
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

        private void CheckAccess()
        {
            lDataAccess.SQL = String.Format(
                            "SELECT RTRIM(contrasena) contrasena, tipousuario, RTRIM(status) status, nombre, idempresa " +
                            "FROM dbo.usuarios " +
                            "WHERE usuario = '{0}'" +
                            "AND tipousuario = 'A'",
                            txtUser.Text
                            );

            lDataAccess.Buscar_Primero();
            if (lDataAccess.Renglon == null)
            {
                MessageBox.Show("El usuario no existe o no tiene los permisos para realizar esta accion.\nVerifique e intente de nuevo", "USUARIO NO ENCONTRADO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (lDataAccess.Renglon["status"].ToString() == "N")
                {
                    MessageBox.Show("El usuario está suspendido.\nConsulte al Administrador del Sistema para verificar su situación.", "USUARIO SUSPENDIDO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (lDataAccess.Renglon["contrasena"].ToString() == CryptAsPW(txtPassword.Text))
                {





                    RIReporte(idpagar);
                    this.Close();






                }
                else
                {
                    MessageBox.Show("La contraseña es incorrecta.\nVerifique e intente de nuevo", "CONTRASEÑA INCORRECTA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        bool ExitApp { get; set; }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void btnAccesar_Click(object sender, EventArgs e)
        {
            CheckAccess();
        }
    }
}
