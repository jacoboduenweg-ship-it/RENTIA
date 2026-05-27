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
    public partial class ValidacionA : Common
    {
        public bool validado2 = false;
        public string nombre;
        public ValidacionA()
        {
            InitializeComponent();
        }

        private void btnAccesar_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format(
                        "SELECT RTRIM(contrasena) contrasena, tipousuario, RTRIM(status) status, nombre, idempresa " +
                        "FROM dbo.usuarios " +
                        "WHERE usuario = '{0}' " +
                        "AND tipousuario = 'A'",
                        txtUser.Text
                        );

            lDataAccess.Buscar_Primero();
            if (lDataAccess.Renglon == null)
            {
                MessageBox.Show("El usuario no existe o no tiene los permisos para realizar esta accion.\nVerifique e intente de nuevo", "USUARIO NO ENCONTRADO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (lDataAccess.Renglon["status"].ToString() == "N")
                {
                    MessageBox.Show("El usuario está suspendido.\nConsulte al Administrador del Sistema para verificar su situación.", "USUARIO SUSPENDIDO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (lDataAccess.Renglon["contrasena"].ToString() == CryptAsPW(txtPassword.Text))
                {

                    validado2 = true;
                    CanjearVale canjear = new CanjearVale();
                    RecibosPagos recibosPagos = new RecibosPagos();
                    recibosPagos.validado = validado2;
                    canjear.validado = validado2;
                    nombre = lDataAccess.Renglon["nombre"].ToString();
                    canjear.nombreusu = nombre;
                    this.Close();


                }
                else
                {
                    MessageBox.Show("La contraseña es incorrecta.\nVerifique e intente de nuevo", "CONTRASEÑA INCORRECTA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                lDataAccess.SQL = String.Format(
                       "SELECT contrasena, tipousuario, status, nombre, idempresa " +
                       "FROM dbo.usuarios " +
                       "WHERE usuario = '{0}' " +
                       "AND tipousuario = 'A'",
                       txtUser.Text
                       );

                lDataAccess.Buscar_Primero();
                if (lDataAccess.Renglon == null)
                {
                    MessageBox.Show("El usuario no existe o no tiene los permisos para realizar esta accion.\nVerifique e intente de nuevo", "USUARIO NO ENCONTRADO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if (lDataAccess.Renglon.ItemArray[2].ToString() == "N")
                    {
                        MessageBox.Show("El usuario está suspendido.\nConsulte al Administrador del Sistema para verificar su situación.", "USUARIO SUSPENDIDO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (lDataAccess.Renglon.ItemArray[0].ToString().Trim() == CryptAsPW(txtPassword.Text))
                    {

                        validado2 = true;
                        CanjearVale canjear = new CanjearVale();
                        RecibosPagos recibosPagos = new RecibosPagos();
                        recibosPagos.validado = validado2;
                        canjear.validado = validado2;
                        nombre = lDataAccess.Renglon["nombre"].ToString();
                        canjear.nombreusu = nombre;
                        this.Close();


                    }
                    else
                    {
                        MessageBox.Show("La contraseña es incorrecta.\nVerifique e intente de nuevo", "CONTRASEÑA INCORRECTA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
