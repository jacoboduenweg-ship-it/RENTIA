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
    public partial class Subirbonos : Common
    {
        public Subirbonos()
        {
            InitializeComponent();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            int folioini = Convert.ToInt32(txtFolioInicial.Text), 
                foliofin = 0;
            decimal monto = Convert.ToDecimal(txtmonto.Text);

            if(chkUnFolio.Checked == true)
            {
                
                lDataAccess.SQL = String.Format("SELECT folio FROM bonos WHERE folio = {0}", Convert.ToInt32(txtFolioInicial.Text));
                lDataAccess.Buscar_Primero();

                if (lDataAccess.Renglon == null || lDataAccess.Renglon["folio"] is DBNull)
                {
                    lDataAccess.SQL = String.Format("INSERT INTO bonos(folio, montobono, usuarioalta, status, fechaalta) VALUES({0}, {1}, '{2}', '{3}', '{4}')", folioini, monto, User, 'S', DateFormat(DateTime.Now));
                    lDataAccess.Ejecutar();
                    
                        MessageBox.Show("Folio guardado.");
                    
                }
                else
                {
                    MessageBox.Show("ESTE FOLIO YA HA SIDO REGISTRADO.");
                }


                    
            }
            else
            {
                foliofin = Convert.ToInt32(txtFolioFinal.Text);
                for (int folioactual = folioini; folioactual <= foliofin; folioactual++)
                {
                    lDataAccess.SQL = String.Format("SELECT folio FROM bonos WHERE folio = {0}", folioactual);
                    lDataAccess.Buscar_Primero();

                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["folio"] is DBNull)
                    {


                        lDataAccess.SQL = String.Format("INSERT INTO bonos(folio, montobono, usuarioalta, status, fechaalta) VALUES({0}, {1}, '{2}', '{3}', '{4}')", folioactual, monto, User, 'S', DateFormat(DateTime.Now));
                        lDataAccess.Ejecutar();
                    }
                    else
                    {
                        MessageBox.Show("El folio numero: " + folioactual.ToString() + " ya ha sido registrado.");
                    }
                    
                        
                    
                }
                MessageBox.Show("Operacion terminada.");
                txtFolioFinal.Text = "";
                txtFolioInicial.Text = "";
                txtmonto.Text = "";
            }



            
        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {

        }

        private void Subirbonos_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT idcliente,  ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') + ' ' + ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') nombrecompleto FROM clientes";
            cmbcliente.DisplayMember = "nombrecompleto";
            cmbcliente.ValueMember = "idcliente";
            cmbcliente.DataSource = lDataAccess.Llena_Tabla();


            cmbcliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cmbcliente.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbcliente.AutoCompleteSource = AutoCompleteSource.ListItems;

            if(UserRole != "A")
            {
                btnGuardar.Enabled = false;
            }


            lDataAccess.SQL = "SELECT idcliente,  ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') + ' ' + ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') nombrecompleto FROM clientes";
            cmbcliente2.DisplayMember = "nombrecompleto";
            cmbcliente2.ValueMember = "idcliente";
            cmbcliente2.DataSource = lDataAccess.Llena_Tabla();


            cmbcliente2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cmbcliente2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbcliente2.AutoCompleteSource = AutoCompleteSource.ListItems;

            if (UserRole != "A")
            {
                btnGuardar.Enabled = false;
                btnreasignar.Enabled = false;
            }


        }

        private void Cmbcliente_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void ChkUnFolio_CheckedChanged(object sender, EventArgs e)
        {
            if(chkUnFolio.Checked == true)
            {
                txtFolioFinal.Visible = false;
                labelControl3.Visible = false;
            }
            else
            {
                txtFolioFinal.Visible = true;
                labelControl3.Visible = true;
            }
        }

        private void SimpleButton2_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(cmbcliente.SelectedValue.ToString());
            int idcliente = Convert.ToInt32(cmbcliente.SelectedValue.ToString());

            lDataAccess.SQL = String.Format("SELECT idbono FROM bonos WHERE folio = {0}", Convert.ToInt32(txtfolio.Text));
            lDataAccess.Buscar_Primero();
            int idbono = 0;

            if(lDataAccess.Renglon == null || lDataAccess.Renglon["idbono"] is DBNull)
            {
                MessageBox.Show("Folio no encontrado, favor de asignarlo en la pestaña de 'Asignar'");
            }
            else
            {
                idbono = Convert.ToInt32(lDataAccess.Renglon["idbono"]);

                lDataAccess.SQL = String.Format("UPDATE bonos SET idcliente = {0}, fechaasignacion = '{2}', usuarioasignacion = '{3}' WHERE idbono = {1}",idcliente, idbono, DateFormat(DateTime.Now), User);
                lDataAccess.Ejecutar();
            }

        }

        private void Btnreasignar_Click(object sender, EventArgs e)
        {

            int idcliente = Convert.ToInt32(cmbcliente2.SelectedValue.ToString());
            lDataAccess.SQL = String.Format("UPDATE bonos SET idcliente = {0} WHERE folio = {1}", idcliente, Convert.ToInt32(txtbono2.Text));
            lDataAccess.Ejecutar();
            MessageBox.Show("Bono asignado correctamente.");
        }
    }
}
