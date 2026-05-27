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
    public partial class Usuarios : Common
    {
        public Usuarios()
        {
            InitializeComponent();
        }

        private void Usuarios_Load(object sender, EventArgs e)
        {
            CargaUsuarios();
        }

        private void CargaUsuarios()
        {
            lDataAccess.SQL =
                "SELECT usuario, contrasena, tipousuario, status, nombre " +
                "FROM usuarios";
            gcUsuarios.DataSource = lDataAccess.Llena_Tabla();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT MAX(idusuario) + 1 idusuario FROM usuarios";
            lDataAccess.Buscar_Primero();
            var idusuario = lDataAccess.Renglon["idusuario"];

            var contrasena = CryptAsPW(txtContrasena.Text);
            var tipoUsuario = cbbTipoUsuario.SelectedIndex == 0 ? "A" : "V";
            var status = chkStatus.Checked ? "S" : "N";

            lDataAccess.SQL = String.Format(
                "INSERT INTO usuarios (idempresa, idusuario, usuario, contrasena, tipousuario, fecha, status, nombre, ultimamodificacion) " +
                "VALUES ({0}, {7}, '{1}', '{2}', '{3}', '{4}', '{5}','{6}', '{4}')",
                IdEmpresa,
                txtUsuario.Text,
                contrasena,
                tipoUsuario,
                DateFormat(DateTime.Now),
                status,
                txtNombre.Text,
                idusuario
                );
            lDataAccess.Ejecutar();

            if (lDataAccess.Error.Equals(string.Empty))
                MessageBox.Show("Se insertó el usuario de manera correcta");
        }
    }
}
