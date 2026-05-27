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
    public partial class MontoVale : Common
    {
        public MontoVale()
        {
            InitializeComponent();
        }

        private void MontoVale_Load(object sender, EventArgs e)
        {
            CargarMV();


            txtperiodo.Text = "";
            txtmonto.Text = "";
            txtinteres.Text = "";
            lblident.Text = "";
        }
        private void CargarMV()
        {
            lDataAccess.SQL =
              "SELECT iddetalle, periodo, tipoperiodo, status, interes, monto FROM tiposprestamodetalle";
            GCmontosvales.DataSource = lDataAccess.Llena_Tabla();

            lDataAccess.SQL = "SELECT idnivel, nivel FROM niveles";
            cmbnivel.DataSource = lDataAccess.Llena_Tabla();
            cmbnivel.DisplayMember = "nivel";
            cmbnivel.ValueMember = "idnivel";

            try
            {
                gdMontoVales.Columns[0].Caption = " ";
                gdMontoVales.Columns[0].Width = 5;
                gdMontoVales.Columns[1].Caption = "Periodo de prestamos";
                gdMontoVales.Columns[2].Caption = "Tipo de periodos";
                gdMontoVales.Columns[3].Caption = "Status";
                gdMontoVales.Columns[4].Caption = "Interes";
                gdMontoVales.Columns[5].Caption = "Monto";
                gdMontoVales.Columns[6].Caption = "Nivel";

            }
            catch
            {

            }

            for (int i = 0; i < gdMontoVales.DataRowCount; i++)
            {
                if (gdMontoVales.GetRowCellValue(i, "tipoperiodo").ToString() == "Q")
                {
                    gdMontoVales.SetRowCellValue(i, "tipoperiodo", "QUINCENAL");
                }
                if (gdMontoVales.GetRowCellValue(i, "status").ToString() == "S")
                {
                    gdMontoVales.SetRowCellValue(i, "status", "ACTIVO");
                }
                if (gdMontoVales.GetRowCellValue(i, "status").ToString() == "N")
                {
                    gdMontoVales.SetRowCellValue(i, "status", "INACTIVO");
                }


            }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format("SELECT iddetalle FROM tiposprestamodetalle WHERE iddetalle = {0}",
               lblident.Text
               );

            lDataAccess.Buscar_Primero();
            try
            {
                if (lDataAccess.Renglon["iddetalle"] == null)
                {
                    MessageBox.Show("Registro no encontrado");
                }
                else
                {

                    string message = "Esta a punto de modificar los datos del prestamo " + lblident.Text + " ¿Esta seguro de seguir con esta accion?";

                    string caption = "¡Advertencia!";
                    var result = MessageBox.Show(message, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    var idtipoprestamo = "";
                 

                    if (txtperiodo.Text == "12")
                    {
                        idtipoprestamo = "5";
                    }
                    if (txtperiodo.Text == "14")
                    {
                        idtipoprestamo = "4";
                    }



                    if (result == DialogResult.Yes)
                    {

                        var status = chkstatus.Checked ? "S" : "N";
                        lDataAccess.SQL = String.Format("UPDATE tiposprestamodetalle SET idtipoprestamo = {0}, periodo = {1}, status = '{2}', interes = {3}, monto = {4}, ultimamodificacion = '{5}' WHERE iddetalle = {6}",
                            idtipoprestamo,
                            txtperiodo.Text,
                            status,
                            txtinteres.Text,
                            txtmonto.Text,
                            DateFormat(DateTime.Now),
                            lblident.Text
                            );
                        lDataAccess.Ejecutar();
                        if (lDataAccess.Error.Equals(string.Empty))
                            MessageBox.Show("La informacion del tipo prestamos " + lblident.Text + " fue modificacdo con exito!", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }






                }
            }
            catch
            {

                string message = "Se agregara un nuevo registro en la base de datos, ¿Esta seguro?";

                string caption = "¡Advertencia!";
                var result = MessageBox.Show(message, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                var status = "";

                if (chkstatus.Checked == true)
                    status = "S";

                else
                    status = "N";


                if (result == DialogResult.Yes)
                {
                    var idtipoprestamo = "";
                    if (txtperiodo.Text == "12")
                    {
                        idtipoprestamo = "5";
                    }
                    if (txtperiodo.Text == "14")
                    {
                        idtipoprestamo = "4";
                    }

                    try
                    {
                        lDataAccess.SQL = "SELECT MAX(iddetalle) + 1 iddetalle FROM tiposprestamodetalle";
                        lDataAccess.Buscar_Primero();
                        var iddetalle = lDataAccess.Renglon["iddetalle"];



                        lDataAccess.SQL = String.Format(
                        "INSERT INTO tiposprestamodetalle (idempresa, idtipoprestamo, iddetalle, periodo, tipoperiodo, status, interes, monto, ultimamodificacion) " +
                        "VALUES ({0}, {1}, '{2}', '{3}', '{4}', '{5}', '{6}','{7}', '{8}')",
                        2,
                        idtipoprestamo,
                        iddetalle,
                        txtperiodo.Text,
                        'Q',
                        status,
                        txtinteres.Text,
                        txtmonto.Text,
                        DateFormat(DateTime.Now)
                        );
                        lDataAccess.Ejecutar();

                        lDataAccess.SQL = String.Format("INSERT INTO tipovales(idempresa, monto, status) VALUES(2, {0}, 'S')", Convert.ToDecimal(txtmonto.Text));

                        lDataAccess.Ejecutar();

                        if (lDataAccess.Error.Equals(string.Empty))
                            MessageBox.Show("Se agrego un nuevo registro", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Information);



                    }
                    catch
                    {
                        MessageBox.Show("Ocurrio un error al momento de ejecutar la tarea");
                    }

                }

            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtperiodo.Text = "";
            txtmonto.Text = "";
            txtinteres.Text = "";
            lblident.Text = "";
        }

        private void gdMontoVales_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            txtmonto.Text = gdMontoVales.GetRowCellValue(e.FocusedRowHandle, "monto").ToString();
            txtinteres.Text = gdMontoVales.GetRowCellValue(e.FocusedRowHandle, "interes").ToString();
            txtperiodo.Text = gdMontoVales.GetRowCellValue(e.FocusedRowHandle, "periodo").ToString();

            lblident.Text = gdMontoVales.GetRowCellValue(e.FocusedRowHandle, "iddetalle").ToString();
            if (gdMontoVales.GetRowCellValue(e.FocusedRowHandle, "status").ToString() == "ACTIVO")
            {
                chkstatus.Checked = true;
            }
            else
            {
                chkstatus.Checked = false;
            }
        }

        private void GCmontosvales_Click(object sender, EventArgs e)
        {

        }
    }
}
