using CorteDistribuidor;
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
    public partial class Form8 : Common
    {
        string entrecalle1 = "";
        string entrecalle2 = "";
        string telefono = "";
        public Form8()
        {
            InitializeComponent();
        }

        private void btnbuscarcliente_Click(object sender, EventArgs e)
        {
            if(rdbcliente.Checked == true)
            {
                lDataAccess.SQL = String.Format("SELECT RTRIM(calle) + ' ' + RTRIM(colonia) + ' ' + CAST(codpostal AS varchar) AS direccion, entrecalle1, entrecalle2, telefono FROM clientes WHERE idcliente = {0}", Convert.ToInt32(cmbcliente.SelectedValue.ToString()));
                lDataAccess.Buscar_Primero();
                txtdireccion.Text = lDataAccess.Renglon["direccion"].ToString();
                entrecalle1 = lDataAccess.Renglon["entrecalle1"].ToString();
                entrecalle2 = lDataAccess.Renglon["entrecalle2"].ToString();
                telefono = lDataAccess.Renglon["telefono"].ToString();
            }
            
            if(rdbdist.Checked == true)
            {
                lDataAccess.SQL = String.Format("SELECT RTRIM(calle) + ' ' + RTRIM(colonia) + ' ' + CAST(codpostal AS varchar) AS direccion, entrecalle1, entrecalle2, telefono FROM clientes WHERE idcliente = {0}", Convert.ToInt32(cmbdist.SelectedValue.ToString()));
                lDataAccess.Buscar_Primero();
                txtdireccion.Text = lDataAccess.Renglon["direccion"].ToString();
                entrecalle1 = lDataAccess.Renglon["entrecalle1"].ToString();
                entrecalle2 = lDataAccess.Renglon["entrecalle2"].ToString();
                telefono = lDataAccess.Renglon["telefono"].ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string nombre = "";
            if(rdbcliente.Checked == true)
                nombre = cmbcliente.Text;
            if (rdbdist.Checked == true)
                nombre = cmbdist.Text;
         
            string lblletra = "";

            string mensajeAviso = "";
            FormAviso aviso = new FormAviso();
            DatosAvisoC datosaviso = new DatosAvisoC();
            if (cmbaviso.SelectedIndex == 0)
            {
                mensajeAviso = "Se solicita el pago o abono de la cantidad mencionada, recuerde mantener un buen historial, para creditos futuros y evite posibles acciones legales al caer de mora informes al 618 8370190 o directamente con su distribuidora";
            }
            if (cmbaviso.SelectedIndex == 1)
            {
                mensajeAviso = "ULTIMO AVISO: se le invita a formalizar un convenio de pagos o realizar el pago total de su adeudo, evite posible acciones legales, informes al telefono (618)8370190";
            }
            string quincena = "";
            if (Convert.ToInt32(txtquincenas.Text) == 1)
            {
                quincena = " Quincena";
            }
            else
            {
                quincena = " Quincenas";
            }
            Conversion c = new Conversion();
            lblletra = " (" + c.enletras(txtmonto.Text).ToLower() + " pesos 00/100 M.N.)";
            datosaviso.distribuidor = (string)cmbdist.Text;
            datosaviso.cliente = (string)nombre;
            datosaviso.direccion = (string)txtdireccion.Text;
            datosaviso.abonovencido = (string)txtquincenas.Text + quincena + " $" + txtmonto.Text + lblletra;
            datosaviso.aviso = (string)mensajeAviso;
            datosaviso.entrecalle1 = (string)entrecalle1;
            datosaviso.entrecalle2 = (string)entrecalle2;
            datosaviso.telefono = (string)telefono;
            aviso.datosaviso.Add(datosaviso);

            aviso.ShowDialog();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT idcliente, CAST(numdistribuidor AS VARCHAR) + ' - ' + RTRIM(nombre1) + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + RTRIM(appaterno) + ' ' + RTRIM(APMATERNO) As nombcomp FROM clientes WHERE tipocliente = 'D' AND idcliente > 9";
            cmbdist.DataSource = lDataAccess.Llena_Tabla();

            cmbdist.ValueMember = "idcliente";
            cmbdist.DisplayMember = "nombcomp";

            cmbdist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cmbdist.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbdist.AutoCompleteSource = AutoCompleteSource.ListItems;

            lDataAccess.SQL = "SELECT idcliente, ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') As nombcomp FROM clientes WHERE tipocliente IS NULL";
            cmbcliente.DataSource = lDataAccess.Llena_Tabla();

            cmbcliente.ValueMember = "idcliente";
            cmbcliente.DisplayMember = "nombcomp";

            cmbcliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cmbcliente.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbcliente.AutoCompleteSource = AutoCompleteSource.ListItems;

        }
    }
}
