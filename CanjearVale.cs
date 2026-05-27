
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ValesOro
{
    public partial class CanjearVale : Common
    {
        DataTable dtPeriods;
        public object IdDistribuidor { get; private set; }
        ValidacionImprimir FrmValImp = new ValidacionImprimir();
        public ulong IdVale { get; set; }
        Decimal montoTotal = 0;
        Decimal capital = 0;
        Decimal montoVale = 0;
        public bool validado;
        public string tipo;
        public string nombreusu;
        public int IdBono;

        public CanjearVale()
        {
            InitializeComponent();
        }

        private Decimal CalculateTotalDoubt(DataRow ipTicketConditions, Decimal ipAmmount)
        {
            var interest = Convert.ToDecimal(ipTicketConditions["INTERES"]);
            var period = Convert.ToInt16(ipTicketConditions["PERIODO"]);
            decimal partialPay = ipAmmount / period;
            capital = partialPay;
            decimal payInterest = ipAmmount * interest / 100;
            decimal payPlusInterest = partialPay + payInterest;
            decimal totalDoubt = payPlusInterest * period;
            CreatePaymentsSchedule(totalDoubt, payPlusInterest, period);
            return totalDoubt;
        }

        private void CheckExchangeConditions()
        {
            //   if (!chkdigital.Checked)
            // {
            try
            {
                DataRowView row = lkeMontoVale.Properties.GetDataSourceRowByKeyValue(lkeMontoVale.EditValue) as DataRowView;
                var monto = row["MONTO"];
                montoVale = Convert.ToDecimal(monto);

                lDataAccess.SQL = String.Format("SELECT tipocliente FROM clientes WHERE idcliente = {0}", lkeClientes.EditValue);
                lDataAccess.Buscar_Primero();
                string tipo = lDataAccess.Renglon["tipocliente"].ToString();
            }
            catch
            {
            
            }
        //    }
          /*  else
            {
                monto = Convert.ToInt32(lkeMontoVale.EditValue);
                montoVale = monto;
            }
          
           */

         






            if (!chkdigital.Checked)
            {
                 lDataAccess.SQL = String.Format(
               "SELECT periodo, interes, interes * 2 interesmensual " +
               "FROM tiposprestamodetalle " +
               "WHERE idtipoprestamo = {0} " +
               "AND monto = {1}",
               lkeTipoPrestamo.EditValue,
               montoVale);
                lDataAccess.Buscar_Primero();
            }
            else
            {
                lDataAccess.SQL = String.Format(
              "SELECT periodo, interes, interes * 2 interesmensual " +
              "FROM tiposprestamodetalle " +
              "WHERE idtipoprestamo = {0} " +
              "AND monto = {1}",


                        
              lkeTipoPrestamo.EditValue,
              montoVale);
                lDataAccess.Buscar_Primero();
            }

  
              
            





              
            if (lDataAccess.Renglon == null)
                MessageBox.Show("No se encontró información para el monto y el periodo elegidos\nVerifique e intente de nuevo", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                txtInteresQuincenal.Text = Convert.ToDecimal(lDataAccess.Renglon["INTERES"]).ToString("0.00");
                txtInteresMensual.Text = Convert.ToDecimal(lDataAccess.Renglon["INTERESMENSUAL"]).ToString("0.00");
                montoTotal = CalculateTotalDoubt(lDataAccess.Renglon, montoVale);
                txtSaldoFinal.Text = montoTotal.ToString("0,000");
                //if (Convert.ToInt32(monto) == 7000)
                //{
                   
                //}
            }
           
        }

        void CheckTicketStatus()
        {

      

            if (txtNumVale.Text.Equals(string.Empty)) return;

            txtDistribuidor.Text = string.Empty;

            //Checar datos del distribuidor del vale

            if (!chkdigital.Checked)
            {
                lDataAccess.SQL = String.Format(
             "SELECT vc.* " +
             "FROM vales v, v_listadistribuidores vc " +
             "WHERE v.idcliente = vc.idcliente " +
             "AND folio = {0}",
             txtNumVale.Text
             );
                lDataAccess.Buscar_Primero();

                if (lDataAccess.Renglon == null) //El vale no ha sido asignado a ningún distribuidor
                {                             //Pregunta sobre si se desea asignar el vale a un distribuidor
                    if (MessageBox.Show("El vale con el folio " + txtNumVale.Text + " no ha sido asignado a ningún distribuidor aún.\n¿Desea hacerlo ahora?", "INFORMACIÓN", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        AsignarVales frmAsignarVales = new AsignarVales();
                        frmAsignarVales.ShowDialog();
                    }
                    else
                    {

                        txtNumVale.Text = "";
                        return;
                    }
                }
                else
                {
                    try
                    {
                        IdDistribuidor = lDataAccess.Renglon["IDCLIENTE"];
                        txtDistribuidor.Text = lDataAccess.Renglon["NOMBRE"].ToString();
                        try
                        {
                            MuestraFoto(picFirma, lDataAccess.Renglon["FIRMA"].ToString());
                            //picFirma.Image = Image.FromFile(lDataAccess.Renglon["FIRMA"].ToString());
                        }
                        catch
                        {
                            picFirma.Image = null;
                        }
                    }
                    catch { }
                }
            }
            else
            {
                lDataAccess.SQL = String.Format(
                "SELECT vc.* " +
                "FROM valesvirtuales v, v_listadistribuidores vc " +
                "WHERE v.iddist = vc.idcliente " +
                "AND folio = {0}",
                txtNumVale.Text
                );
                lDataAccess.Buscar_Primero();

                if (lDataAccess.Renglon == null) //El vale no ha sido asignado a ningún distribuidor
                {                             //Pregunta sobre si se desea asignar el vale a un distribuidor
                    if (MessageBox.Show("El vale con el folio " + txtNumVale.Text + " no ha sido asignado a ningún distribuidor aún.\n¿Desea hacerlo ahora?", "INFORMACIÓN", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        AsignarVales frmAsignarVales = new AsignarVales();
                        frmAsignarVales.ShowDialog();
                    }
                    else
                    {

                        txtNumVale.Text = "";
                        return;
                    }
                }
                else
                {
                    try
                    {
                        IdDistribuidor = lDataAccess.Renglon["IDCLIENTE"];
                        txtDistribuidor.Text = lDataAccess.Renglon["NOMBRE"].ToString();
                        try
                        {
                            MuestraFoto(picFirma, lDataAccess.Renglon["FIRMA"].ToString());
                            //picFirma.Image = Image.FromFile(lDataAccess.Renglon["FIRMA"].ToString());
                        }
                        catch
                        {
                            picFirma.Image = null;
                        }
                    }
                    catch { }
                }
            }



         

       
            //Checar si el vale ya fue usado

            if (!chkdigital.Checked)
            {
                lDataAccess.SQL = String.Format(
               "SELECT idpagare, status FROM vales WHERE folio = {0}",
               txtNumVale.Text
               );
                lDataAccess.Buscar_Primero();
            }
            else
            {
                lDataAccess.SQL = String.Format(
            "SELECT idpagare, status FROM valesvirtuales WHERE folio = {0}",
            txtNumVale.Text
            );
                lDataAccess.Buscar_Primero();
            }


           
            if (lDataAccess.Renglon != null) //Vale sin usar o sin asignar
            {
                if (lDataAccess.Renglon["status"].ToString() == "A" || lDataAccess.Renglon == null || lDataAccess.Renglon["status"] is DBNull)
                {


                  
                    
                    
                    


                }
                else
                {
                    MessageBox.Show("El vale con el folio " + txtNumVale.Text + " esta bloqueado. \nPor favor, revise e intente de nuevo", "INFORMACIÓN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                } 


            }
            else //El vale ya fue usado
            {
                MessageBox.Show("El vale con el folio " + txtNumVale.Text + " ya fue utilizado.\nPor favor, revise e intente de nuevo", "INFORMACIÓN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        
        }

        DateTime paymentEnds;

        void CreatePaymentsSchedule(decimal totalAmount, decimal paymentAmount, int period)
        {
            CreatePaymentsScheduleDT();
            DataRow dr;
            //DateTime paymentDate = DateTime.Today;
            DateTime paymentDate = dateFechaPagare.DateTime;

            for (int i = 0; i < period; i++)
            {
                dr = dtPeriods.NewRow();
                dr["NUM_PAGO"] = i + 1;
                if (paymentDate.Day >= 1 && paymentDate.Day <= 15)
                    paymentDate = new DateTime(paymentDate.Year, paymentDate.Month,
                        DateTime.DaysInMonth(paymentDate.Year, paymentDate.Month));
                else
                {
                    paymentDate = new DateTime(paymentDate.Year, paymentDate.Month,
                        DateTime.DaysInMonth(paymentDate.Year, paymentDate.Month));
                    paymentDate = paymentDate.AddDays(15);
                }
                dr["FECHA_PAGO"] = paymentDate;
                dr["CANTIDAD"] = decimal.Round(paymentAmount);
                totalAmount = totalAmount - paymentAmount;
                dr["SALDO"] = decimal.Round(totalAmount);

                dtPeriods.Rows.Add(dr);
            }
            paymentEnds = paymentDate;
            dtPeriods.AcceptChanges();
            gcPeriods.DataSource = dtPeriods;
        }

        void CreatePaymentsScheduleDT()
        {
            dtPeriods = new DataTable("PaymentsSchedule");
            dtPeriods.Columns.Add("NUM_PAGO", typeof(int));
            dtPeriods.Columns.Add("FECHA_PAGO", typeof(DateTime));
            dtPeriods.Columns.Add("CANTIDAD", typeof(decimal));
            dtPeriods.Columns.Add("SALDO", typeof(decimal));
            dtPeriods.AcceptChanges();
        }

        void GetDebitHistory()
        {
            lDataAccess.SQL = String.Format(
            "SELECT * " +
            "FROM f_HistorialPagares({0})",
            Convert.ToInt32(lkeClientes.EditValue));

            gcHistorialPagares.DataSource = lDataAccess.Llena_Tabla();
        }
        
        private void lkeMontoVale_EditValueChanged(object sender, EventArgs e)
        {
            //MessageBox.Show(lkeMontoVale.EditValue.ToString());
            if (lkeTipoPrestamo.EditValue != null)
                CheckExchangeConditions();

            if(lkeMontoVale.Text == "$7,000.00")
            {
                MessageBox.Show("Para canjear un vale de $7000 el cliente debe de tener al menos dos pagares canjeados y pagados. \n Revise el historial del cliente porfavor.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lkeTipoPrestamo_EditValueChanged(object sender, EventArgs e)
        {
            dateFechaPagare.EditValue = DateTime.Now;

            if (lkeMontoVale.EditValue != null)
                CheckExchangeConditions();


            dateFechaPagare.EditValue = DateTime.Now;

        }

        private void Pagares_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsDatos.tipovales' table. You can move, or remove it, as needed.
            this.tipovalesTableAdapter.Fill(this.dsDatos.tipovales);
            // TODO: This line of code loads data into the 'dsDatos.tiposprestamo' table. You can move, or remove it, as needed.
            this.tiposprestamoTableAdapter.Fill(this.dsDatos.tiposprestamo);
            // TODO: This line of code loads data into the 'dsDatos.w_Clientes' table. You can move, or remove it, as needed.
            this.w_ClientesTableAdapter.Fill(this.dsDatos.w_Clientes);

            dateFechaPagare.Enabled = false;








        }

        void SearchClientInfo()
        {
            //try
            //{

                var idCliente = Convert.ToInt32(lkeClientes.EditValue);

                lDataAccess.SQL = String.Format("SELECT tipocliente FROM clientes WHERE idcliente = {0}", idCliente);
                lDataAccess.Buscar_Primero();
            string tipo = "";
                string tipoD = lDataAccess.Renglon["tipocliente"].ToString();


                lDataAccess.SQL = String.Format(
                    "SELECT c.idcliente, RTRIM(c.calle) calle, RTRIM(c.colonia) colonia, " +
                    "   c.codpostal, RTRIM(c.estado) estado, RTRIM(c.municipio) municipio, RTRIM(c.telefono) telefono, " +
                    "   RTRIM(i.descripcion) identificacion, RTRIM(c.numidentificacion) numidentificacion, c.rfc, c.avisoprivacidad,  " +
                    "   RTRIM(fotonombre) fotonombre, RTRIM(credencial1) credencial1, RTRIM(credencial2) credencial2 " +
                    "FROM clientes c, identificaciones i " +
                    "WHERE c.identificacion = i.ididentificacion " +
                    " AND idcliente = {0}",
                    idCliente);
                lDataAccess.Buscar_Primero();
                memoDatosCliente.Text = String.Format(
                    "DOMICILIO: {0} {8}" +
                    "{1} C.P. {2} {8}" +
                    "TEL. {4} {8}" +
                    "ID. {3} ({7}){8}" +
                    "R.F.C. {5} {8}" +
                    "AVISO PRIVACIDAD NUM. {6}",
                    lDataAccess.Renglon["CALLE"].ToString(),
                    lDataAccess.Renglon["COLONIA"].ToString(),
                    lDataAccess.Renglon["CODPOSTAL"].ToString(),
                    lDataAccess.Renglon["NUMIDENTIFICACION"].ToString(),
                    lDataAccess.Renglon["TELEFONO"].ToString(),
                    lDataAccess.Renglon["RFC"].ToString(),
                    lDataAccess.Renglon["AVISOPRIVACIDAD"].ToString(),
                    lDataAccess.Renglon["IDENTIFICACION"].ToString(),
                    Environment.NewLine);

                lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE calle = '{0}' AND colonia = '{1}'", lDataAccess.Renglon["CALLE"].ToString(), lDataAccess.Renglon["COLONIA"].ToString());
                dgvdirecciones.DataSource = lDataAccess.Llena_Tabla();
                int contador = 0;
                for (int i = 0; i < dgvdirecciones.Rows.Count - 1; i++)
                {
                    lDataAccess.SQL = String.Format("SELECT idpagare FROM pagares WHERE idcliente = {0} AND status = 'D'", Convert.ToInt32(dgvdirecciones[0, i].Value));
                    lDataAccess.Buscar_Primero();

                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["idpagare"] is DBNull)
                    {

                    }
                    else
                    {
                        contador++;
                    }


                }
                if (contador <= 2)
                { 


                if (tipoD == "D")
                { 
                    lkeMontoVale.Properties.DataSource = null;

                lDataAccess.SQL = String.Format("SELECT idtipovale, monto FROM tipovales WHERE descripcion = 'D'");
                    lkeMontoVale.Properties.DataSource = lDataAccess.Llena_Tabla();
                    lkeMontoVale.Properties.DisplayMember = "monto";
                    lkeMontoVale.Properties.ValueMember = "monto";






                    lDataAccess.SQL = String.Format("SELECT idtipoprestamo, descripcion FROM tiposprestamo WHERE status = 'D'");



                    lkeTipoPrestamo.Properties.DataSource = lDataAccess.Llena_Tabla();
                    lkeTipoPrestamo.Properties.DisplayMember = "descripcion";
                    lkeTipoPrestamo.Properties.ValueMember = "idtipoprestamo";



                }
                else
                {

                }




                //
                //lDataAccess.SQL = String.Format("SELECT niveldistribuidor FROM clientes WHERE idcliente = {0}", idCliente);
                //lDataAccess.Buscar_Primero();
                //if (lDataAccess.Renglon == null || lDataAccess.Renglon["niveldistribuidor"] is DBNull)
                //{
                //    MessageBox.Show("Cliente sin nivel favor de asignarle");
                //}
                //else
                //{
                //    //lDataAccess.SQL = String.Format("SELECT ", );
                //}

            }
                else
                {
                    MessageBox.Show("YA EXISTEN PAGARES CANJEADOS CON ESE DOMICILIO. \n SE NECESITA CLAVE ADMINISTRADOR PARA CONTINUAR.");
                    btnGuardar.Enabled = false;

                    FrmValImp.ShowDialog();
                    validado = FrmValImp.validado2;
                    tipo = FrmValImp.tipo2;
                    var usuarioo = FrmValImp.txtUser.Text;
                    nombreusu = FrmValImp.nombre;

                    if (tipo == "A" && validado)
                    {
                        btnGuardar.Enabled = true;

                    if (tipoD == "D")
                    {
            lkeMontoVale.Properties.DataSource = null;
                        lDataAccess.SQL = String.Format("SELECT idtipovale, monto FROM tipovales WHERE descripcion = 'D'");
                        lkeMontoVale.Properties.DataSource = lDataAccess.Llena_Tabla();
                        lkeMontoVale.Properties.DisplayMember = "monto";
                        lkeMontoVale.Properties.ValueMember = "monto";






                        lDataAccess.SQL = String.Format("SELECT idtipoprestamo, descripcion FROM tiposprestamo WHERE status = 'D'");



                        lkeTipoPrestamo.Properties.DataSource = lDataAccess.Llena_Tabla();
                        lkeTipoPrestamo.Properties.DisplayMember = "descripcion";
                        lkeTipoPrestamo.Properties.ValueMember = "idtipoprestamo";



                    }
                    else
                    {

                    }

                }

                 }
            //}
            //catch
            //{
            //    MessageBox.Show("Ha ocurrido un error al intentar consultar la información del cliente.\nFavor de verificar e intentar de nuevo", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            try
            {
                lDataAccess.SQL = String.Format(
                   "SELECT c.idcliente, RTRIM(c.calle) calle, RTRIM(c.colonia) colonia, " +
                   "   c.codpostal, RTRIM(c.estado) estado, RTRIM(c.municipio) municipio, RTRIM(c.telefono) telefono, " +
                   "   RTRIM(i.descripcion) identificacion, RTRIM(c.numidentificacion) numidentificacion, c.rfc, c.avisoprivacidad,  " +
                   "   RTRIM(fotonombre) fotonombre, RTRIM(credencial1) credencial1, RTRIM(credencial2) credencial2 " +
                   "FROM clientes c, identificaciones i " +
                   "WHERE c.identificacion = i.ididentificacion " +
                   " AND idcliente = {0}",
                   idCliente);
                lDataAccess.Buscar_Primero();


                picFotografia.Image = Image.FromFile(lDataAccess.Renglon["FOTONOMBRE"].ToString());
                picFrontal.Image = Image.FromFile(lDataAccess.Renglon["CREDENCIAL1"].ToString());
                picTrasera.Image = Image.FromFile(lDataAccess.Renglon["CREDENCIAL2"].ToString());
            }
            catch
            {
                MessageBox.Show("Imagen no encontrada, vaya a seleccion de Clientes y consulte  \n el cliente para pre-cargar las fotos. ");

                picFotografia.Image = null;
                picFrontal.Image = null;
                picTrasera.Image = null;
            }



        }


        int valevirtual = 0, foliovirtual = 0,  iddistvirtual = 0, plazo = 0;
        string clientenuevo = "", nombclientevirtual = "";
        int monto = 0;

      
        DateTime fechavalev;


        private void txtNumVale_Leave(object sender, EventArgs e)
        {
            
            if (chkdigital.Checked)
            {
                foliovirtual = Convert.ToInt32(txtNumVale.Text);

                lDataAccess.SQL = String.Format("SELECT idvale, folio, nombrecliente, iddist, clientenuevo, monto, plazo, fecha FROM valesvirtuales WHERE folio = {0} AND idpagare IS NULL", foliovirtual);

                lDataAccess.Buscar_Primero();

                valevirtual = Convert.ToInt32(lDataAccess.Renglon["idvale"]);
                foliovirtual = Convert.ToInt32(lDataAccess.Renglon["folio"]);
                nombclientevirtual = lDataAccess.Renglon["nombrecliente"].ToString();
                txtclientevirtual.Text = nombclientevirtual;
                iddistvirtual = Convert.ToInt32(lDataAccess.Renglon["iddist"]);
                plazo = Convert.ToInt32(lDataAccess.Renglon["plazo"]);
                clientenuevo = lDataAccess.Renglon["clientenuevo"].ToString();
                monto = Convert.ToInt32(lDataAccess.Renglon["monto"]);


                fechavalev = Convert.ToDateTime(lDataAccess.Renglon["fecha"]);

                DateTime fActual = DateTime.Now;

                TimeSpan diferencia = fActual - fechavalev;

                if(Convert.ToInt32(diferencia.Days) > 20)
                {
                    MessageBox.Show("El vale ingresado, tiene mas de 20 dias creado y se ha cancelado.");

                    lDataAccess.SQL = String.Format("UPDATE valesvirtuales SET status = 'C' WHERE FOLIO = {0}", foliovirtual);


                    lDataAccess.Ejecutar();
                }
                else
                {

                

                 
                    lkeMontoVale.EditValue = monto;
                    var idtipoprestamo = 0;
                    if (plazo != 0)
                    {
                        lDataAccess.SQL = String.Format("SELECT idtipoprestamo FROM tiposprestamodetalle WHERE monto = {0} AND periodo = {1}", monto, plazo);
                        lDataAccess.Buscar_Primero();
                        idtipoprestamo = Convert.ToInt32(lDataAccess.Renglon["idtipoprestamo"]);
                        lkeTipoPrestamo.EditValue = idtipoprestamo;
                    }


                    CheckTicketStatus();

                    CheckExchangeConditions();
                }




                



            }
            else
            {
                if (txtNumVale.Text != string.Empty)
                    CheckTicketStatus();
            }
       


        }

        string IdPagare { get; set; }





        private void btnGuardar_Click(object sender, EventArgs e)
        {

            try
            {
                int distribuidor = 0;
                if (!chkdigital.Checked)
                {

                
                lDataAccess.SQL = String.Format("SELECT idcliente FROM vales WHERE folio = {0} ", Convert.ToInt32(txtNumVale.Text));
                lDataAccess.Buscar_Primero();
                    distribuidor = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);
                }
                else
                {

                    lDataAccess.SQL = String.Format("SELECT iddist FROM valesvirtuales WHERE folio = {0} ", Convert.ToInt32(txtNumVale.Text));
                    lDataAccess.Buscar_Primero();
                    distribuidor = Convert.ToInt32(lDataAccess.Renglon["iddist"]);
                }
                

                lDataAccess.SQL = String.Format("SELECT status FROM clientes WHERE idcliente = {0}", distribuidor);
                lDataAccess.Buscar_Primero();
                string statusdist = lDataAccess.Renglon["status"].ToString();

                if (statusdist == "S")
                { 

                lDataAccess.SQL = String.Format("SELECT status FROM clientes WHERE idcliente = {0}", Convert.ToInt32(lkeClientes.EditValue));
                lDataAccess.Buscar_Primero();
                string statuscliente = lDataAccess.Renglon["status"].ToString();
                if (statuscliente == "S")
                {


                    string iddist = txtDistribuidor.Text;


                    string[] idsep;
                    idsep = iddist.Split(' ');
                    int numdist = Convert.ToInt32(idsep[0]);

                    lDataAccess.SQL = String.Format("SELECT dbo.f_CreditoDisponible({0}) creditodisponible", numdist);
                    lDataAccess.Buscar_Primero();
                    var credito = Convert.ToDecimal(lDataAccess.Renglon["creditodisponible"]);

                    lDataAccess.SQL = String.Format("SELECT idcliente FROM pagares WHERE idcliente = {0} AND status <> 'C' AND status <> 'X'", Convert.ToInt32(lkeClientes.EditValue));
                    lDataAccess.Buscar_Primero();


                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["idcliente"] is DBNull)
                    {



                        if (credito <= 0)
                        {
                            MessageBox.Show("Distribuidora con credito negativo, no se puede canjear el vale");
                        }

                        else
                        {



                            FrmValImp.ShowDialog();
                            validado = FrmValImp.validado2;
                            tipo = FrmValImp.tipo2;
                            var usuarioo = FrmValImp.txtUser.Text;
                            nombreusu = FrmValImp.nombre;

                            if (validado)
                            {




                                //Obtener datos desde Configuracion y Sucursal
                                lDataAccess.SQL = String.Format(
                                    "SELECT c.numpagare, s.serie " +
                                    "FROM configuracion c, sucursales s " +
                                    "WHERE c.idsucursal = s.idsucursal " +
                                    "AND s.idsucursal = {0}",
                                    IdSucursal);
                                lDataAccess.Buscar_Primero();
                                var numPagare = lDataAccess.Renglon["numpagare"].ToString();
                                var serie = lDataAccess.Renglon["serie"].ToString().Trim();

                                    if (!chkdigital.Checked) {

                                        //OBTENER DATOS DEL VALE
                                        lDataAccess.SQL = String.Format(
                                        "SELECT idvale FROM vales WHERE folio = {0}",
                                        txtNumVale.Text
                                        );
                                        lDataAccess.Buscar_Primero();
                                       
                                    }
                                    else
                                    {
                                        //OBTENER DATOS DEL VALE
                                        lDataAccess.SQL = String.Format(
                                        "SELECT idvale FROM valesvirtuales WHERE folio = {0}",
                                        txtNumVale.Text
                                        );
                                        lDataAccess.Buscar_Primero();
                                    }

                                    IdVale = Convert.ToUInt64(lDataAccess.Renglon["idvale"]);
                                    //<-----INICIO DE GUARDAR PAGARE----->


                                    //Insertar datos del pagaré

                                    if (!chkdigital.Checked)
                                    {

                                        lDataAccess.SQL = String.Format(
                                        "INSERT INTO pagares(idempresa, idsucursal, numpagare, serie, idcliente, idtipoprestamo, fecha, vencimiento, " +
                                        "prestamo, capital, interes, interesmensual, usuario, realizoprestamo, status, statuspagare, ultimamodificacion, iddistribuidor, idcaja) " +
                                        "VALUES({0}, {1}, {2}, '{3}', {4}, {5}, '{14}', '{6}', " +
                                        "{7}, {8}, {9}, {10}, '{11}', '{12}', 'D', 'E', GETDATE(), {13}, 1); " +
                                        "SELECT SCOPE_IDENTITY();",
                                        IdEmpresa,
                                        IdSucursal,
                                        numPagare,
                                        serie,
                                        Convert.ToInt32(lkeClientes.EditValue),
                                        Convert.ToInt32(lkeTipoPrestamo.EditValue),
                                        DateTimeFormat(paymentEnds),
                                        montoTotal,
                                        capital,
                                        Convert.ToDecimal(txtInteresQuincenal.Text),
                                        Convert.ToDecimal(txtInteresMensual.Text),
                                        usuarioo,
                                        nombreusu,
                                        IdDistribuidor,
                                        DateFormat(dateFechaPagare.DateTime)
                                        );

                                        IdPagare = lDataAccess.EjecutarScalar();
                                    }
                                    else
                                    {
                                        //CAMBIA EL STATUS A 'E' EN VEZ DE 'D' POR SER UN VALE VIRTUAL PERO SIGUE SIGNIFICANDO LO MISMO
                                        lDataAccess.SQL = String.Format(
                                        "INSERT INTO pagares(idempresa, idsucursal, numpagare, serie, idcliente, idtipoprestamo, fecha, vencimiento, " +
                                        "prestamo, capital, interes, interesmensual, usuario, realizoprestamo, status, statuspagare, ultimamodificacion, iddistribuidor, idcaja, tipopagare) " +
                                        "VALUES({0}, {1}, {2}, '{3}', {4}, {5}, '{14}', '{6}', " +
                                        "{7}, {8}, {9}, {10}, '{11}', '{12}', 'D', 'E', GETDATE(), {13}, 1, 'E'); " +
                                        "SELECT SCOPE_IDENTITY();",
                                        IdEmpresa,
                                        IdSucursal,
                                        numPagare,
                                        serie,
                                        Convert.ToInt32(lkeClientes.EditValue),
                                        Convert.ToInt32(lkeTipoPrestamo.EditValue),
                                        DateTimeFormat(paymentEnds),
                                        montoTotal,
                                        capital,
                                        Convert.ToDecimal(txtInteresQuincenal.Text),
                                        Convert.ToDecimal(txtInteresMensual.Text),
                                        usuarioo,
                                        nombreusu,
                                        IdDistribuidor,
                                        DateFormat(dateFechaPagare.DateTime)
                                        );

                                        IdPagare = lDataAccess.EjecutarScalar();
                                    }
                                    if (!lDataAccess.Error.Equals(string.Empty))
                                    {
                                        MessageBox.Show("Error al intentar guardar la información del Pagaré.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }
                                    else
                                    {
                                        //DETALLE DEL PAGARE
                                        lDataAccess.SQL = String.Format(
                                            "INSERT INTO pagaresdetalle(idempresa, idpagare, idsucursal, fecha, cantidad, prestamo, comentario, ultimamodificacion, status, idvale) " +
                                            "VALUES({0}, {1}, {2}, '{3}', 1, {4}, '{5}', GETDATE(), 'A', {6})",
                                            IdEmpresa,
                                            IdPagare,
                                            IdSucursal,
                                            DateFormat(dateFechaPagare.DateTime),
                                            Convert.ToDecimal(lkeMontoVale.EditValue),
                                            memoComentario.Text,
                                            IdVale
                                            );
                                        lDataAccess.Ejecutar();
                                        if (!lDataAccess.Error.Equals(string.Empty))
                                        {
                                            MessageBox.Show("Error al intentar guardar la información del Detalle del Pagaré.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }

                                        //PERIODOS DE PAGO
                                        for (int i = 0; i < gvPeriods.DataRowCount; i++)
                                        {
                                            var numPago = gvPeriods.GetRowCellValue(i, gvPeriods.Columns.ColumnByFieldName("NUM_PAGO"));
                                            var fechaPago = gvPeriods.GetRowCellValue(i, gvPeriods.Columns.ColumnByFieldName("FECHA_PAGO"));
                                            var cantidad = gvPeriods.GetRowCellValue(i, gvPeriods.Columns.ColumnByFieldName("CANTIDAD"));

                                            lDataAccess.SQL = String.Format(
                                                "INSERT INTO pagaresperiodos(idempresa, idpagare, idsucursal, fecha, pago, interes, capital, montoprestamo, montoprestamototal, montointeres, montointeresmensual, " +
                                                "interesquincenal, interesmensual, numquincenas, numpago, fechapago) " +
                                                "VALUES({0}, {1}, {2}, '{3}', {4}, {5}, {6}, {7}, {8}, {9}, {10}, " +
                                                "{5}, {11}, {12}, {13}, '{3}')",
                                                IdEmpresa,
                                                IdPagare,
                                                IdSucursal,
                                                DateTimeFormat(Convert.ToDateTime(fechaPago)),
                                                Convert.ToDecimal(cantidad),
                                                Convert.ToDecimal(txtInteresQuincenal.Text),
                                                capital,
                                                montoVale,
                                                montoTotal,
                                                Convert.ToDecimal(cantidad) - capital,
                                                (Convert.ToDecimal(cantidad) - capital) * 2,
                                                Convert.ToDecimal(txtInteresMensual.Text),
                                                gvPeriods.RowCount,
                                                numPago
                                                );
                                            lDataAccess.Ejecutar();

                                            if (!lDataAccess.Error.Equals(string.Empty))
                                            {
                                                MessageBox.Show("Error al intentar guardar la información de los periodos de pago del Pagaré.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                return;
                                            }
                                        }

                                        //Modificar la información del numpagare en configuracion
                                        lDataAccess.SQL = String.Format(
                                            "UPDATE configuracion " +
                                            "SET numpagare = numpagare + 1, " +
                                            "    ultimamodificacion = GETDATE() " +
                                            "WHERE idsucursal = {0}",
                                            IdSucursal
                                            );
                                        lDataAccess.Ejecutar();

                                        //Modificar la información del vale para asignar a un pagaré y adecuar estatus a PAGANDO




                                        if (!chkdigital.Checked) {

                                            lDataAccess.SQL = String.Format(
                                            "UPDATE vales " +
                                            "SET status = 'P', " +
                                            "    idpagare = {0} " +
                                            "WHERE folio = {1}",
                                            IdPagare,
                                            txtNumVale.Text
                                            );
                                            lDataAccess.Ejecutar();

                                        }
                                        else
                                        {
                                            lDataAccess.SQL = String.Format(
                                         "UPDATE valesvirtuales " +
                                         "SET status = 'P', " +
                                         "    idpagare = {0}," +
                                         "idcliente = {2} " +
                                         "WHERE folio = {1}",
                                         IdPagare,
                                         txtNumVale.Text,
                                         Convert.ToInt32(lkeClientes.EditValue)
                                         );
                                            lDataAccess.Ejecutar();
                                        }






                                        if (txtbonoenable.Text != "")
                                        {
                                            lDataAccess.SQL = String.Format("UPDATE bonos SET idpagare = {0}, idsucursal = {2}, fechacanje = '{3}', usuariocanje = '{4}' WHERE idbono = {1}",
                                             IdPagare, IdBono, IdSucursal, DateFormat(DateTime.Now), usuarioo);
                                            lDataAccess.Ejecutar();
                                        }
                                    }

                                    MessageBox.Show("Se guardó de manera correcta la información del Pagaré.\nA CONTINUACIÓN SE GENERARÁ EL REPORTE DE MANERA AUTOMÁTICA", "PAGARÉS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnGuardar.Enabled = false;
                                GenerarReporte();

                            }
                            else
                            {
                                MessageBox.Show("Usuario y/o contraseña incorrectos");
                            }




                            //<-----FIN DE GUARDAR PAGARE----->
                        }


                    }


                    else
                    {
                            MessageBox.Show("El cliente ya tiene un pagare con pagos pendientes. \r\n Se necesita clave de usuario administrador para canjear otro.");
                            FrmValImp.ShowDialog();
                            validado = FrmValImp.validado2;
                            tipo = FrmValImp.tipo2;
                            var usuarioo = FrmValImp.txtUser.Text;
                            nombreusu = FrmValImp.nombre;

                            if (validado && tipo == "A")
                            {

                                //Obtener datos desde Configuracion y Sucursal
                                lDataAccess.SQL = String.Format(
                                    "SELECT c.numpagare, s.serie " +
                                    "FROM configuracion c, sucursales s " +
                                    "WHERE c.idsucursal = s.idsucursal " +
                                    "AND s.idsucursal = {0}",
                                    IdSucursal);
                                lDataAccess.Buscar_Primero();
                                var numPagare = lDataAccess.Renglon["numpagare"].ToString();
                                var serie = lDataAccess.Renglon["serie"].ToString().Trim();

                                //OBTENER DATOS DEL VALE

                                if (!chkdigital.Checked) {

                                    lDataAccess.SQL = String.Format(
                                    "SELECT idvale FROM vales WHERE folio = {0}",
                                    txtNumVale.Text
                                    );
                                    lDataAccess.Buscar_Primero();
                                }
                                else
                                {
                                    lDataAccess.SQL = String.Format(
                                      "SELECT idvale FROM valesvirtuales WHERE folio = {0}",
                                      txtNumVale.Text
                                      );
                                    lDataAccess.Buscar_Primero();

                                }
                                IdVale = Convert.ToUInt64(lDataAccess.Renglon["idvale"]);

                                //<-----INICIO DE GUARDAR PAGARE----->


                                //Insertar datos del pagaré
                                if (!chkdigital.Checked)
                                {



                                    lDataAccess.SQL = String.Format(
                                        "INSERT INTO pagares(idempresa, idsucursal, numpagare, serie, idcliente, idtipoprestamo, fecha, vencimiento, " +
                                        "prestamo, capital, interes, interesmensual, usuario, realizoprestamo, status, statuspagare, ultimamodificacion, iddistribuidor, idcaja) " +
                                        "VALUES({0}, {1}, {2}, '{3}', {4}, {5}, '{14}', '{6}', " +
                                        "{7}, {8}, {9}, {10}, '{11}', '{12}', 'D', 'D', GETDATE(), {13}, 1); " +
                                        "SELECT SCOPE_IDENTITY();",
                                        IdEmpresa,
                                        IdSucursal,
                                        numPagare,
                                        serie,
                                        Convert.ToInt32(lkeClientes.EditValue),
                                        Convert.ToInt32(lkeTipoPrestamo.EditValue),
                                        DateTimeFormat(paymentEnds),
                                        montoTotal,
                                        capital,
                                        Convert.ToDecimal(txtInteresQuincenal.Text),
                                        Convert.ToDecimal(txtInteresMensual.Text),
                                        usuarioo,
                                        nombreusu,
                                        IdDistribuidor,
                                        DateFormat(dateFechaPagare.DateTime)
                                        );

                                    IdPagare = lDataAccess.EjecutarScalar();
                                }
                                else
                                {
                                    //CAMBIA EL STATUS A 'E' EN VEZ DE 'D' POR SER UN VALE VIRTUAL PERO SIGUE SIGNIFICANDO LO MISMO
                                    lDataAccess.SQL = String.Format(
                                        "INSERT INTO pagares(idempresa, idsucursal, numpagare, serie, idcliente, idtipoprestamo, fecha, vencimiento, " +
                                        "prestamo, capital, interes, interesmensual, usuario, realizoprestamo, status, statuspagare, ultimamodificacion, iddistribuidor, idcaja, tipopagare) " +
                                        "VALUES({0}, {1}, {2}, '{3}', {4}, {5}, '{14}', '{6}', " +
                                        "{7}, {8}, {9}, {10}, '{11}', '{12}', 'D', 'E', GETDATE(), {13}, 1, 'E'); " +
                                        "SELECT SCOPE_IDENTITY();",
                                        IdEmpresa,
                                        IdSucursal,
                                        numPagare,
                                        serie,
                                        Convert.ToInt32(lkeClientes.EditValue),
                                        Convert.ToInt32(lkeTipoPrestamo.EditValue),
                                        DateTimeFormat(paymentEnds),
                                        montoTotal,
                                        capital,
                                        Convert.ToDecimal(txtInteresQuincenal.Text),
                                        Convert.ToDecimal(txtInteresMensual.Text),
                                        usuarioo,
                                        nombreusu,
                                        IdDistribuidor,
                                        DateFormat(dateFechaPagare.DateTime)
                                        );

                                    IdPagare = lDataAccess.EjecutarScalar();
                                }

                                if (!lDataAccess.Error.Equals(string.Empty))
                                {
                                    MessageBox.Show("Error al intentar guardar la información del Pagaré.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                else
                                {
                                    //DETALLE DEL PAGARE
                                    lDataAccess.SQL = String.Format(
                                        "INSERT INTO pagaresdetalle(idempresa, idpagare, idsucursal, fecha, cantidad, prestamo, comentario, ultimamodificacion, status, idvale) " +
                                        "VALUES({0}, {1}, {2}, '{3}', 1, {4}, '{5}', GETDATE(), 'A', {6})",
                                        IdEmpresa,
                                        IdPagare,
                                        IdSucursal,
                                        DateFormat(dateFechaPagare.DateTime),
                                        Convert.ToDecimal(lkeMontoVale.EditValue),
                                        memoComentario.Text,
                                        IdVale
                                        );
                                    lDataAccess.Ejecutar();
                                    if (!lDataAccess.Error.Equals(string.Empty))
                                    {
                                        MessageBox.Show("Error al intentar guardar la información del Detalle del Pagaré.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    //PERIODOS DE PAGO
                                    for (int i = 0; i < gvPeriods.DataRowCount; i++)
                                    {
                                        var numPago = gvPeriods.GetRowCellValue(i, gvPeriods.Columns.ColumnByFieldName("NUM_PAGO"));
                                        var fechaPago = gvPeriods.GetRowCellValue(i, gvPeriods.Columns.ColumnByFieldName("FECHA_PAGO"));
                                        var cantidad = gvPeriods.GetRowCellValue(i, gvPeriods.Columns.ColumnByFieldName("CANTIDAD"));

                                        lDataAccess.SQL = String.Format(
                                            "INSERT INTO pagaresperiodos(idempresa, idpagare, idsucursal, fecha, pago, interes, capital, montoprestamo, montoprestamototal, montointeres, montointeresmensual, " +
                                            "interesquincenal, interesmensual, numquincenas, numpago, fechapago) " +
                                            "VALUES({0}, {1}, {2}, '{3}', {4}, {5}, {6}, {7}, {8}, {9}, {10}, " +
                                            "{5}, {11}, {12}, {13}, '{3}')",
                                            IdEmpresa,
                                            IdPagare,
                                            IdSucursal,
                                            DateTimeFormat(Convert.ToDateTime(fechaPago)),
                                            Convert.ToDecimal(cantidad),
                                            Convert.ToDecimal(txtInteresQuincenal.Text),
                                            capital,
                                            montoVale,
                                            montoTotal,
                                            Convert.ToDecimal(cantidad) - capital,
                                            (Convert.ToDecimal(cantidad) - capital) * 2,
                                            Convert.ToDecimal(txtInteresMensual.Text),
                                            gvPeriods.RowCount,
                                            numPago
                                            );
                                        lDataAccess.Ejecutar();

                                        if (!lDataAccess.Error.Equals(string.Empty))
                                        {
                                            MessageBox.Show("Error al intentar guardar la información de los periodos de pago del Pagaré.\nERROR: " + lDataAccess.Error, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }
                                    }

                                    //Modificar la información del numpagare en configuracion
                                    lDataAccess.SQL = String.Format(
                                        "UPDATE configuracion " +
                                        "SET numpagare = numpagare + 1, " +
                                        "    ultimamodificacion = GETDATE() " +
                                        "WHERE idsucursal = {0}",
                                        IdSucursal
                                        );
                                    lDataAccess.Ejecutar();

                                    //Modificar la información del vale para asignar a un pagaré y adecuar estatus a PAGANDO

                                    if (!chkdigital.Checked)
                                    {
                                        lDataAccess.SQL = String.Format(
                                            "UPDATE vales " +
                                            "SET status = 'P', " +
                                            "    idpagare = {0} " +
                                            "WHERE folio = {1}",
                                            IdPagare,
                                            txtNumVale.Text
                                            );
                                        lDataAccess.Ejecutar();
                                    }
                                    else
                                    {
                                        lDataAccess.SQL = String.Format(
                                     "UPDATE valesvirtuales " +
                                     "SET status = 'P', " +
                                     "    idpagare = {0} " +
                                     "WHERE folio = {1}",
                                     IdPagare,
                                     txtNumVale.Text
                                     );
                                        lDataAccess.Ejecutar();
                                    }

                                    if (txtbonoenable.Text != "")
                                    {
                                        lDataAccess.SQL = String.Format("UPDATE bonos SET idpagare = {0}, idsucursal = {2}, fechacanje = '{3}', usuariocanje = '{4}' WHERE idbono = {1}",
                                         IdPagare, IdBono, IdSucursal, DateFormat(DateTime.Now), usuarioo);
                                        lDataAccess.Ejecutar();
                                    }


                                }

                                MessageBox.Show("Se guardó de manera correcta la información del Pagaré.\nA CONTINUACIÓN SE GENERARÁ EL REPORTE DE MANERA AUTOMÁTICA", "PAGARÉS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnGuardar.Enabled = false;
                                GenerarReporte();

                            }

                            
                    }
                }
                else
                {
                    MessageBox.Show("EL CLIENTE ESTA BLOQUEADO.");
                }
            }
                else
                {
                    MessageBox.Show("DISTRIBUIDOR BLOQUEADO, NO SE PUEDE CANJEAR EL VALE");
            }
        }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
            }

    dateFechaPagare.Enabled = false;
        }

        private void GenerarReporte()
        {
           
            DataSet dsReporte = new DataSet("PeriodosPagoPagare");
            DataTable dt = new DataTable("DatosEncabezado");


            if (!chkdigital.Checked)
            {

            lDataAccess.SQL = String.Format(
                "SELECT " +
                "p.iddistribuidor, d.numdistribuidor, d.nombre nombredistribuidor, d.nombresimple, p.numpagare idpagare, v.idvale, " +
                "    UPPER(FORMAT(p.fecha, 'dd-MMMM-yyyy', 'es-MX')) fecha, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, " +
                "    UPPER(FORMAT(p.vencimiento, 'dd-MMMM-yyyy', 'es-MX')) vencimiento, p.prestamo, '' prestamoTexto, UPPER(p.usuario) usuario, p.realizoprestamo, CONCAT(RTRIM(p.serie), RTRIM(p.numpagare)) pagare, " +
                "    s.razonsocial + ' ' + s.domicilio AS razonsocial , p.idcliente, c.nombre, c.domicilio, c.telefono, c.numidentificacion " +
                "FROM vales v, v_listadistribuidores d, pagares p, sucursales s, v_clientes c " +
                "WHERE v.idcliente = d.idcliente " +
                "AND v.idpagare = p.idpagare " +
                "AND p.idsucursal = s.idsucursal " +
                "AND p.idcliente = c.idcliente " +
                "AND v.idpagare = {0}",
                IdPagare);

            dt = lDataAccess.Llena_Tabla();

            }
            else
            {
                lDataAccess.SQL = String.Format(
               "SELECT " +
               "p.iddistribuidor, d.numdistribuidor, d.nombre nombredistribuidor, d.nombresimple, p.numpagare idpagare, v.idvale, " +
               "    UPPER(FORMAT(p.fecha, 'dd-MMMM-yyyy', 'es-MX')) fecha, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, " +
               "    UPPER(FORMAT(p.vencimiento, 'dd-MMMM-yyyy', 'es-MX')) vencimiento, p.prestamo, '' prestamoTexto, UPPER(p.usuario) usuario, p.realizoprestamo, CONCAT(RTRIM(p.serie), RTRIM(p.numpagare)) pagare, " +
               "    s.razonsocial + ' ' + s.domicilio AS razonsocial , p.idcliente, c.nombre, c.domicilio, c.telefono, c.numidentificacion " +
               "FROM valesvirtuales v, v_listadistribuidores d, pagares p, sucursales s, v_clientes c " +
               "WHERE v.iddist = d.idcliente " +
               "AND v.idpagare = p.idpagare " +
               "AND p.idsucursal = s.idsucursal " +
               "AND p.idcliente = c.idcliente " +
               "AND v.idpagare = {0}",
               IdPagare);

                dt = lDataAccess.Llena_Tabla();
            }



            if (dt.Rows.Count > 0)
            {
                decimal prestamoo = Convert.ToDecimal(dt.Rows[0]["PRESTAMO"]);

                string NumATexto = EnLetrasMoneda(Math.Round(prestamoo, 2).ToString("N2"));
                dt.Rows[0]["PRESTAMOTEXTO"] = NumATexto;
            }
            dt.AcceptChanges();
            dsReporte.Tables.Add(dt);

            dt = new DataTable("PeriodosPagos");
            lDataAccess.SQL = String.Format(
                "SELECT numpago, " +
                "UPPER(FORMAT(fechapago, 'dd-MMMM-yyyy', 'es-MX')) fechapago, " +
                "pago, montoprestamototal, 0 saldo " +
                "FROM pagaresperiodos " +
                "WHERE idpagare = {0}",
                IdPagare);
            dt = lDataAccess.Llena_Tabla();

            var saldo = Convert.ToDecimal(dt.Rows[0]["MONTOPRESTAMOTOTAL"]);
            foreach (DataRow dr in dt.Rows)
            {
                saldo -= Convert.ToDecimal(dr["PAGO"]);
                dr["SALDO"] = saldo;
            }
            dt.AcceptChanges();

            dsReporte.Tables.Add(dt);
            dsReporte.AcceptChanges();
            
            Reportes.repPeriodosPagoPagare report = new Reportes.repPeriodosPagoPagare();
            report.DataSource = dsReporte;
            Imprimir(report);

            //dsReporte.WriteXmlSchema(@"..\..\Reportes\XML\ReportePagare3.xml");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var idCliente = Convert.ToInt32(lkeClientes.EditValue);


            lDataAccess.SQL = String.Format("SELECT idalerta, descripcion, usuario, ultimamodificacion FROM alertas2 WHERE  idcliente = {0}", idCliente);
            lDataAccess.Buscar_Primero();


            if (lDataAccess.Renglon == null || lDataAccess.Renglon["idalerta"] is DBNull)
                txtalerta.Text = "";
            else
            {
                txtalerta.Text = lDataAccess.Renglon["descripcion"].ToString() + "\r\n" + "\r\n" + "USUARIO: " + lDataAccess.Renglon["usuario"].ToString() + "\r\n" + "\r\n" + "FECHA DE LA ALERTA: " + DateFormat(Convert.ToDateTime(lDataAccess.Renglon["ultimamodificacion"]));
                MessageBox.Show("Cliente con alerta.\nRevise alerta, porfavor.", "ALERTA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }



            


            SearchClientInfo();



        GetDebitHistory();
            dateFechaPagare.Enabled = false;

            
           

        }

        private void dateFechaPagare_EditValueChanged(object sender, EventArgs e)
        {
            if (!dateFechaPagare.EditValue.Equals(DateTime.Now))
                CheckExchangeConditions();
        }

        private void groupControl1_Paint(object sender, PaintEventArgs e)
        {

        }



        private void RIReporte(int idpagare)
        {
            DataSet dsReporte = new DataSet("PeriodosPagoPagare");
            DataTable dt = new DataTable("DatosEncabezado");
            lDataAccess.SQL = String.Format(
                "SELECT p.iddistribuidor, d.numdistribuidor, d.nombre nombredistribuidor, d.nombresimple, p.numpagare idpagare, v.idvale, " +
                "    UPPER(FORMAT(p.fecha, 'dd-MMMM-yyyy', 'es-MX')) fecha, v.folio, " +
                "    UPPER(FORMAT(p.vencimiento, 'dd-MMMM-yyyy', 'es-MX')) vencimiento, p.prestamo, '' prestamoTexto, UPPER(p.usuario) usuario, p.realizoprestamo, CONCAT(RTRIM(p.serie), RTRIM(p.numpagare)) pagare, " +
                "    s.razonsocial, p.idcliente, c.nombre, c.domicilio, c.telefono, c.numidentificacion " +
                "FROM vales v, v_listadistribuidores d, pagares p, v_sucursales s, v_clientes c " +
                "WHERE v.idcliente = d.idcliente " +
                "AND v.idpagare = p.idpagare " +
                "AND p.idsucursal = s.idsucursal " +
                "AND p.idcliente = c.idcliente " +
                "AND v.idpagare = {0}",
                idpagare);

            dt = lDataAccess.Llena_Tabla();

            if (dt.Rows.Count > 0)
            {
                string NumATexto = EnLetrasMoneda(dt.Rows[0]["PRESTAMO"].ToString());
                dt.Rows[0]["PRESTAMOTEXTO"] = NumATexto;
            }
            dt.AcceptChanges();
            dsReporte.Tables.Add(dt);

            dt = new DataTable("PeriodosPagos");
            lDataAccess.SQL = String.Format(
                "SELECT numpago, " +
                "UPPER(FORMAT(fechapago, 'dd-MMMM-yyyy', 'es-MX')) fechapago, " +
                "pago, montoprestamototal, 0 saldo " +
                "FROM pagaresperiodos " +
                "WHERE idpagare = {0}",
                idpagare);
            dt = lDataAccess.Llena_Tabla();

            var saldo = Convert.ToDecimal(dt.Rows[0]["MONTOPRESTAMOTOTAL"]);
            foreach (DataRow dr in dt.Rows)
            {
                saldo -= Convert.ToDecimal(dr["PAGO"]);
                dr["SALDO"] = saldo;
            }
            dt.AcceptChanges();

            dsReporte.Tables.Add(dt);
            dsReporte.AcceptChanges();

            Reportes.repPeriodosPagoPagare report = new Reportes.repPeriodosPagoPagare();
            report.DataSource = dsReporte;
            Imprimir(report);

            //dsReporte.WriteXmlSchema(@"..\..\Reportes\XML\ReportePagare3.xml");
        }



        private void btnReimprimirRecibos_Click(object sender, EventArgs e)
        {
            int vv = 0;
            if (!chkreimpvirtual.Checked)
            {
                vv = 0;
                lDataAccess.SQL = String.Format("SELECT idpagare FROM vales WHERE folio = {0}", Convert.ToInt32(txtnumpagare.Text));
                lDataAccess.Buscar_Primero();

                Verificacion FrmVerificacion = new Verificacion();
                FrmVerificacion.idpagar = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);
                FrmVerificacion.vv = vv;
                FrmVerificacion.Show();
                
            }
            else
            {
                vv = 1;
                lDataAccess.SQL = String.Format("SELECT idpagare FROM valesvirtuales WHERE folio = {0}", Convert.ToInt32(txtnumpagare.Text));
                lDataAccess.Buscar_Primero();

                Verificacion FrmVerificacion = new Verificacion();
                FrmVerificacion.idpagar = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);
                FrmVerificacion.vv = vv;
                FrmVerificacion.Show();
            }



           
        }
        private DataRow LimiteDeCredito(int numDistribuidora)
        {
            lDataAccess.SQL = String.Format(
               "SELECT dbo.f_CreditoDisponible({0}) creditodisponible",
               numDistribuidora
               );
            lDataAccess.Buscar_Primero();
            return lDataAccess.Renglon;
        }

        private void btnsaldos_Click(object sender, EventArgs e)
        {
            ConsultaSaldo FrmSaldo = new ConsultaSaldo();
            FrmSaldo.Show();
        }

        private void txtNumVale_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void chkdigital_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdigital.Checked)
            {
                lblavisoo.Visible = true;
            }
            else
            {
                lblavisoo.Visible = false;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btncanpagare_Click(object sender, EventArgs e)
        {
            if (!chkcancelarvirtual.Checked)
            {
                lDataAccess.SQL = String.Format("SELECT idpagare FROM vales WHERE folio = {0}", Convert.ToInt32(txtcancelar.Text));
                lDataAccess.Buscar_Primero();
                int id = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);

                lDataAccess.SQL = String.Format("UPDATE pagares SET status = 'C', nombrecancelo = '{0}' " +
                "WHERE idpagare = {1}",
                UserName,
                id
                );
                lDataAccess.Ejecutar();



                lDataAccess.SQL = String.Format("UPDATE vales SET idpagare = NULL, status = 'A' WHERE idpagare = {0}", id);
                lDataAccess.Ejecutar();
                MessageBox.Show("PAGARE CANCELADO.");
            }
            else
            {
                lDataAccess.SQL = String.Format("SELECT idpagare FROM valesvirtuales WHERE folio = {0}", Convert.ToInt32(txtcancelar.Text));
                lDataAccess.Buscar_Primero();
                int id = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);

                lDataAccess.SQL = String.Format("UPDATE pagares SET status = 'C', nombrecancelo = '{0}' " +
                "WHERE idpagare = {1}",
                UserName,
                id
                );
                lDataAccess.Ejecutar();



                lDataAccess.SQL = String.Format("UPDATE valesvirtuales SET status = 'C' WHERE idpagare = {0}", id);
                lDataAccess.Ejecutar();
                MessageBox.Show("PAGARE CANCELADO.");
            }
          
        }

        private void LkeTipoPrestamo_Leave(object sender, EventArgs e)
        {
            
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {

        }

        private void Btnagregarbono_Click(object sender, EventArgs e)
        {
            

            if(txtbono.Text == "")
            {
                txtbonoenable.Text = "";
            }
            else
            {
                lDataAccess.SQL = String.Format("SELECT idcliente, idbono, montobono FROM bonos WHERE folio = {0}", Convert.ToInt32(txtbono.Text));
                lDataAccess.Buscar_Primero();

                if (lDataAccess.Renglon == null || lDataAccess.Renglon["idbono"] is DBNull)
                {
                    

                    txtbonoenable.Text = "";
                    MessageBox.Show("FOLIO NO ENCONTRADO");

                }
                
                else
                {
                    
                    IdBono = Convert.ToInt32(lDataAccess.Renglon["idbono"]);
                    var idCliente = Convert.ToInt32(lkeClientes.EditValue);

                    if(lDataAccess.Renglon["idcliente"].ToString() == idCliente.ToString())
                    {
                        txtbonoenable.Text = lDataAccess.Renglon["montobono"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("El folio escrito no pertenece al cliente seleccionado, favor de revisarlo.");
                    }

                }

                

            }
          
        }
    }
}