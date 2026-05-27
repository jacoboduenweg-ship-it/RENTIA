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
    public partial class listadodist : Common
    {
        public listadodist()
        {
            InitializeComponent();
        }

        private void Listadodist_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT c.numdistribuidor, c.nombre1, c.nombre2, c.appaterno, c.apmaterno, c.calle, c.colonia, c.telefono, id.descripcion, c.numidentificacion, c.credito, c.status FROM clientes c, identificaciones id WHERE c.tipocliente = 'D' AND c.identificacion = id.ididentificacion";
            dataGridView1.DataSource = lDataAccess.Llena_Tabla();

        }

        private void Btnbuscar_Click(object sender, EventArgs e)
        {
            Distribuidoras distribuidoras = new Distribuidoras();
            //Principal principal = new Principal();
            //distribuidoras.MdiParent = principal;
            distribuidoras.Show();
            this.Close();

            
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void TextBox1_KeyUp(object sender, KeyEventArgs e)
        {
            lDataAccess.SQL = String.Format("SELECT c.numdistribuidor, c.nombre1, c.nombre2, c.appaterno, c.apmaterno, c.calle, c.colonia, c.telefono, id.descripcion, c.numidentificacion, c.credito, c.status FROM clientes c, identificaciones id WHERE c.tipocliente = 'D' AND c.identificacion = id.ididentificacion AND appaterno LIKE '{0}%'", textBox1.Text);
            dataGridView1.DataSource = lDataAccess.Llena_Tabla();
        }
    }
}
