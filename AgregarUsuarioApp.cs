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
    public partial class AgregarUsuarioApp : Common
    {
        public AgregarUsuarioApp()
        {
            InitializeComponent();
        }

        private void AgregarUsuarioApp_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT CONVERT(varchar(1000), numdistribuidor) + ' - ' + ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') nombrecompleto FROM clientes WHERE tipocliente = 'D' AND numdistribuidor >= 1 ";
            cmbdist.DataSource = lDataAccess.Llena_Tabla();
           // cmbdist.DisplayMember = "nombrecompleto";
            cmbdist.ValueMember = "nombrecompleto";

            if(UserRole == "A")
            {
                simpleButton1.Enabled = true;
            }
            
        }

        private void cmbdist_SelectedIndexChanged(object sender, EventArgs e)
        {

            //USUARIO
            int idcleinte2 = 0;

            string idcliente = cmbdist.Text;
            string[] idsep;
            idsep = idcliente.Split(' ');
            int iddist = Convert.ToInt32(idsep[0]);

            lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE numdistribuidor = {0}", iddist);
            lDataAccess.Buscar_Primero();
            idcleinte2 = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

            lDataAccess.SQL = String.Format("SELECT usuario, contrasena FROM usuariosapp WHERE iddistribuidor = {0}", idcleinte2);
            lDataAccess.Buscar_Primero();

            if (lDataAccess.Renglon == null || lDataAccess.Renglon["usuario"] is DBNull)
            {

            MessageBox.Show("USUARIO NUEVO");


            lDataAccess.SQL = String.Format("SELECT RTRIM(nombre1) nombre1, RTRIM(appaterno) appaterno FROM clientes WHERE numdistribuidor = {0}", iddist);
            lDataAccess.Buscar_Primero();

            string nombre = lDataAccess.Renglon["nombre1"].ToString();
            //string[] inicialsep;

            string inicial = nombre.Substring(0, 1);

            string nombusuario = inicial + lDataAccess.Renglon["appaterno"].ToString() + iddist;

            //MessageBox.Show(nombusuario);

            lblnombreusu.Text = nombusuario;


            //CONTRASEÑA

            var caracteres = "abcdefghijklmnopqrstuvwxyz0123456789";
            var contra = new char[8];
            var random = new Random();

            for (int i = 0; i < contra.Length; i++)
            {
                contra[i] = caracteres[random.Next(caracteres.Length)];
            }

            var resultString = new String(contra);
            //MessageBox.Show(resultString);
            lblcontra.Text = resultString;
        }
            else
            {
                MessageBox.Show("USUARIO YA REGISTRADO");
                lblnombreusu.Text = lDataAccess.Renglon["usuario"].ToString();
                lblcontra.Text = lDataAccess.Renglon["contrasena"].ToString();
            }

        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            string idcliente = cmbdist.Text;
            string[] idsep;
            idsep = idcliente.Split(' ');
            int iddist = Convert.ToInt32(idsep[0]);


            lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE numdistribuidor = {0}", iddist);
            lDataAccess.Buscar_Primero();
            int idcliente2 = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

            lDataAccess.SQL = String.Format("SELECT iddistribuidor FROM usuariosapp WHERE iddistribuidor = {0}", idcliente2);
            lDataAccess.Buscar_Primero();

            if(lDataAccess.Renglon == null || lDataAccess.Renglon["iddistribuidor"] is DBNull)
            {

                lDataAccess.SQL = String.Format("INSERT INTO usuariosapp(usuario, contrasena, iddistribuidor, status) VALUES('{0}', '{1}', {2}, 'P')", lblnombreusu.Text, lblcontra.Text, idcliente2);
                lDataAccess.Ejecutar();

                MessageBox.Show(String.Format("USUARIO CREADO CON LAS SIGUIENTES CLAVES \nUSUARIO: {0} \nCONTRASEÑA: {1}", lblnombreusu.Text, lblcontra.Text));
            }
            else
            {
                MessageBox.Show("DISTRIBUIDOR CON USUARIO YA EXISTENTE");

                lblcontra.Text = "";
                btnAsignar.Enabled = false;
            }


        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string idcliente = cmbdist.Text;
            string[] idsep;
            idsep = idcliente.Split(' ');
            int iddist = Convert.ToInt32(idsep[0]);


            lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE numdistribuidor = {0}", iddist);
            lDataAccess.Buscar_Primero();
            int idcliente2 = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

            var caracteres = "abcdefghijklmnopqrstuvwxyz0123456789";
            var contra = new char[8];
            var random = new Random();

            for (int i = 0; i < contra.Length; i++)
            {
                contra[i] = caracteres[random.Next(caracteres.Length)];
            }

            var resultString = new String(contra);
           
            

            lDataAccess.SQL = String.Format("UPDATE usuariosapp SET contrasena = '{0}', status = 'P' WHERE iddistribuidor = {1}", resultString, idcliente2);

            lDataAccess.Ejecutar();

            lblcontra.Text = resultString;

            MessageBox.Show(String.Format("Se reincio la contraseña del dist:{0}, la nueva contraseña es: {1}", cmbdist.Text, resultString));
        }
    }
}
