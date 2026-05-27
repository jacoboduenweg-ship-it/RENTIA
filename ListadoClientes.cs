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
    public partial class ListadoClientes : Form
    {
        public ListadoClientes()
        {
            InitializeComponent();
        }

        private void ListadoClientes_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsDatos.identificaciones' table. You can move, or remove it, as needed.
            this.identificacionesTableAdapter.Fill(this.dsDatos.identificaciones);
            // TODO: This line of code loads data into the 'dsDatos.clientes' table. You can move, or remove it, as needed.
            this.clientesTableAdapter.Fill(this.dsDatos.clientes);

        }

        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            Clientes frmClientes = new Clientes();
            frmClientes.ShowDialog();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            var selectedRow = gvClientes.GetDataRow(gvClientes.GetSelectedRows()[0]) as DataRow;
            Clientes frmCliente = new Clientes(selectedRow);
            frmCliente.ShowDialog();
        }
    }
}
