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
    public partial class CuentasContabilidad : Common
    {
        public CuentasContabilidad()
        {
            InitializeComponent();
        }

        private void CuentasContabilidad_Load(object sender, EventArgs e)
        {
            txtnumpoliza.TextAlign = HorizontalAlignment.Center;
            txtvreferencial.TextAlign = HorizontalAlignment.Center;

            lDataAccess.SQL = String.Format("SELECT idcuentadetalle NUM_IDENTIFICADOR, RTRIM(movimiento) Movimiento, RTRIM(numcuenta) NumCuenta, RTRIM(descripcion) Descripcion, RTRIM(tipo) Tipo, RTRIM(documento) Documento FROM cuentasdetalle WHERE idsucursal =  {0}", IdSucursal);
            dgvcuentas.DataSource = lDataAccess.Llena_Tabla();
            
            for (int i = 0; i < dgvcuentas.Rows.Count - 1; i++)
            {
                if (dgvcuentas[1, i].Value.ToString() == "E")
                    dgvcuentas[1, i].Value = "RETIRO EFECTIVO";
                if (dgvcuentas[1, i].Value.ToString() == "V")
                    dgvcuentas[1, i].Value = "PAGARES CLIENTES";
                if (dgvcuentas[1, i].Value.ToString() == "P")
                    dgvcuentas[1, i].Value = "CAPITAL";
                if (dgvcuentas[1, i].Value.ToString() == "W")
                    dgvcuentas[1, i].Value = "TOTAL I.V.A.";
                if (dgvcuentas[1, i].Value.ToString() == "N")
                    dgvcuentas[1, i].Value = "INTERES";
                if (dgvcuentas[1, i].Value.ToString() == "I")
                    dgvcuentas[1, i].Value = "INTERES MORATORIO";

                if (dgvcuentas[4, i].Value.ToString() == "A")
                    dgvcuentas[4, i].Value = "ABONO";
                if (dgvcuentas[4, i].Value.ToString() == "C")
                    dgvcuentas[4, i].Value = "CARGO";

                if (dgvcuentas[5, i].Value.ToString() == "P")
                    dgvcuentas[5, i].Value = "PAGARE";
            }
           
            

            lDataAccess.SQL = String.Format("SELECT numpoliza, reiniciapoliza FROM cuentas WHERE idsucursal = {0}", IdSucursal);
            lDataAccess.Buscar_Primero();
            var numpolizaini = lDataAccess.Renglon["reiniciapoliza"];
            txtvreferencial.Text = numpolizaini.ToString();
           
            DateTime fechaact = DateTime.Now;
            int numpoliza = Convert.ToInt32(numpolizaini) + fechaact.Day - 1;

            if(fechaact.DayOfWeek.ToString() == "Sunday")
            {
                fechaact.AddDays(1);
            }
            txtnumpoliza.Text = numpoliza.ToString();
        }

        private void btnaceptar_Click(object sender, EventArgs e)
        {
            DateTime fechaact = DateTime.Now;
        
            string documento = "", movimiento = "", tipo = "";
            if (txtdocumento.Text == "PAGARE")
                documento = "P";

            if (txtmovimiento.Text == "RETIRO EFECTIVO")
                movimiento = "E";
            if (txtmovimiento.Text == "PAGARES CLIENTES")
                movimiento = "V";
            if (txtmovimiento.Text == "CAPITAL")
                movimiento = "P";
            if (txtmovimiento.Text == "TOTAL I.V.A")
                movimiento = "W";
            if (txtmovimiento.Text == "INTERES")
                movimiento = "N";
            if (txtmovimiento.Text == "INTERES MORATORIO")
                movimiento = "I";

            if (txttipo.Text == "ABONO")
                tipo = "A";
            if (txttipo.Text == "CARGO")
                tipo = "C";

           

            lDataAccess.SQL = String.Format("UPDATE cuentas SET numpoliza = {0}, reiniciapoliza = {1} WHERE idsucursal = {2}",
                Convert.ToInt32(txtnumpoliza.Text),
                Convert.ToInt32(txtvreferencial.Text),
                IdSucursal
                );

            lDataAccess.Ejecutar();
            string numm = txtnumcuento.Text;
            lDataAccess.SQL = String.Format("UPDATE cuentasdetalle " +
                                            "SET numcuenta = '{0}', " +
                                            "documento = '{1}', " +
                                            "movimiento = '{2}', " +
                                            "descripcion = '{3}', " +
                                            "tipo = '{4}' " +
                                            "WHERE idcuentadetalle = {5} " ,
                txtnumcuento.Text,
                documento,
                movimiento,
                txtdescripcion.Text,
                tipo,
                Convert.ToInt32(id.Text)
                
                );

            lDataAccess.Ejecutar();
            lDataAccess.SQL = String.Format("SELECT idcuentadetalle NUM_IDENTIFICADOR, RTRIM(movimiento) Movimiento, RTRIM(numcuenta) NumCuenta, RTRIM(descripcion) Descripcion, RTRIM(tipo) Tipo, RTRIM(documento) Documento FROM cuentasdetalle WHERE idsucursal =  {0}", IdSucursal);
            dgvcuentas.DataSource = lDataAccess.Llena_Tabla();

        }

        private void dgvcuentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvcuentas.Rows[e.RowIndex];
                id.Text = row.Cells["NUM_IDENTIFICADOR"].Value.ToString();
                txtmovimiento.Text = row.Cells["Movimiento"].Value.ToString();
                txtnumcuento.Text = row.Cells["NumCuenta"].Value.ToString();
                txtdescripcion.Text = row.Cells["Descripcion"].Value.ToString();
                txttipo.Text = row.Cells["Tipo"].Value.ToString();
                txtdocumento.Text = row.Cells["Documento"].Value.ToString();
            }
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {

        }

        private void btnsalir_Click(object sender, EventArgs e)
        {

        }
    }
}
