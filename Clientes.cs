using DevExpress.XtraEditors;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace ValesOro
{
    public partial class Clientes : Common
    {
        DataRow drCliente;
        bool Modificar = false;

        string IdCliente { get; set; }

        public Clientes()
        {
            InitializeComponent();
        }

        public Clientes(DataRow ipCliente)
        {
            InitializeComponent();
            try
            {
                this.drCliente = ipCliente;
                Modificar = true;
            }
            catch
            {
                Modificar = false;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            string direccion = "", tipocalle = "";

            if (rdbcalle.Checked)
                tipocalle = "Calle";

            if (rdbavenida.Checked)
                tipocalle = "Avenida";

            if (rdbboulevard.Checked)
                tipocalle = "Boulevard";

            if (rbdprivada.Checked)
                tipocalle = "Privada";

            if (rdbcarretera.Checked)
                tipocalle = "Circuito";

            if (rdbandador.Checked)
                tipocalle = "Andador";

            if (!chckSN.Checked)
            {
                if (txtinterior.Text != "")
                    direccion = tipocalle + " " + txtCalleNumero.Text.Trim() + " " + txtnumero.Text.Trim() + " INT. " + txtinterior.Text;
                else
                    direccion = tipocalle + " " + txtCalleNumero.Text.Trim() + " " + txtnumero.Text.Trim();

            }
            else
                direccion = tipocalle + " " + txtCalleNumero.Text.Trim() + " S/N";


            if (Modificar)
            {

                //lDataAccess.SQL = String.Format("SELECT descripcion FROM alertas2 WHERE idcliente = {0}", IdCliente);
                //lDataAccess.Buscar_Primero();

               



                    lDataAccess.SQL = String.Format(
                   "UPDATE clientes SET " +
                   "   appaterno = '{0}', " +
                   "   apmaterno = '{1}', " +
                   "   nombre1 = '{2}', " +
                   "   nombre2 = '{3}', " +
                   "   identificacion = {4}, " +
                   "   calle = '{5}', " +
                   "   colonia = '{6}', " +
                   "   codpostal = {7}, " +
                   "   estado = '{8}', " +
                   "   municipio = '{9}', " +
                   "   numidentificacion = '{10}', " +
                   "   telefono = '{11}', " +
                   "   status = '{12}', " +
             
                   "   rfc = '{13}', " +
                   "   fecha = '{14}', " +
                   "   usuario = '{15}', " +
                   "   avisoprivacidad = '{16}', " +
                   "entrecalle1 = '{18}'," +
                   "entrecalle2 = '{19}'" +
                   "WHERE idcliente = {17}",
                   txtPaterno.Text.Trim(),
                   txtMaterno.Text.Trim(),
                   txtNombreUno.Text.Trim(),
                   txtNombreDos.Text.Trim(),
                   Convert.ToInt16(cbbIdentificaciones.EditValue),
                   direccion.ToUpper(),
                   cbbColonias.Text,
                   txtCP.Text.Trim(),
                   txtEstado.Text.Trim(),
                   txtMunicipio.Text.Trim(),
                   txtNumIdentificacion.Text.Trim(),
                   txtTelefono.Text.Trim(),
                   toggleStatus.EditValue,
                   txtRFC.Text.Trim(),
                   DateTimeFormat(DateTime.Now),
                   User,
                   txtNumAvisoPrivacidad.Text.Trim(),
                   IdCliente,
                   txtentrecalle1.Text,
                   txtentrecalle2.Text

                   );

                    lDataAccess.Ejecutar();

                lDataAccess.SQL = String.Format("UPDATE usuariosapp SET status = '{0}' WHERE iddistribuidor = {1}", toggleStatus.EditValue, IdCliente);
                lDataAccess.Ejecutar();

            }
            else
            {

                lDataAccess.SQL = String.Format("SELECT RTRIM(appaterno) appaterno, RTRIM(apmaterno) apmaterno, RTRIM(nombre1) nombre1, RTRIM(nombre2) nombre2 FROM clientes WHERE appaterno = '{0}' AND apmaterno = '{1}' AND nombre1 = '{2}' AND nombre2 = '{3}'", 
                    txtPaterno.Text, 
                    txtMaterno.Text, 
                    txtNombreUno.Text, 
                    txtNombreDos.Text
                    );
                lDataAccess.Buscar_Primero();
               if (lDataAccess.Renglon != null) //Vale sin usar o sin asignar
                {
                    

                    string message = "EL CLIENTE QUE DESEA GUARDAR, YA ESTA REGISTRADO. \n SI SE TRATA DE UN HOMONIMO PRESIONE 'SI'.";

                    string caption = "¡Advertencia!";
                    var result = MessageBox.Show(message, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        lDataAccess.SQL = String.Format(
                        "INSERT INTO clientes(idempresa, appaterno, apmaterno, nombre1, nombre2, identificacion, calle, colonia, codpostal, estado, municipio, " +
                        "   numidentificacion, telefono, status, rfc, fecha, usuario, avisoprivacidad, entrecalle1, entrecalle2) " +
                        "VALUES({17}, '{0}', '{1}', '{2}', '{3}', {4}, '{5}', '{6}', {7}, '{8}', '{9}', " +
                        "   '{10}', '{11}', '{12}', {18},'{13}', '{14}', '{15}', '{18}', '{19}'); SELECT SCOPE_IDENTITY();",
                        txtPaterno.Text,
                        txtMaterno.Text,
                        txtNombreUno.Text,
                        txtNombreDos.Text,
                        Convert.ToInt16(cbbIdentificaciones.EditValue),
                        direccion.ToUpper(),
                        cbbColonias.Text,
                        txtCP.Text,
                        txtEstado.Text,
                        txtMunicipio.Text,
                        txtNumIdentificacion.Text,
                        txtTelefono.Text,
                        toggleStatus.EditValue,
                        txtRFC.Text,
                        DateTimeFormat(DateTime.Now),
                        User,
                        txtNumAvisoPrivacidad.Text,
                        IdEmpresa,
                        txtentrecalle1.Text,
                        txtentrecalle2.Text
                        
                        );

                        lDataAccess.Ejecutar();
                    }
                    if(result == DialogResult.No)
                    {
                        this.Close();
                    }
                }
                
                else
                {

                    lDataAccess.SQL = String.Format(
                    "INSERT INTO clientes(idempresa, appaterno, apmaterno, nombre1, nombre2, identificacion, calle, colonia, codpostal, estado, municipio, " +
                    "   numidentificacion, telefono, status, rfc, fecha, usuario, avisoprivacidad, entrecalle1, entrecalle2) " +
                    "VALUES({17}, '{0}', '{1}', '{2}', '{3}', {4}, '{5}', '{6}', {7}, '{8}', '{9}', " +
                    "   '{10}', '{11}', '{12}', '{13}', '{14}', '{15}', '{16}' , '{18}', '{19}'); SELECT SCOPE_IDENTITY();",
                    txtPaterno.Text,
                    txtMaterno.Text,
                    txtNombreUno.Text,
                    txtNombreDos.Text,
                    Convert.ToInt16(cbbIdentificaciones.EditValue),
                   direccion.ToUpper(),
                    cbbColonias.Text,
                    txtCP.Text,
                    txtEstado.Text,
                    txtMunicipio.Text,
                    txtNumIdentificacion.Text,
                    txtTelefono.Text,
                    toggleStatus.EditValue,
                    txtRFC.Text,
                    DateTimeFormat(DateTime.Now),
                    User,
                    txtNumAvisoPrivacidad.Text,
                    IdEmpresa,
                    txtentrecalle1.Text,
                    txtentrecalle2.Text
                    );

                     lDataAccess.Ejecutar();
                }
            }
            
            if (!lDataAccess.Error.Equals(string.Empty))
            {
                MessageBox.Show("Error al intentar guardar la información del Cliente.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {

                lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE nombre1 = '{0}' AND nombre2 = '{1}' AND appaterno = '{2}' AND apmaterno = '{3}'", txtNombreUno.Text, txtNombreDos.Text, txtPaterno.Text, txtMaterno.Text);
                lDataAccess.Buscar_Primero();
                IdCliente = lDataAccess.Renglon["idcliente"].ToString();

                
                UploadImageToServer(picFotografia, PhotographPrefix + IdCliente);
                UploadImageToServer(picIdFrontal, PhotographCredentialFront + IdCliente);
                UploadImageToServer(picIdTrasera, PhotographCredentialBack + IdCliente);

                lDataAccess.SQL = String.Format(
                    "UPDATE clientes " +
                    "SET fotonombre  = '{0}', " +
                    "    credencial1 = '{1}', " +
                    "    credencial2 = '{2}' " +
                    "WHERE idcliente = {3}",
                    ImagesPath + PhotographPrefix + IdCliente + PhotographFileExtension,
                    ImagesPath + PhotographCredentialFront + IdCliente + PhotographFileExtension,
                    ImagesPath + PhotographCredentialBack + IdCliente + PhotographFileExtension,
                    IdCliente
                    );

                lDataAccess.Ejecutar();
                if (!lDataAccess.Error.Equals(string.Empty))
                {
                    MessageBox.Show("Error al intentar guardar la información de las fotografías del Cliente.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("La información del nuevo Cliente se guardó de manera correcta", "OPERACIÓN EXITOSA", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
        }

        void LimpiarCampos()
        {
            txtNombreUno.Text = string.Empty;
            txtNombreDos.Text = string.Empty;
            txtPaterno.Text = string.Empty;
            txtMaterno.Text = string.Empty;
            cbbIdentificaciones.Text = string.Empty;
            cbbIdentificaciones.EditValue = -1;
            txtCalleNumero.Text = string.Empty;
            cbbColonias.Text = string.Empty;
            cbbColonias.EditValue = -1;
            txtCP.Text = string.Empty;
            txtEstado.Text = string.Empty;
            txtMunicipio.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtNumIdentificacion.Text = string.Empty;
            txtNumAvisoPrivacidad.Text = string.Empty;
            txtRFC.Text = string.Empty;
            txtentrecalle1.Text = string.Empty;
            txtentrecalle2.Text = string.Empty;

            picFotografia.Image = picIdFrontal.Image = picIdTrasera.Image = null;
        }

        private void Clientes_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsDatos.v_colonias' table. You can move, or remove it, as needed.
            this.v_coloniasTableAdapter.Fill(this.dsDatos.v_colonias);
            // TODO: This line of code loads data into the 'dsDatos.identificaciones' table. You can move, or remove it, as needed.
            this.identificacionesTableAdapter.Fill(this.dsDatos.identificaciones);

            //txtnumero.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            ////txtnumero.Properties.Mask.EditMask = "n2";
            //txtnumero.Properties.Mask.UseMaskAsDisplayFormat = true;
            if (Modificar)
            {
                ObtenerDatosCliente();
            }
           

        }

        private void ObtenerDatosCliente()
        {



            IdCliente = drCliente["IDCLIENTE"].ToString();
            txtNombreUno.Text = drCliente["NOMBRE1"].ToString();
            txtNombreDos.Text = drCliente["NOMBRE2"].ToString();
            txtPaterno.Text = drCliente["APPATERNO"].ToString();
            txtMaterno.Text = drCliente["APMATERNO"].ToString();
            cbbIdentificaciones.EditValue = drCliente["IDENTIFICACION"];
            //txtCalleNumero.Text = drCliente["CALLE"].ToString();
            cbbColonias.EditValue = cbbColonias.Properties.GetKeyValueByDisplayText(drCliente["COLONIA"].ToString().Trim());
            if (cbbColonias.EditValue == null)
                cbbColonias.Text = drCliente["COLONIA"].ToString().Trim();
            txtCP.Text = drCliente["CODPOSTAL"].ToString();
            txtEstado.Text = drCliente["ESTADO"].ToString();
            txtMunicipio.Text = drCliente["MUNICIPIO"].ToString();
            txtTelefono.Text = drCliente["TELEFONO"].ToString();
            txtNumIdentificacion.Text = drCliente["NUMIDENTIFICACION"].ToString();
            txtNumAvisoPrivacidad.Text = drCliente["AVISOPRIVACIDAD"].ToString();
            txtRFC.Text = drCliente["RFC"].ToString();
            toggleStatus.EditValue = drCliente["STATUS"].ToString().Trim();

            lDataAccess.SQL = String.Format("SELECT entrecalle1, entrecalle2 FROM clientes WHERE idcliente  = {0}", IdCliente);
            lDataAccess.Buscar_Primero();
            string entrecalle1 = "", entrecalle2 = "";


          

            if(lDataAccess.Renglon != null)
            {
                entrecalle1 = lDataAccess.Renglon["entrecalle1"].ToString();
                entrecalle2 = lDataAccess.Renglon["entrecalle2"].ToString();
                txtentrecalle1.Text = entrecalle1;
                txtentrecalle2.Text = entrecalle2;
            }
            else
            {
                txtentrecalle1.Text = "";
                txtentrecalle2.Text = "";
            }


            lDataAccess.SQL = String.Format("SELECT RTRIM(calle) calle FROM clientes WHERE idcliente = {0}", IdCliente);
            lDataAccess.Buscar_Primero();
            string calle = lDataAccess.Renglon["calle"].ToString();

            string[] valores = calle.Split(' ');
            string tipo = valores[0];
            string numero = valores[valores.Length - 1];

            string resto = "";

            if (valores.Length <= 1)
            {

            }
            else
            {
                if ((valores[valores.Length - 2]) == "INT.")
                {
                    for (int i = 1; i < valores.Length - 3; i++)
                    {
                        resto = resto + " " + valores[i];
                    }
                }
                else
                {
                    for (int i = 1; i < valores.Length - 1; i++)
                    {
                        resto = resto + " " + valores[i];
                    }
                }



                string direccioncompleta = tipo + " " + resto + " " + numero;

                if (tipo == "CALLE")
                    rdbcalle.Checked = true;
                if (tipo == "AVENIDA")
                    rdbavenida.Checked = true;
                if (tipo == "BOULEVARD")
                    rdbboulevard.Checked = true;
                if (tipo == "PRIVADA")
                    rbdprivada.Checked = true;
                if (tipo == "CIRCUITO")
                    rdbcarretera.Checked = true;
                if (tipo == "ANDADOR")
                    rdbandador.Checked = true;




                if ((valores[valores.Length - 2]) == "INT.")
                {
                    txtinterior.Text = valores[valores.Length - 1].ToString();
                    txtnumero.Text = valores[valores.Length - 3].ToString();
                    txtCalleNumero.Text = resto;
                }
                else
                {
                    if (numero == "S/N")
                    {
                        chckSN.Checked = true;
                        txtCalleNumero.Text = resto;
                    }
                    else
                    {
                        txtnumero.Text = valores[valores.Length - 1].ToString();

                        chckSN.Checked = false;
                        txtCalleNumero.Text = resto;
                    }
                }
            }


            lDataAccess.SQL = String.Format("SELECT REPLACE(c.fotonombre, 'Imagenes\\', 'ImagenesRENTIA\\') fotonombre, " +
                "REPLACE(c.credencial1, 'Imagenes\\', 'ImagenesRENTIA\\') credencial1,  " +
                "REPLACE(c.credencial2, 'Imagenes\\', 'ImagenesRENTIA\\') credencial2 " +
                "FROM clientes c WHERE c.idcliente = {0}", IdCliente);
            lDataAccess.Buscar_Primero();
            string fotonombre = lDataAccess.Renglon["fotonombre"].ToString();
            string credencial1 = lDataAccess.Renglon["credencial1"].ToString();
            string credencial2 = lDataAccess.Renglon["credencial2"].ToString();


            try
            {
                
                MuestraFoto(picFotografia, fotonombre);
                MuestraFoto(picIdFrontal, credencial1);
            }
            catch
            { }
        }

        private void groupControl1_Paint(object sender, PaintEventArgs e)
        {

        }
        
        private void Button1_Click(object sender, EventArgs e)
        {
            
        }

        private void Cmbalerta_SelectedValueChanged(object sender, EventArgs e)
        {
           
        }

        private void TxtCalleNumero_TextChanged(object sender, EventArgs e)
        {
      
        }

        private void ChckSN_CheckedChanged(object sender, EventArgs e)
        {
            if (chckSN.Checked)
            {
                txtnumero.Enabled = false;
                txtinterior.Enabled = false;
                txtnumero.Text = "";
                txtinterior.Text = "";
            }
            else
            {
                txtnumero.Enabled = true;
                txtinterior.Enabled = true;
            }
            
                
        }
    }
}
