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
    public partial class AlertasApp : Common
    {
        public AlertasApp()
        {
            InitializeComponent();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format("INSERT INTO avisos(aviso, fecha, fechavencimiento, status, titulo) VALUES('{0}', '{1}', '{2}', '{3}', '{4}')", txtaviso.Text, DateFormat(DateTime.Now), DateFormat(fechavenci.Value), "S", txttitulo.Text);
            lDataAccess.Ejecutar();

            MessageBox.Show("Alerta guardada.");

            txtaviso.Text = "";
            txttitulo.Text = "";

        }

        private void AlertasApp_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT CONVERT(varchar(1000), numdistribuidor) + ' - ' + ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') nombrecompleto FROM clientes WHERE tipocliente = 'D' AND numdistribuidor >= 1 ";
            cmbdist.DataSource = lDataAccess.Llena_Tabla();
            // cmbdist.DisplayMember = "nombrecompleto";
            cmbdist.ValueMember = "nombrecompleto";


            lDataAccess.SQL = "SELECT a.titulo, a.aviso, a.fecha, a.fechavencimiento, ISNULL(CONVERT(varchar(1000), c.numdistribuidor) + ' - ' + ISNULL(RTRIM(c.nombre1), '') + ' ' + ISNULL(RTRIM(c.nombre2), '') + ' ' + ISNULL(RTRIM(c.appaterno), '') + ' ' + ISNULL(RTRIM(c.apmaterno), ''), 'AVISO GENERAL') nombrecompleto FROM avisos a, clientes c WHERE a.idusuario = c.numdistribuidor UNION SELECT a.titulo, a.aviso, a.fecha, a.fechavencimiento, 'AVISO GENERAL' FROM avisos a WHERE a.idusuario IS NULL";

            dgvveravisos.DataSource = lDataAccess.Llena_Tabla();


            dgvveravisos.Columns[0].HeaderText = "Titulo".ToString();
            dgvveravisos.Columns[1].HeaderText = "Aviso".ToString();
            dgvveravisos.Columns[2].HeaderText = "Fecha".ToString();
            dgvveravisos.Columns[3].HeaderText = "Vencimiento".ToString();
            dgvveravisos.Columns[4].HeaderText = "Distribuidor".ToString();
        }

        private void btnguardarindi_Click(object sender, EventArgs e)
        {
            string idcliente = cmbdist.Text;
            string[] idsep;
            idsep = idcliente.Split(' ');
            int iddist = Convert.ToInt32(idsep[0]);

            lDataAccess.SQL = String.Format("INSERT INTO avisos(aviso, fecha, fechavencimiento, status, titulo, idusuario) VALUES('{0}', '{1}', '{2}', '{3}', '{4}', {5})", txtavisoindi.Text, DateFormat(DateTime.Now), DateFormat(fechavenciindi.Value), "S", txttituloindi.Text, iddist);

            lDataAccess.Ejecutar();

            txtavisoindi.Text = "";
            txttituloindi.Text = "";

            MessageBox.Show("Alerta guardada para el distribuidor:\n " + cmbdist.Text + ".");
        }
    }
}
