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
    public partial class ValidacionImprimir : Common
    {
        public bool validado2 = false;
        public string tipo2;
        public string nombre;
        public ValidacionImprimir()
        {
            InitializeComponent();
        }

        private void ValidacionImprimir_Load(object sender, EventArgs e)
        {
            txtUser.Text = "";
            txtPassword.Text = "";

        }

        private void btnAccesar_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format(
                           "SELECT RTRIM(contrasena) contrasena, tipousuario, RTRIM(status) status, nombre, idempresa " +
                           "FROM dbo.usuarios " +
                           "WHERE usuario = '{0}'" ,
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
                    CorteDeCaja corteCaja = new CorteDeCaja();

                    tipo2 = lDataAccess.Renglon["tipousuario"].ToString();
                    recibosPagos.validado = validado2;
                    canjear.validado = validado2;
                    canjear.tipo = tipo2;
                    corteCaja.validado = validado2;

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
