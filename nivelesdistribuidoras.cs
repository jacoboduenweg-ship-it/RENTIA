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
    public partial class nivelesdistribuidoras : Common
    {
        public nivelesdistribuidoras()
        {
            InitializeComponent();
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Nivelesdistribuidoras_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT idcliente, numdistribuidor + ' - ' AS numdist,  ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') + ' ' + ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') nombrecompleto FROM clientes WHERE tipocliente = 'D'";
            cmbdist.DisplayMember = "nombrecompleto";
            cmbdist.ValueMember = "idcliente";
            cmbdist.DataSource = lDataAccess.Llena_Tabla();


            cmbdist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cmbdist.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbdist.AutoCompleteSource = AutoCompleteSource.ListItems;


            lDataAccess.SQL = "SELECT * FROM niveles";
            cmbniveles.DisplayMember = "nivel";
            cmbniveles.ValueMember = "idnivel";
            cmbniveles.DataSource = lDataAccess.Llena_Tabla();

        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            int iddist = Convert.ToInt32(cmbdist.SelectedValue);

            int idnivel = Convert.ToInt32(cmbniveles.SelectedValue);

            lDataAccess.SQL = String.Format("UPDATE clientes SET niveldistribuidor = '{0}' WHERE idcliente = {1}", idnivel, iddist);
            lDataAccess.Ejecutar();


        }

        private void Cmbdist_SelectedIndexChanged(object sender, EventArgs e)
        {
            int iddist = Convert.ToInt32(cmbdist.SelectedValue);

            lDataAccess.SQL = String.Format("SELECT niveldistribuidor FROM clientes WHERE idcliente = {0}", iddist);
            lDataAccess.Buscar_Primero();

            cmbniveles.SelectedValue = lDataAccess.Renglon["niveldistribuidor"];


        }
    }
}
