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
    public partial class Distribuidoras : Common
    {
        int numDistribuidor = 0;
        bool Modificar= false;

        public string IdCliente { get; set; }
        
        public Distribuidoras()
        {
            InitializeComponent();
        }

        private void Distribuidoras_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsDatos.v_colonias' table. You can move, or remove it, as needed.
            this.v_coloniasTableAdapter.Fill(this.dsDatos.v_colonias);
            // TODO: This line of code loads data into the 'dsDatos.identificaciones' table. You can move, or remove it, as needed.
            this.identificacionesTableAdapter.Fill(this.dsDatos.identificaciones);
            deFechaAlta.EditValue = DateTime.Now;

            try
            {
                lDataAccess.SQL = "SELECT dbo.f_numdistribuidor() numdistribuidor";
                lDataAccess.Buscar_Primero();
                numDistribuidor = Convert.ToInt32(lDataAccess.Renglon["numdistribuidor"]);
                txtNumDistribuidora.Text = numDistribuidor.ToString();
            }
            catch 
            {
                txtNumDistribuidora.Text = "1";
            }
        }

        void LoadSuburbs()
        {
            lDataAccess.SQL = "";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            dxErrors.ClearErrors();

            if (txtNombreUno.Text.Equals(string.Empty))
            { ErrorPorCampoRequerido(txtNombreUno); return; }

            if (txtPaterno.Text.Equals(string.Empty))
            { ErrorPorCampoRequerido(txtPaterno); return; }

            if (txtMaterno.Text.Equals(string.Empty))
            { ErrorPorCampoRequerido(txtMaterno); return; }

            

            //if (picFotografia.Image == null)
            //{ ErrorPorCampoRequerido(picFotografia); return; }

            if (Modificar)
            {
                numDistribuidor = Convert.ToInt32(txtNumDistribuidora.Text);
                lDataAccess.SQL = String.Format(
                    "UPDATE clientes SET nombre1 = '{0}', nombre2 = '{1}', " +
                    "appaterno = '{2}', apmaterno = '{3}', identificacion = '{4}', " +
                    "calle = '{5}', colonia = '{6}', codpostal = {7}, estado = '{8}'," +
                    "municipio = '{9}', numidentificacion = '{10}', telefono = '{11}', status = '{12}', " +
                    "email = '{13}', credito = {14} " +
                    "WHERE numdistribuidor = {15}",
                    txtNombreUno.Text,
                    txtNombreDos.Text,
                    txtPaterno.Text,
                    txtMaterno.Text,
                    Convert.ToInt32(cbbIdentificaciones.EditValue),
                    txtCalleNumero.Text,
                    cbbColonias.Text,
                    txtCP.Text,
                    txtEstado.Text,
                    txtMunicipio.Text,
                    txtNumIdentificacion.Text,
                    txtTelefono.Text,
                    toggleStatus.EditValue,
                    txtCorreoElectronico.Text,
                    Convert.ToDecimal(spinCredito.EditValue),
                    Convert.ToInt32(txtNumDistribuidora.Text)
                    );
                lDataAccess.Ejecutar();


                lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE numdistribuidor = {0}", Convert.ToInt32(txtNumDistribuidora.Text));

                lDataAccess.Buscar_Primero();

                int iddist = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

                lDataAccess.SQL = String.Format("UPDATE usuariosapp SET status = '{0}' WHERE iddistribuidor = {1}", toggleStatus.EditValue, iddist);

                lDataAccess.Ejecutar();



            }
            else
            {
                numDistribuidor = Convert.ToInt32(txtNumDistribuidora.Text);
                lDataAccess.SQL = String.Format(
                    "INSERT INTO clientes(idempresa, nombre1, nombre2, appaterno, apmaterno, identificacion, calle, colonia, codpostal, estado, " +
                    "municipio, telefono, credito, numidentificacion, email, fecha, numdistribuidor, tipocliente, usuario) " +
                    "VALUES ({0}, '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', {8}, '{9}', " +
                    "       '{10}', '{11}', {12}, '{13}', '{14}', '{15}', {16}, 'D', '{17}'); SELECT SCOPE_IDENTITY();",
                    IdEmpresa,
                    txtNombreUno.Text,
                    txtNombreDos.Text,
                    txtPaterno.Text,
                    txtMaterno.Text,
                    Convert.ToInt32(cbbIdentificaciones.EditValue),
                    txtCalleNumero.Text,
                    cbbColonias.Text,
                    txtCP.Text,
                    txtEstado.Text,
                    txtMunicipio.Text,
                    txtTelefono.Text,
                    Convert.ToDecimal(spinCredito.EditValue),
                    txtNumIdentificacion.Text,
                    txtCorreoElectronico.Text,
                    DateTimeFormat(deFechaAlta.DateTime),
                    numDistribuidor,
                    User
                    );

                IdCliente = lDataAccess.EjecutarScalar();

                lDataAccess.SQL = String.Format("INSERT INTO liberarlistados(idcliente, status, fechalistado) VALUES({0}, 'S', '1990-01-01 00:00:00.000')", IdCliente);
                lDataAccess.Ejecutar();
            }

            if (!lDataAccess.Error.Equals(string.Empty))
            {
                MessageBox.Show("Error al intentar guardar la información de la Distribuidora.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                UploadImageToServer(picFotografia, PhotographPrefix + IdCliente);
                UploadImageToServer(picFirma, PhotographFirm + IdCliente);
                UploadImageToServer(picIdFrontal, PhotographCredentialFront + IdCliente);
                UploadImageToServer(picIdTrasera, PhotographCredentialBack + IdCliente);

                lDataAccess.SQL = String.Format(
                    "UPDATE clientes " +
                    "SET fotonombre  = '{0}', " +
                    "    credencial1 = '{1}', " +
                    "    credencial2 = '{2}', " +
                    "    firma       = '{3}' " +
                    "WHERE idcliente = {4}",
                    ImagesPath + PhotographPrefix + IdCliente + PhotographFileExtension,
                    ImagesPath + PhotographCredentialFront + IdCliente + PhotographFileExtension,
                    ImagesPath + PhotographCredentialBack + IdCliente + PhotographFileExtension,
                    ImagesPath + PhotographFirm + IdCliente + PhotographFileExtension,
                    IdCliente
                    );

                lDataAccess.Ejecutar();
                if (!lDataAccess.Error.Equals(string.Empty))
                {
                    MessageBox.Show("Error al intentar guardar la información de las fotografías de la Distribuidora.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("La información del nuevo Distribuidor se guardó de manera correcta", "OPERACIÓN EXITOSA", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
        }

        private void ErrorPorCampoRequerido(Control ctrl)
        {
            dxErrors.SetError(ctrl, "Campo Requerido");
            return;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnColonias_Click(object sender, EventArgs e)
        {
            Colonias frmColonias = new Colonias();
            if (frmColonias.ShowDialog() == DialogResult.OK)
            {
                this.v_coloniasTableAdapter.Fill(this.dsDatos.v_colonias);
            }
        }

        void LimpiarCampos()
        {
            txtNombreUno.Text = string.Empty;
            txtNombreDos.Text = string.Empty;
            txtPaterno.Text = string.Empty;
            txtMaterno.Text = string.Empty;
            cbbIdentificaciones.Text = string.Empty;
            txtCalleNumero.Text = string.Empty;
            cbbColonias.Text = string.Empty;
            txtCP.Text = string.Empty;
            txtEstado.Text = string.Empty;
            txtMunicipio.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            spinCredito.Value = 0;
            txtNumIdentificacion.Text = string.Empty;
            txtCorreoElectronico.Text = string.Empty;
            deFechaAlta.DateTime = DateTime.Now;

            picFotografia.Image = picFirma.Image = picIdFrontal.Image = picIdTrasera.Image = null;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            
            using (dsDatos datos = new dsDatos())
            {
                int intNumDistribuidor = Convert.ToInt32(txtNumDistribuidora.Text);
                lDataAccess.SQL = String.Format(
                    "SELECT * FROM clientes WHERE numdistribuidor = {0}",
                    intNumDistribuidor);

                lDataAccess.Buscar_Primero();
                DataRow distribuidora = lDataAccess.Renglon;
                //try
                //{
                    IdCliente = distribuidora["idcliente"].ToString().Trim();
                    txtPaterno.Text = distribuidora["appaterno"].ToString().Trim();
                    txtMaterno.Text = distribuidora["apmaterno"].ToString().Trim();
                    txtNombreUno.Text = distribuidora["nombre1"].ToString().Trim();
                    txtNombreDos.Text = distribuidora["nombre2"].ToString().Trim();
                    cbbIdentificaciones.EditValue = distribuidora["identificacion"];
                    txtCalleNumero.Text = distribuidora["calle"].ToString().Trim();

                //string colonia = "";

                //    lDataAccess.SQL = String.Format("SELECT RTRIM(descripcion) descripcion FROM colonias WHERE idcolonia = {0}", Convert.ToInt32(distribuidora["colonia"].ToString().Trim()));
                //    lDataAccess.Buscar_Primero();
                //   colonia = lDataAccess.Renglon["descripcion"].ToString();

                cbbColonias.Text = distribuidora["colonia"].ToString();
                //cbbColonias.Text = colonia;
                
                txtCP.Text = distribuidora["codpostal"].ToString().Trim();
                    txtMunicipio.Text = distribuidora["municipio"].ToString().Trim();
                    txtEstado.Text = distribuidora["estado"].ToString().Trim();
                    txtTelefono.Text = distribuidora["telefono"].ToString().Trim();
                    spinCredito.EditValue = Convert.ToDecimal(distribuidora["credito"]);
                    txtNumIdentificacion.Text = distribuidora["numidentificacion"].ToString().Trim();
                    txtCorreoElectronico.Text = distribuidora["email"].ToString().Trim();
                    deFechaAlta.EditValue = distribuidora["fecha"];
                    toggleStatus.EditValue = distribuidora["status"].ToString().Trim();

                    MuestraFoto(picFotografia, distribuidora["FOTONOMBRE"].ToString().Trim());
                    MuestraFoto(picIdFrontal, distribuidora["CREDENCIAL1"].ToString().Trim());
                    MuestraFoto(picIdTrasera, distribuidora["CREDENCIAL2"].ToString().Trim());
                    MuestraFoto(picFirma, distribuidora["FIRMA"].ToString().Trim());

                    Modificar = true;
                //}
                //catch(Exception exc) {
                //    MessageBox.Show(exc.Message);
                //}
            }
        }
    }
}
