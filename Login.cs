using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ADEstandar;

namespace ValesOro
{
    public partial class Login : Common
    {
        public Login()
        {
            InitializeComponent();
            ExitApp = true;
        }

        private void btnAccesar_Click(object sender, EventArgs e)
        {
            CheckAccess();
        }

        private void CheckAccess()
        {
            lDataAccess.SQL = String.Format(
                            "SELECT RTRIM(contrasena) contrasena, tipousuario, status, nombre, idempresa " +
                            "FROM dbo.usuarios " +
                            "WHERE usuario = '{0}'",
                            txtUser.Text
                            );

            lDataAccess.Buscar_Primero();
            if (lDataAccess.Renglon == null)
            {
                MessageBox.Show("El usuario no existe.\nVerifique e intente de nuevo", "USUARIO NO ENCONTRADO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (lDataAccess.Renglon.ItemArray[2].ToString() == "N")
                {
                    MessageBox.Show("El usuario está suspendido.\nConsulte al Administrador del Sistema para verificar su situación.", "USUARIO SUSPENDIDO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (lDataAccess.Renglon["contrasena"].ToString() == CryptAsPW(txtPassword.Text))
                {
                    User = txtUser.Text;
                    UserName = lDataAccess.Renglon.ItemArray[3].ToString().Trim();
                    UserRole = lDataAccess.Renglon.ItemArray[1].ToString();
                    UserPass = lDataAccess.Renglon.ItemArray[0].ToString();
                    IdEmpresa = lDataAccess.Renglon.ItemArray[4].ToString();

                    Principal frmPrincipal = new Principal();
                    frmPrincipal.Show();
                    ExitApp = false;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("La contraseña es incorrecta.\nVerifique e intente de nuevo", "CONTRASEÑA INCORRECTA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        bool ExitApp { get; set; }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CheckAccess();
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            txtUser.Text = string.Empty;
            txtPassword.Text = string.Empty;
        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ExitApp)
                Application.Exit();
        }
    }
}
