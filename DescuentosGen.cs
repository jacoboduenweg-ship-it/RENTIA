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
    public partial class DescuentosGen : Common
    {
       
        decimal montodescuentocantidad = 0;
        decimal montodescuentoporcentaje = 0;
        int IDSUCURSAAL = 0;
        public DescuentosGen()
        {
            InitializeComponent();
        }

        //LIQUIDAR PRESTAMO


        private void DescuentosGen_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT idsucursal, numsucursal, razonsocial FROM sucursales WHERE status = 'S'";
            comboBox1.DisplayMember = "razonsocial";
            comboBox1.ValueMember = "idsucursal";
            comboBox1.DataSource = lDataAccess.Llena_Tabla();
            
            
            
        }

        private void SimpleButton4_Click_1(object sender, EventArgs e)
        {

            lDataAccess.SQL = String.Format("SELECT idsucursal FROM sucursales WHERE razonsocial = '{0}'", comboBox1.Text);
            lDataAccess.Buscar_Primero();
            IDSUCURSAAL = Convert.ToInt32(lDataAccess.Renglon["idsucursal"]);

            lDataAccess.SQL = "SELECT dbo.f_NumRecibo() numrecibo";
            lDataAccess.Buscar_Primero();
            int NumRecibo = Convert.ToInt32(lDataAccess.Renglon["NUMRECIBO"]);

            lDataAccess.SQL = String.Format("SELECT idpagare, tipopagare FROM pagares WHERE numpagare = {0} AND idsucursal = {1}",
           Convert.ToInt32(txtpagare.Text), IDSUCURSAAL);
            lDataAccess.Buscar_Primero();
            int idpagare = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);
            string tipopagare = lDataAccess.Renglon["tipopagare"].ToString();

            int idclientedist = 0;
            if (tipopagare == "E")
            {
                lDataAccess.SQL = String.Format("SELECT iddist FROM valesvirtuales WHERE idpagare = {0}", idpagare);
                lDataAccess.Buscar_Primero();
                 idclientedist = Convert.ToInt32(lDataAccess.Renglon["iddist"]);
            }
            else
            {
                lDataAccess.SQL = String.Format("SELECT idcliente FROM vales WHERE idpagare = {0}", idpagare);
                lDataAccess.Buscar_Primero();
                idclientedist = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);
            }
           

            lDataAccess.SQL = String.Format("SELECT idcliente FROM pagares WHERE idpagare = {0} AND idsucursal = {1}", idpagare, IDSUCURSAAL);
            lDataAccess.Buscar_Primero();
            int idcliente = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

            lDataAccess.SQL = String.Format("INSERT INTO recibos (idempresa, idsucursal, numrecibo, fecha," +
                                            "idcliente, usuario, ultimamodificacion, status, turno, idcaja, tipomovimiento)" +
                                            "VALUES ({0}, {1}, {2}, '{3}', {4}, '{5}', '{6}', '{7}', {8}, {9}, {10})",
                                            1,
                                            IdSucursal,
                                            NumRecibo,
                                            DateFormat(DateTime.Now),
                                            idclientedist,
                                            User,
                                            DateFormat(DateTime.Now),
                                            'P',
                                            1,
                                            1,
                                            1);

            lDataAccess.Ejecutar();

            int iddetalle = 1;
            int cont = 0;

            lDataAccess.SQL = ("SELECT idrecibo FROM recibos ORDER BY idrecibo");

            lDataAccess.Buscar_Ultimo();

            var IdRecibo = lDataAccess.Renglon["idrecibo"];

            for (int i = 0; i < dgvpagos.Rows.Count - 1; i++)
            {
               

                
                lDataAccess.SQL = String.Format("SELECT fechapago FROM pagaresperiodos WHERE idpagare = {0} AND numpago = {1}",
                    idpagare, dgvpagos[2, i].Value);
                lDataAccess.Buscar_Primero();
                DateTime fechavenc = Convert.ToDateTime(lDataAccess.Renglon["fechapago"]);

                decimal capital = 0, interes = 0, difcapital = 0, pago = 0;

                pago = Convert.ToDecimal(dgvpagos[5, i].Value);

                lDataAccess.SQL = String.Format("SELECT prestamo FROM pagaresdetalle WHERE idpagare = {0}",
                    idpagare);
                lDataAccess.Buscar_Primero();
                decimal prestamo = Convert.ToDecimal(lDataAccess.Renglon["prestamo"]);

                lDataAccess.SQL = String.Format("SELECT dbo.f_CapitalPagadoPagare({0}) capitalpagado",
                    idpagare);
                lDataAccess.Buscar_Primero();
                decimal capitaltotal = Convert.ToDecimal(lDataAccess.Renglon["capitalpagado"]);





                if (capitaltotal < prestamo)
                {
                    difcapital = prestamo - capitaltotal;
                    if (difcapital > pago)
                    {
                        capital = pago;
                    }
                    else
                    {
                        capital = difcapital;
                        interes = pago - capital;
                    }
                }
                else
                {
                    capital = 0;
                    interes = pago;
                }
                decimal desc16 = Convert.ToDecimal(dgvpagos[4, i].Value) * Convert.ToDecimal(.16);
                string concepto = "", mov = "";
                decimal cantidad = 0;
                int IVA = 0;
                for (int j = 0; j <= 2; j++)
                {

                    if (cont == 0)
                    {
                        concepto = "COMISION";
                        mov = "F";
                        cantidad = desc16;
                    }

                if (cont == 1)
                    {
                        concepto = "CAPITAL";
                        mov = "P";
                        cantidad = capital;
                    }

                if (cont == 2)
                    {
                        concepto = "INTERES";
                        mov = "N";
                        IVA = 16;
                        cantidad = interes;
                    }

               


                lDataAccess.SQL = String.Format(
                                       "INSERT INTO recibosdetalle(idrecibo, idempresa, idpagare, idsucursal, concepto, iva, cantidad, monto, descuento, cantidaddesc, " +
                                       "movimiento, ultimamodificacion, iddetalle) " +
                                       "VALUES ({0}, {1}, {2}, {3}, '{4}', {5}, 1, {6}, {7}, {8}, " +
                                       "'{9}', GETDATE(), {10})",
                                       IdRecibo,
                                       IdEmpresa,
                                       idpagare,
                                       IdSucursal,
                                       concepto,
                                       IVA,
                                       cantidad,
                                       0,
                                       0,
                                       mov,
                                       iddetalle
                                       );

                   lDataAccess.Ejecutar();

                    lDataAccess.SQL = String.Format(
                         "INSERT INTO pagospagare" +
                         "(idempresa, " +
                         "idpagare, " +
                         "idsucursal, " +
                         "cantidad, " +
                         "descuento, " +
                         "cantidaddesc, " +
                         "movimiento, " +
                         "usuario, " +
                         "idcaja, " +
                         "fecha, " +
                         "turno, " +
                         "tipomovimiento, " +
                         "iva, " +
                         "concepto, " +
                         "tipo, " +
                         "numrecibo, " +
                         "ultimamodificacion, " +
                         "idcliente, " +
                         "numpago, " +
                         "fechapago, " +
                         "fechavencimiento, " +
                         "tipocomision, " +
                         "quincenas, " +
                         "pagooriginal) " +
                         "VALUES ({0}, " +
                         "{1}, " +
                         "{2}, " +
                         "{3}, " +
                         "{4}, " +
                         "{5}, " +
                         "'{6}', " +
                         "'{7}', " +
                         "1, " +
                         "'{17}', " +
                         "1, " +
                         "'I', " +
                         "{8}, " +
                         "'{9}', " +
                         "'P', " +
                         "{16}," +
                         " GETDATE(), " +
                         "{10}, " +
                         "{11}, " +
                         "'{17}', " +
                         "'{12}', " +
                         "'{13}', " +
                         "{14}, " +
                         "{15})",
                  /*0*/  IdEmpresa,
                  /*1*/  idpagare,
                  /*2*/  IdSucursal,
                  /*3*/  cantidad,
                  /*4*/  0,
                  /*5*/  0,
                  /*6*/  mov,
                  /*7*/  User,
                  /*8*/  IVA,
                  /*9*/  concepto,
                  /*10*/ idclientedist,
                  /*11*/ dgvpagos[2, i].Value,
                  /*12*/ DateTimeFormat(Convert.ToDateTime(fechavenc)),
                  /*13*/ 'C',
                  /*14*/  dgvpagos[6, i].Value,
                  /*15*/  dgvpagos[1, i].Value,
                  /*16*/ NumRecibo,
                  /*17*/ DateTimeFormat(DateTime.Now/*dateFechaPago.DateTime*/)
                         );

                    lDataAccess.Ejecutar();

                    lDataAccess.SQL = String.Format(
                                           "UPDATE pagaresperiodos " +
                                           "SET idrecibo = {0} " +
                                           "WHERE idpagare = {1} " +
                                           "AND numpago = {2}",
                                           IdRecibo,
                                           idpagare,
                                           dgvpagos[2, i].Value
                                           );
                   lDataAccess.Ejecutar();

                    iddetalle++;

                if (cont == 2) { cont = 0; }
                else { cont++; }
            }
                lDataAccess.SQL = String.Format("UPDATE pagares SET status = 'C', " +
                                                "nombrecancelo = '{0}' WHERE idpagare = {1}", 
                                                UserName, idpagare);
               lDataAccess.Ejecutar(); 

            }
            MessageBox.Show("Prestamo liquidado.");
            //dgvpagos.DataSource = null;
        }

        private void SimpleButton7_Click_1(object sender, EventArgs e)
        {
            if(rdbcantidad.Checked == true)
            {
                montodescuentocantidad = Convert.ToDecimal(txtcantidad2.Text);
            }
            if(rdbporcentaje.Checked == true)
            montodescuentoporcentaje = Convert.ToDecimal(txtporcentaje2.Text);

        



            if (rdbcantidad.Checked == true)
            {
                decimal montodesc = Convert.ToDecimal(txtcantidad2.Text);

                decimal descuento = montodesc / (dgvpagos.Rows.Count - 1);

                for (int i = 0; i < dgvpagos.Rows.Count - 1; i++)
                {
                    dgvpagos[5, i].Value = Convert.ToDecimal(dgvpagos[4, i].Value) - descuento;



                }
            }
            if (rdbporcentaje.Checked == true)
            {
                decimal descporcentaje = Math.Round(Convert.ToDecimal(txtporcentaje2.Text) / 100, 2);

                for (int i = 0; i < dgvpagos.Rows.Count - 1; i++)
                {
                    decimal descpor = Convert.ToDecimal(dgvpagos[4, i].Value) * descporcentaje;
                    dgvpagos[5, i].Value = Convert.ToDecimal(dgvpagos[5, i].Value) - descpor;
                }

            }
            decimal total = 0;
            for (int i = 0; i < dgvpagos.Rows.Count - 1; i++)
            {

                total += Convert.ToDecimal(dgvpagos[5, i].Value);
                lbltotal.Text = Math.Round(total, 2).ToString("N2");

            }
            txtcantidad2.Text = "";
            txtporcentaje2.Text = "";

            
        }

        private void SimpleButton6_Click_1(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format("SELECT idsucursal FROM sucursales WHERE razonsocial = '{0}'", comboBox1.Text);
            lDataAccess.Buscar_Primero();
            int idsucursal = Convert.ToInt32(lDataAccess.Renglon["idsucursal"]);



            if (!chkvalevirtual.Checked)
            {
                lDataAccess.SQL = String.Format("SELECT idpagare, idcliente FROM pagares WHERE numpagare = {0} AND idsucursal = {1} AND tipopagare IS NULL",
                                Convert.ToInt32(txtpagare.Text), idsucursal);
                lDataAccess.Buscar_Primero();
            }
            else 
            {  
                lDataAccess.SQL = String.Format("SELECT idpagare, idcliente FROM pagares WHERE numpagare = {0} AND idsucursal = {1} AND tipopagare IS NOT NULL",
                Convert.ToInt32(txtpagare.Text), idsucursal);
                lDataAccess.Buscar_Primero();
            }

            if(lDataAccess.Renglon == null || lDataAccess.Renglon["idpagare"] is DBNull)
            {
                MessageBox.Show("PAGARE NO ENCONTRADO, REVISE EL NUMERO DE PAGARE O LA SUCURSAL SELECCIONADA.");
            }
            else
            {

                int idcliente = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

                int idpagare = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);

                lDataAccess.SQL = String.Format("SELECT tipocliente FROM clientes WHERE idcliente = {0}", idcliente);
                lDataAccess.Buscar_Primero();
                string tipo = lDataAccess.Renglon["TIPOCLIENTE"].ToString();


                lDataAccess.SQL = String.Format("SELECT fecha, pago, numpago, fechapago, pago, pago, numquincenas FROM pagaresperiodos " +
                                                "WHERE idpagare = {0} AND idrecibo IS NULL",
                                                Convert.ToInt32(idpagare)

                                                );
                dgvpagos.DataSource = lDataAccess.Llena_Tabla();
                dgvpagos.Columns[0].HeaderText = "FECHA";
                dgvpagos.Columns[1].HeaderText = "PAGO";
                dgvpagos.Columns[2].HeaderText = "NUMERO PAGO";
                dgvpagos.Columns[3].HeaderText = "FECHA PAGO";
                dgvpagos.Columns[4].HeaderText = "PAGO";
                dgvpagos.Columns[5].HeaderText = "PAGO DESCUENTO";
                dgvpagos.Columns[6].HeaderText = "QUINCENAS";

                if (tipo != "D")
                {
                    for (int i = 0; i < dgvpagos.Rows.Count - 1; i++)
                    {
                        dgvpagos.Columns[4].HeaderText = "16%";
                        decimal desc16 = Convert.ToDecimal(dgvpagos[4, i].Value) * Convert.ToDecimal(.16);
                        /*---------------------------------------------------------------*/
                        decimal pagofinal = Convert.ToDecimal(dgvpagos[4, i].Value) - desc16;
                        /*---------------------------------------------------------------*/

                        dgvpagos[4, i].Value = pagofinal;
                        dgvpagos[5, i].Value = dgvpagos[4, i].Value;
                    }
                }







                decimal total = 0;
                for (int i = 0; i < dgvpagos.Rows.Count - 1; i++)
                {

                    total += Convert.ToDecimal(dgvpagos[5, i].Value);
                    lbltotal.Text = Math.Round(total, 2).ToString("N2");

                }
            }

        }

        private void calcdes()
        {
            decimal desc = 0;
            if (chksindesc.Checked)
            {
                desc = 0;

                for (int i = 0; i < dgvpagos.Rows.Count - 1; i++)
                {
                    dgvpagos.Columns[4].HeaderText = "0%";
                    decimal desc16 = Convert.ToDecimal(dgvpagos[1, i].Value);
                    /*---------------------------------------------------------------*/
                    decimal pagofinal = Convert.ToDecimal(dgvpagos[1, i].Value) - desc16;
                    /*---------------------------------------------------------------*/

                    dgvpagos[4, i].Value = dgvpagos[1, i].Value;
                    dgvpagos[5, i].Value = dgvpagos[4, i].Value;
                }
            }
            else
            {
                desc = Convert.ToDecimal(0.16);

                for (int i = 0; i < dgvpagos.Rows.Count - 1; i++)
                {
                    dgvpagos.Columns[4].HeaderText = "16%";
                    decimal desc16 = Convert.ToDecimal(dgvpagos[4, i].Value) * Convert.ToDecimal(desc);
                    /*---------------------------------------------------------------*/
                    decimal pagofinal = Convert.ToDecimal(dgvpagos[4, i].Value) - desc16;
                    /*---------------------------------------------------------------*/

                    dgvpagos[4, i].Value = pagofinal;
                    dgvpagos[5, i].Value = dgvpagos[4, i].Value;
                }
            }


            decimal total = 0;
            for (int i = 0; i < dgvpagos.Rows.Count - 1; i++)
            {

                total += Convert.ToDecimal(dgvpagos[5, i].Value);
                lbltotal.Text = Math.Round(total, 2).ToString("N2");

            }


        }

        private void Rdbcantidad_CheckedChanged(object sender, EventArgs e)
        {
            txtcantidad2.Enabled = true;
            txtporcentaje2.Enabled = false;

        }

        private void Rdbporcentaje_CheckedChanged(object sender, EventArgs e)
        {
            txtcantidad2.Enabled = false;
            txtporcentaje2.Enabled = true;
        }

        private void SimpleButton5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {


     


            lDataAccess.SQL = "SELECT numrecibo, idrecibo FROM recibos ORDER BY numrecibo";
            lDataAccess.Buscar_Ultimo();
            var idrecibo = lDataAccess.Renglon["idrecibo"];
            var numrecibo = lDataAccess.Renglon["numrecibo"];

            if(chkvalevirtual.Checked)
            {
                lDataAccess.SQL = String.Format("SELECT r.idcliente, pp.fechapago, p.numpagare, v.folio, pp.montoprestamo, RTRIM(c.nombre1) nombre1, RTRIM(c.nombre2) nombre2, RTRIM(c.appaterno) appaterno, RTRIM(c.apmaterno) apmaterno, pp.numpago, pp.numquincenas " +
              "FROM recibos r, pagaresperiodos pp, pagares p, valesvirtuales v, clientes c " +
              "WHERE pp.idrecibo = {0} AND pp.idpagare = p.idpagare AND p.idpagare = v.idpagare AND p.idcliente = c.idcliente AND r.idrecibo = pp.idrecibo ORDER BY pp.numpago",
              Convert.ToInt32(idrecibo));

                dgvllenartabla.DataSource = lDataAccess.Llena_Tabla();
            }
            else
            {
                lDataAccess.SQL = String.Format("SELECT r.idcliente, pp.fechapago, p.numpagare, v.folio, pp.montoprestamo, RTRIM(c.nombre1) nombre1, RTRIM(c.nombre2) nombre2, RTRIM(c.appaterno) appaterno, RTRIM(c.apmaterno) apmaterno, pp.numpago, pp.numquincenas " +
              "FROM recibos r, pagaresperiodos pp, pagares p, vales v, clientes c " +
              "WHERE pp.idrecibo = {0} AND pp.idpagare = p.idpagare AND p.idpagare = v.idpagare AND p.idcliente = c.idcliente AND r.idrecibo = pp.idrecibo ORDER BY pp.numpago",
              Convert.ToInt32(idrecibo));

                dgvllenartabla.DataSource = lDataAccess.Llena_Tabla();
            }
          

            lDataAccess.Buscar_Primero();

            var idcliente = lDataAccess.Renglon["idcliente"];

            string nombrecliente = (lDataAccess.Renglon["nombre1"] + " " + lDataAccess.Renglon["nombre2"] + " " + lDataAccess.Renglon["appaterno"] + " " + lDataAccess.Renglon["apmaterno"]).ToString();

            lDataAccess.SQL = String.Format("SELECT credito, RTRIM(nombre1) nombre1, RTRIM(nombre2) nombre2, RTRIM(appaterno) appaterno, RTRIM(apmaterno) apmaterno, numdistribuidor FROM clientes WHERE idcliente = {0}",
                Convert.ToInt32(idcliente));

            lDataAccess.Buscar_Primero();

            var credito = lDataAccess.Renglon["credito"];

            var numdist = lDataAccess.Renglon["numdistribuidor"];

            string nombredist = (lDataAccess.Renglon["numdistribuidor"] + " - " + lDataAccess.Renglon["nombre1"] + " " + lDataAccess.Renglon["nombre2"] + " " + lDataAccess.Renglon["appaterno"] + " " + lDataAccess.Renglon["apmaterno"]).ToString();

            lDataAccess.SQL = String.Format("SELECT dbo.f_CreditoDisponible({0}) cdisponible",
                Convert.ToInt32(numdist));

            lDataAccess.Buscar_Primero();
            decimal creditdisp = Convert.ToDecimal(lDataAccess.Renglon["cdisponible"]);

           
            decimal total = 0;
            for(int i = 0; dgvpagos.Rows.Count < i - 1; i++)
            {
                total += Convert.ToDecimal(dgvpagos[5, i].Value);
            }

            LiquidarPrestamo reporteliquidar = new LiquidarPrestamo();

            for (int i = 0; i < dgvllenartabla.Rows.Count - 1; i++)
            {
                DatosLiquidar datosLiquidar = new DatosLiquidar();

                datosLiquidar.numrecibo = (int)numrecibo;
                datosLiquidar.distribuidor = (string)nombredist;
                datosLiquidar.fechapago = (DateTime)DateTime.Now;
                datosLiquidar.usuario = (string)User;
                datosLiquidar.dispcred = (decimal)creditdisp;
                datosLiquidar.limitecred = (decimal)credito;
                datosLiquidar.fechavenc = (DateTime)dgvllenartabla[1, i].Value;
                datosLiquidar.pagare = (int)dgvllenartabla[2, i].Value;
                datosLiquidar.vale = (int)Convert.ToInt32(dgvllenartabla[3, i].Value);
                datosLiquidar.montovale = (decimal)dgvllenartabla[4, i].Value;
                datosLiquidar.cliente = (string)nombrecliente;
                datosLiquidar.numpago = (int)Convert.ToInt32(dgvllenartabla[9, i].Value);
                datosLiquidar.quincenas = (int)Convert.ToInt32(dgvllenartabla[10, i].Value);
                datosLiquidar.desc16 = (string)"DESC - 16.0%";

                if (rdbcantidad.Checked == true)
                {
                    decimal montodesc = montodescuentocantidad;

                    decimal descuento = montodesc / (dgvpagos.Rows.Count - 1);
                    datosLiquidar.cantdesc = (decimal)descuento;
                }
                if (rdbporcentaje.Checked == true)
                {
                    decimal descporcentaje = Math.Round(montodescuentoporcentaje / 100, 2);
                    decimal descpor = Convert.ToDecimal(dgvpagos[4, i].Value) * descporcentaje;

                    datosLiquidar.cantdesc = (decimal)descpor;
                }

                datosLiquidar.pago = (decimal)dgvpagos[5, i].Value;
                datosLiquidar.total = (decimal)Convert.ToDecimal(lbltotal.Text);

                reporteliquidar.datosliquidar.Add(datosLiquidar);




            }
            reporteliquidar.Show();
        }

        private void Lbltotal_Click(object sender, EventArgs e)
        {

        }

        private void Chksindesc_CheckedChanged(object sender, EventArgs e)
        {
            calcdes();
        }
    }
}
