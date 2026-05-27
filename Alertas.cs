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
    public partial class Alertas : Common
    {

        public Alertas()
        {
            InitializeComponent();
        }

        private void Alertas_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT idcliente,  ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') nombrecompleto FROM clientes ORDER BY nombrecompleto";
            cmbclientes.ValueMember = "idcliente";
            cmbclientes.DisplayMember = "nombrecompleto";
            cmbclientes.DataSource = lDataAccess.Llena_Tabla();



            cmbclientes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cmbclientes.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbclientes.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

       

        private void Dgvalertas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
               
        }

     

        private void Dgvalertas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
         
        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {
            int idcliente = Convert.ToInt32(cmbclientes.SelectedValue);

            lDataAccess.SQL = String.Format("SELECT idalerta FROM alertas2 WHERE idcliente = {0}", idcliente);
            lDataAccess.Buscar_Primero();
            if (lDataAccess.Renglon == null || lDataAccess.Renglon["idalerta"] is DBNull)
            {
                lDataAccess.SQL = String.Format("INSERT INTO alertas2(idcliente, descripcion, status, usuario, ultimamodificacion) VALUES({0}, '{1}', 'S', '{2}', '{3}')", idcliente, txtdescripcion.Text, User, DateFormat(DateTime.Now));
                lDataAccess.Ejecutar();
            }
            else
            {
                lDataAccess.SQL = String.Format("UPDATE alertas2 SET descripcion = '{0}', usuario = '{1}', ultimamodificacion = '{2}' WHERE idcliente = {3}", txtdescripcion.Text, User, DateFormat(DateTime.Now), idcliente);
                lDataAccess.Ejecutar();
            }

            MessageBox.Show("Operacion realizada con exito.");
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idcliente = Convert.ToInt32(cmbclientes.SelectedValue);

            lDataAccess.SQL = String.Format("SELECT descripcion FROM alertas2 WHERE idcliente = {0}", idcliente);
            lDataAccess.Buscar_Primero();
            if(lDataAccess.Renglon == null || lDataAccess.Renglon["descripcion"] is DBNull)
            {
                txtdescripcion.Text = "SIN ALERTA";
            }
            else
            {
                txtdescripcion.Text = lDataAccess.Renglon["descripcion"].ToString();
            }

        }
    }
}
