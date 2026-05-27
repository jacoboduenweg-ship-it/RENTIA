using CorteCaja;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ValesOro
{
    public partial class CORTEDISTRIBUIDORES : Common
    {

        SqlConnection cn = new SqlConnection("Data Source=169.197.183.51; Initial Catalog=RENTIA; User Id=vales; Password=Mz374wjsRvMp; MultipleActiveResultSets=true;");


        public CORTEDISTRIBUIDORES()
        {
            InitializeComponent();
        }

        private void CORTEDISTRIBUIDORES_Load(object sender, EventArgs e)
        {

            lDataAccess.SQL = String.Format("SELECT comision FROM comisiones WHERE idcomision = 6");
            lDataAccess.Buscar_Primero();
            txtporcentaje.Text = lDataAccess.Renglon["comision"].ToString();

            try
            {
                SqlCommand distribuidores = new SqlCommand("SELECT idcliente, CAST(numdistribuidor AS VARCHAR) + ' - ' + RTRIM(nombre1) + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + RTRIM(appaterno) + ' ' + ISNULL(RTRIM(APMATERNO), '') As nombcomp FROM clientes WHERE tipocliente = 'D' AND idcliente > 9 ORDER BY numdistribuidor", cn);
                DataSet dsd = new DataSet();
                SqlDataAdapter dad = new SqlDataAdapter(distribuidores);
                dad.Fill(dsd, "clientes");

                cmbdist.ValueMember = "nombre1";
                cmbdist.DisplayMember = "nombcomp";
                cmbdist.DataSource = dsd.Tables["clientes"]; ;

                cmbdia.SelectedIndex = 0;
                cmbmes.SelectedIndex = Convert.ToInt32(DateTime.Now.Month - 1);
                cmbano.SelectedText = Convert.ToString(DateTime.Now.Year);

            }
            catch
            {
                MessageBox.Show("No hay conexion a internet");
                btnconectar.Visible = true;
            }
        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
            dgvcomisiones2.Rows.Clear();
            llenadotabla();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form8 aviso = new Form8();
            aviso.Show();
        }

        private void btnmipreport_Click(object sender, EventArgs e)
        {
            Form2 reporte = new Form2();
            Form3 reporte2 = new Form3();
            Form4 reporte3 = new Form4();
            Form5 reporte4 = new Form5();
            Form6 reporte5 = new Form6();
            Form7 reporte6 = new Form7();
            Form9 reporte7 = new Form9();
            Form12 reporte8 = new Form12();


            //PRESTAMOS OTORGADOS
            for (int i = 0; i < dgvpotorgados.Rows.Count - 1; i++)
            {
                datospotorgados datospotorgados = new datospotorgados();


                datospotorgados.fechapagopotorgados = (DateTime)dgvpotorgados.Rows[i].Cells[0].Value;
                datospotorgados.pagarepotorgados = (int)dgvpotorgados.Rows[i].Cells[1].Value;
                datospotorgados.valepotorgados = (string)dgvpotorgados.Rows[i].Cells[2].Value;
                datospotorgados.montovalepotorgados = Math.Round((decimal)dgvpotorgados.Rows[i].Cells[3].Value, 2);
                datospotorgados.adeudopotorgados = Math.Round((decimal)dgvpotorgados.Rows[i].Cells[4].Value, 2);
                datospotorgados.sucursalpotorgados = (string)dgvpotorgados.Rows[i].Cells[5].Value;
                datospotorgados.clientepotorgados = (string)dgvpotorgados.Rows[i].Cells[6].Value;
                datospotorgados.quincenaspotorgados = (Int16)dgvpotorgados.Rows[i].Cells[7].Value;
                datospotorgados.numpagospotorgados = (Int16)dgvpotorgados.Rows[i].Cells[8].Value;
                datospotorgados.tipopotorgados = (string)dgvpotorgados.Rows[i].Cells[9].Value;
                datospotorgados.pagominpotorgados = Math.Round((decimal)dgvpotorgados.Rows[i].Cells[10].Value, 2);
                reporte.datospotorgados.Add(datospotorgados);
                reporte2.datospotorgados.Add(datospotorgados);
                reporte3.datospotorgados.Add(datospotorgados);
                reporte5.datospotorgados.Add(datospotorgados);
                reporte7.datospotorgados.Add(datospotorgados);
                reporte8.datospotorgados.Add(datospotorgados);


            }
            //PRESTAMOS PERSONALES
            for (int i = 0; i < dgvppersonales.Rows.Count - 1; i++)
            {
                datosppersonales datosppersonales = new datosppersonales();
                datosppersonales.fechapagoppersonales = (DateTime)dgvppersonales.Rows[i].Cells[0].Value;
                datosppersonales.pagareppersonales = (int)dgvppersonales.Rows[i].Cells[1].Value;
                datosppersonales.valeppersonales = (string)dgvppersonales.Rows[i].Cells[2].Value;
                datosppersonales.montovaleppersonales = Math.Round((decimal)dgvppersonales.Rows[i].Cells[3].Value, 2);
                datosppersonales.adeudoppersonales = Math.Round((decimal)dgvppersonales.Rows[i].Cells[4].Value, 2);
                datosppersonales.sucursalppersonales = (string)dgvppersonales.Rows[i].Cells[5].Value;
                datosppersonales.clienteppersonales = (string)dgvppersonales.Rows[i].Cells[6].Value;
                datosppersonales.quincenasppersonales = (Int16)dgvppersonales.Rows[i].Cells[7].Value;
                datosppersonales.numpagosppersonales = (Int16)dgvppersonales.Rows[i].Cells[8].Value;
                datosppersonales.tipoppersonales = (string)dgvppersonales.Rows[i].Cells[9].Value;
                datosppersonales.pagominppersonales = Math.Round((decimal)dgvppersonales.Rows[i].Cells[10].Value, 2);
                reporte.datosppersonales.Add(datosppersonales);
                reporte2.datosppersonales.Add(datosppersonales);
                reporte8.datosppersonales.Add(datosppersonales);

            }
            //PRESTAMOS EN MORA
            for (int i = 0; i < dgvpmora.Rows.Count - 1; i++)
            {
                datospmora datospmora = new datospmora();

                datospmora.fechapagopmora = (DateTime)dgvpmora.Rows[i].Cells[0].Value;
                datospmora.pagarepmora = (int)dgvpmora.Rows[i].Cells[1].Value;
                datospmora.valepmora = (string)dgvpmora.Rows[i].Cells[2].Value;
                datospmora.montovalepmora = Math.Round((decimal)dgvpmora.Rows[i].Cells[3].Value, 2);
                datospmora.adeudopmora = Math.Round((decimal)dgvpmora.Rows[i].Cells[4].Value, 2);
                datospmora.sucursalpmora = (string)dgvpmora.Rows[i].Cells[5].Value;
                datospmora.clientepmora = (string)dgvpmora.Rows[i].Cells[6].Value;
                datospmora.quincenaspmora = (Int16)dgvpmora.Rows[i].Cells[7].Value;
                datospmora.numpagospmora = (Int16)dgvpmora.Rows[i].Cells[8].Value;
                datospmora.tipopmora = (string)dgvpmora.Rows[i].Cells[9].Value;
                datospmora.pagominpmora = Math.Round((decimal)dgvpmora.Rows[i].Cells[10].Value, 2);
                reporte.datospmora.Add(datospmora);
                reporte4.datospmora.Add(datospmora);
                reporte5.datospmora.Add(datospmora);
                reporte6.datospmora.Add(datospmora);
                reporte7.datospmora.Add(datospmora);
                reporte8.datospmora.Add(datospmora);

            }
            //PRESTAMOS PERSONALES EN MORA
            for (int i = 0; i < dgvppmora.Rows.Count - 1; i++)
            {
                datosppmora datosppmora = new datosppmora();

                datosppmora.fechapagoppmora = (DateTime)dgvppmora.Rows[i].Cells[0].Value;
                datosppmora.pagareppmora = (int)dgvppmora.Rows[i].Cells[1].Value;
                datosppmora.valeppmora = (string)dgvppmora.Rows[i].Cells[2].Value;
                datosppmora.montovaleppmora = Math.Round((decimal)dgvppmora.Rows[i].Cells[3].Value, 2);
                datosppmora.adeudoppmora = Math.Round((decimal)dgvppmora.Rows[i].Cells[4].Value, 2);
                datosppmora.sucursalppmora = (string)dgvppmora.Rows[i].Cells[5].Value;
                datosppmora.clienteppmora = (string)dgvppmora.Rows[i].Cells[6].Value;
                datosppmora.quincenasppmora = (Int16)dgvppmora.Rows[i].Cells[7].Value;
                datosppmora.numpagosppmora = (Int16)dgvppmora.Rows[i].Cells[8].Value;
                datosppmora.tipoppmora = (string)dgvppmora.Rows[i].Cells[9].Value;
                datosppmora.pagominppmora = Math.Round((decimal)dgvppmora.Rows[i].Cells[10].Value, 2);
                reporte.datosppmora.Add(datosppmora);
                reporte4.datosppmora.Add(datosppmora);
                reporte7.datosppmora.Add(datosppmora);

            }
            //COMISIONES
            for (int i = 0; i < dgvcomisiones2.Rows.Count - 1; i++)
            {

                datoscomision datoscomision = new datoscomision();

                datoscomision.fechapagocomision = (string)dgvcomisiones2.Rows[i].Cells[0].Value;
                datoscomision.porcentajecomision = (string)dgvcomisiones2.Rows[i].Cells[1].Value;
                datoscomision.descmoracomision = Math.Round((decimal)dgvcomisiones2.Rows[i].Cells[2].Value, 2);
                datoscomision.clientecomision = Math.Round((decimal)dgvcomisiones2.Rows[i].Cells[3].Value, 2);
                datoscomision.personalcomision = Math.Round(Convert.ToDouble((string)lbltotalppersonales.Text), 2);
                decimal[] total = new decimal[dgvcomisiones2.Rows.Count - 1];
                total[i] = Math.Round(Convert.ToDecimal(dgvcomisiones2[5, i].Value.ToString()), 2);
                datoscomision.totalcomision = total[i];
                reporte.datoscomision.Add(datoscomision);
                reporte2.datoscomision.Add(datoscomision);
                reporte3.datoscomision.Add(datoscomision);
                reporte5.datoscomision.Add(datoscomision);
                reporte7.datoscomision.Add(datoscomision);
                reporte8.datoscomision.Add(datoscomision);
            }
            //PENALIZACIONES
            for (int i = 0; i < dgvpenalizacion.Rows.Count - 1; i++)
            {
                datospenalizacion datospenalizacion = new datospenalizacion();

                datospenalizacion.fechapenalizacion = (string)dgvpenalizacion.Rows[i].Cells[0].Value;
                datospenalizacion.tipopenalizacion = (string)dgvpenalizacion.Rows[i].Cells[1].Value;
                datospenalizacion.porcentajepenalizacion = (string)dgvpenalizacion.Rows[i].Cells[2].Value;
                datospenalizacion.totalpenalizacion = Math.Round((decimal)dgvpenalizacion.Rows[i].Cells[3].Value, 2);
                datospenalizacion.clientepenalizacion = Math.Round((double)dgvpenalizacion.Rows[i].Cells[4].Value, 2);
                datospenalizacion.personalpenalizacion = Math.Round(Convert.ToDouble((string)lbltotalppmora.Text), 2);
                decimal[] total = new decimal[dgvpenalizacion.Rows.Count - 1];
                total[i] = Math.Round(Convert.ToDecimal(dgvpenalizacion[6, i].Value.ToString()), 2);
                datospenalizacion.totalmoratoriapenalizacion = total[i];
                reporte.datospenalizacion.Add(datospenalizacion);
                reporte5.datospenalizacion.Add(datospenalizacion);
                reporte4.datospenalizacion.Add(datospenalizacion);
                reporte6.datospenalizacion.Add(datospenalizacion);
                reporte7.datospenalizacion.Add(datospenalizacion);
                reporte8.datospenalizacion.Add(datospenalizacion);

            }
            string mes = "";
            if (cmbmes.SelectedIndex == 0)
            {
                mes = "01";
            }
            if (cmbmes.SelectedIndex == 1)
            {
                mes = "02";
            }
            if (cmbmes.SelectedIndex == 2)
            {
                mes = "03";
            }
            if (cmbmes.SelectedIndex == 3)
            {
                mes = "04";
            }
            if (cmbmes.SelectedIndex == 4)
            {
                mes = "05";
            }
            if (cmbmes.SelectedIndex == 5)
            {
                mes = "06";
            }
            if (cmbmes.SelectedIndex == 6)
            {
                mes = "07";
            }
            if (cmbmes.SelectedIndex == 7)
            {
                mes = "08";
            }
            if (cmbmes.SelectedIndex == 8)
            {
                mes = "09";
            }
            if (cmbmes.SelectedIndex == 9)
            {
                mes = "10";
            }
            if (cmbmes.SelectedIndex == 10)
            {
                mes = "11";
            }
            if (cmbmes.SelectedIndex == 11)
            {
                mes = "12";
            }

            DateTime oPrimerDiaDelMes, oUltimoDiaDelMes;
            int dia = 0;
            if (cmbdia.SelectedIndex == 1)
            {
                oPrimerDiaDelMes = new DateTime(Convert.ToInt32(cmbano.Text), Convert.ToInt32(mes), 1);

                //Y de la siguiente forma obtenemos el ultimo dia del mes
                //agregamos 1 mes al objeto anterior y restamos 1 día.
                oUltimoDiaDelMes = oPrimerDiaDelMes.AddMonths(1).AddDays(-1);
                dia = oUltimoDiaDelMes.Day;
            }
            else
            {
                dia = 15;
            }

            string fechacorte = dia.ToString() + "/" + cmbmes.Text + "/" + cmbano.Text;

            datosgenerales datosgenerales = new datosgenerales();

            datosgenerales.fechageneral = (string)fechacorte;
            datosgenerales.distribuidor = (string)cmbdist.Text;
            datosgenerales.limitecredito = (string)lbcredlim.Text;
            datosgenerales.creditodisp = (string)lbcreddisp.Text;
            datosgenerales.totalpotorgados = (string)lbltotalpotorgados.Text;
            datosgenerales.totalppersonal = (string)lbltotalppersonales.Text;
            datosgenerales.totalpomora = (string)lbltotalpomora.Text;
            datosgenerales.totalppmora = (string)lbltotalppmora.Text;
            datosgenerales.totalgeneral = (string)lbltotalgeneral.Text;
            datosgenerales.numrenglones = (string)lblnumrenglones.Text;
            datosgenerales.comentarios = (string)txtcomentarios.Text;
            reporte.datosgenerales.Add(datosgenerales);
            reporte2.datosgenerales.Add(datosgenerales);
            reporte3.datosgenerales.Add(datosgenerales);
            reporte4.datosgenerales.Add(datosgenerales);
            reporte5.datosgenerales.Add(datosgenerales);
            reporte6.datosgenerales.Add(datosgenerales);
            reporte7.datosgenerales.Add(datosgenerales);
            reporte8.datosgenerales.Add(datosgenerales);


            //PRESTAMOS OTORGADOS, PRESTAMOS PERSONALES, PRESTAMOS MORA, PRESTAMOS PERSONALES EN MORA
            if (dgvpotorgados.Rows.Count > 1 && dgvppersonales.Rows.Count > 1 && dgvpmora.Rows.Count > 1 && dgvppmora.Rows.Count > 1)
            {
                reporte.ShowDialog();
            }
            //PRESTAMOS OTORGADOS, PRESTAMOS PERSONALES
            if (dgvpmora.Rows.Count == 1 && dgvppmora.Rows.Count == 1 && dgvpotorgados.Rows.Count > 1 && dgvppersonales.Rows.Count > 1)
            {
                reporte2.ShowDialog();
            }
            //PRESTAMOS MORA, PRESTAMO PERSONALES EN MORA
            if (dgvpmora.Rows.Count > 1 && dgvppmora.Rows.Count > 1 && dgvpotorgados.Rows.Count == 1 && dgvppersonales.Rows.Count == 1)
            {
                reporte4.ShowDialog();
            }
            //PRESTAMOS OTORGADOS
            if (dgvpotorgados.Rows.Count > 1 && dgvppmora.Rows.Count == 1 && dgvpmora.Rows.Count == 1 && dgvppersonales.Rows.Count == 1)
            {
                reporte3.ShowDialog();
            }
            //PRESTAMOS OTORGADOS, PRESTAMOS EN MORA
            if (dgvppersonales.Rows.Count == 1 && dgvppmora.Rows.Count == 1 && dgvpotorgados.Rows.Count > 1 && dgvpmora.Rows.Count > 1)
            {
                reporte5.ShowDialog();
            }
            //PRESTAMOS EN MORA
            if (dgvpmora.Rows.Count > 1 && dgvppmora.Rows.Count == 1 && dgvpotorgados.Rows.Count == 1 && dgvppersonales.Rows.Count == 1)
            {
                reporte6.ShowDialog();
            }
            //PRESTAMOS EN MORA, PRESTAMOS PERSONALES EN MORA, PRESTAMOS OTORGADOS
            if (dgvppersonales.Rows.Count == 1 && dgvpotorgados.Rows.Count > 1 && dgvppmora.Rows.Count > 1 && dgvpmora.Rows.Count > 1)
            {
                reporte7.ShowDialog();
            }
            //PRESTAMOS EN MORA, PRESTAMOS PERSONALES, PRESTAMOS OTORGADOS
            if (dgvpmora.Rows.Count == 1 && dgvpotorgados.Rows.Count > 1 && dgvppmora.Rows.Count > 1 && dgvppersonales.Rows.Count > 1)
            {
                reporte8.ShowDialog();
            }

            if (dgvpotorgados.Rows.Count > 1 && dgvppersonales.Rows.Count > 1 && dgvpmora.Rows.Count > 1 && dgvppmora.Rows.Count == 1)
            {
                reporte.ShowDialog();
            }
            if (dgvpmora.Rows.Count == 1 && dgvppmora.Rows.Count == 1 && dgvpotorgados.Rows.Count == 1 && dgvppersonales.Rows.Count > 1)
            {
                reporte2.ShowDialog();
            }
            if(dgvpotorgados.Rows.Count == 1 && dgvppersonales.Rows.Count > 1 && dgvpmora.Rows.Count > 1 && dgvppmora.Rows.Count > 1)
                reporte.ShowDialog();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormRecibos FormR = new FormRecibos();
            for (int i = 0; i < dgvpotorgados.Rows.Count - 1; i++)
            {
                datospotorgados datospotorgados = new datospotorgados();


                datospotorgados.fechapagopotorgados = (DateTime)dgvpotorgados.Rows[i].Cells[0].Value;
                datospotorgados.pagarepotorgados = (int)dgvpotorgados.Rows[i].Cells[1].Value;
                datospotorgados.valepotorgados = (string)dgvpotorgados.Rows[i].Cells[2].Value;
                datospotorgados.montovalepotorgados = Math.Round((decimal)dgvpotorgados.Rows[i].Cells[3].Value, 2);
                datospotorgados.adeudopotorgados = Math.Round((decimal)dgvpotorgados.Rows[i].Cells[4].Value, 2);
                datospotorgados.sucursalpotorgados = (string)dgvpotorgados.Rows[i].Cells[5].Value;
                datospotorgados.clientepotorgados = (string)dgvpotorgados.Rows[i].Cells[6].Value;
                datospotorgados.quincenaspotorgados = (Int16)dgvpotorgados.Rows[i].Cells[7].Value;
                datospotorgados.numpagospotorgados = (Int16)dgvpotorgados.Rows[i].Cells[8].Value;
                datospotorgados.tipopotorgados = (string)dgvpotorgados.Rows[i].Cells[9].Value;
                datospotorgados.pagominpotorgados = Math.Round((decimal)dgvpotorgados.Rows[i].Cells[10].Value, 2);

                FormR.datospotorgados.Add(datospotorgados);


            }

            for(int i = 0; i < dgvppersonales.Rows.Count - 1; i++)
            {
                datosppersonales datosppersonales = new datosppersonales();
                datosppersonales.fechapagoppersonales = (DateTime)dgvppersonales.Rows[i].Cells[0].Value;
                datosppersonales.pagareppersonales = (int)dgvppersonales.Rows[i].Cells[1].Value;
                datosppersonales.valeppersonales = (string)dgvppersonales.Rows[i].Cells[2].Value;
                datosppersonales.montovaleppersonales = Math.Round((decimal)dgvppersonales.Rows[i].Cells[3].Value, 2);
                datosppersonales.adeudoppersonales = Math.Round((decimal)dgvppersonales.Rows[i].Cells[4].Value, 2);
                datosppersonales.sucursalppersonales = (string)dgvppersonales.Rows[i].Cells[5].Value;
                datosppersonales.clienteppersonales = (string)dgvppersonales.Rows[i].Cells[6].Value;
                datosppersonales.quincenasppersonales = (Int16)dgvppersonales.Rows[i].Cells[7].Value;
                datosppersonales.numpagosppersonales = (Int16)dgvppersonales.Rows[i].Cells[8].Value;
                datosppersonales.tipoppersonales = (string)dgvppersonales.Rows[i].Cells[9].Value;
                datosppersonales.pagominppersonales = Math.Round((decimal)dgvppersonales.Rows[i].Cells[10].Value, 2);
                FormR.datosppersonales.Add(datosppersonales);

            }
            DateTime oPrimerDiaDelMes, oUltimoDiaDelMes;
            int dia = 0;
            string mes = "";
            if (cmbmes.SelectedIndex == 0)
            {
                mes = "01";
            }
            if (cmbmes.SelectedIndex == 1)
            {
                mes = "02";
            }
            if (cmbmes.SelectedIndex == 2)
            {
                mes = "03";
            }
            if (cmbmes.SelectedIndex == 3)
            {
                mes = "04";
            }
            if (cmbmes.SelectedIndex == 4)
            {
                mes = "05";
            }
            if (cmbmes.SelectedIndex == 5)
            {
                mes = "06";
            }
            if (cmbmes.SelectedIndex == 6)
            {
                mes = "07";
            }
            if (cmbmes.SelectedIndex == 7)
            {
                mes = "08";
            }
            if (cmbmes.SelectedIndex == 8)
            {
                mes = "09";
            }
            if (cmbmes.SelectedIndex == 9)
            {
                mes = "10";
            }
            if (cmbmes.SelectedIndex == 10)
            {
                mes = "11";
            }
            if (cmbmes.SelectedIndex == 11)
            {
                mes = "12";
            }
            if (cmbdia.SelectedIndex == 1)
            {
                oPrimerDiaDelMes = new DateTime(Convert.ToInt32(cmbano.Text), Convert.ToInt32(mes), 1);

                //Y de la siguiente forma obtenemos el ultimo dia del mes
                //agregamos 1 mes al objeto anterior y restamos 1 día.
                oUltimoDiaDelMes = oPrimerDiaDelMes.AddMonths(1).AddDays(-1);
                dia = oUltimoDiaDelMes.Day;
            }
            else
            {
                dia = 15;
            }
            string fechacorte = dia.ToString() + "/" + cmbmes.Text + "/" + cmbano.Text;

            datosgenerales datosgenerales = new datosgenerales();

            datosgenerales.fechageneral = (string)fechacorte;
            datosgenerales.distribuidor = (string)cmbdist.Text;
            datosgenerales.limitecredito = (string)lbcredlim.Text;
            datosgenerales.creditodisp = (string)lbcreddisp.Text;
            datosgenerales.totalpotorgados = (string)lbltotalpotorgados.Text;
            datosgenerales.totalppersonal = (string)lbltotalppersonales.Text;
            datosgenerales.totalpomora = (string)lbltotalpomora.Text;
            datosgenerales.totalppmora = (string)lbltotalppmora.Text;
            datosgenerales.totalgeneral = (string)lbltotalgeneral.Text;
            datosgenerales.numrenglones = (string)lblnumrenglones.Text;
            datosgenerales.comentarios = (string)txtcomentarios.Text;
            FormR.datosgenerales.Add(datosgenerales);
            FormR.Show();
        }

        private void dgvppersonales_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            decimal totalppersonales = 0;
            for (int i = 0; i < dgvppersonales.Rows.Count - 1; i++)
            {
                totalppersonales += Convert.ToDecimal(dgvppersonales[10, i].Value);
                Convert.ToDouble(totalppersonales);
                lbltotalppersonales.Text = Math.Round(totalppersonales, 2).ToString("000.00");
            }

            for (int i = 0; i < dgvcomisiones2.Rows.Count - 1; i++)
            {
                dgvcomisiones2[4, i].Value = totalppersonales.ToString();
                double totalpagopersonal = Convert.ToDouble(dgvcomisiones2[3, i].Value) + Convert.ToDouble(dgvcomisiones2[4, i].Value);
                dgvcomisiones2[5, i].Value = Convert.ToString(totalpagopersonal);
                Convert.ToDouble(totalppersonales);
            }
            for (int i = 0; i < dgvppersonales.Rows.Count - 1; i++)
            {
                Convert.ToDouble(dgvppersonales[10, i].Value);
            }
            Convert.ToDouble(totalppersonales);
            decimal totalgeneral = Convert.ToDecimal(lbltotalpotorgados.Text) + Convert.ToDecimal(lbltotalppersonales.Text) + Convert.ToDecimal(lbltotalpomora.Text) + Convert.ToDecimal(lbltotalppmora.Text);
            lbltotalgeneral.Text = totalgeneral.ToString("N2");
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            dgvcomisiones2.Rows.Clear();
            llenadotabla();
        }
        private void llenadotabla()
        {
            txtcomentarios.Text = "";
            string ide = cmbdist.Text;
            string[] idesep;
            idesep = ide.Split(' ');
            int ident2 = Convert.ToInt32(idesep[0]);

            try
            {
                cn.Open();
                SqlCommand cmdcredito = new SqlCommand("SELECT credito FROM clientes WHERE numdistribuidor = '" + ident2 + "'", cn);
                SqlDataAdapter dalc = new SqlDataAdapter(cmdcredito);
                SqlDataReader readerlc = cmdcredito.ExecuteReader();

                decimal creditl = 0;

                if (readerlc.Read())
                {
                    creditl = (decimal)readerlc["credito"];

                    lbcredlim.Text = "$" + Math.Round((decimal)readerlc["credito"], 2).ToString("N2");
                }

                decimal credito2 = creditl;
                readerlc.Close();

                SqlCommand cmd = new SqlCommand("SELECT SUM(pp.pago) pagoo FROM pagares p, pagaresperiodos pp WHERE p.idpagare = pp.idpagare AND p.iddistribuidor = (SELECT idcliente FROM clientes WHERE numdistribuidor = '" + ident2 + "') AND p.status IN ('P', 'D') AND PP.idrecibo IS NULL", cn);
                SqlDataAdapter dacd = new SqlDataAdapter(cmd);

                SqlDataReader readercd = cmd.ExecuteReader();

                if (readercd.Read())
                {
                    lbcreddisp.Text = "$" + Math.Round(creditl - (decimal)readercd["pagoo"], 2).ToString("N2");

                }
                cn.Close();
            }
            catch
            {

            }
            //try
            //{

         
            string mes = "";
                
                string ano = cmbano.Text;


                #region -Asignacion de Meses-
                if (cmbmes.SelectedIndex == 0)
                {
                    mes = "01";
                }
                if (cmbmes.SelectedIndex == 1)
                {
                    mes = "02";
                }
                if (cmbmes.SelectedIndex == 2)
                {
                    mes = "03";
                }
                if (cmbmes.SelectedIndex == 3)
                {
                    mes = "04";
                }
                if (cmbmes.SelectedIndex == 4)
                {
                    mes = "05";
                }
                if (cmbmes.SelectedIndex == 5)
                {
                    mes = "06";
                }
                if (cmbmes.SelectedIndex == 6)
                {
                    mes = "07";
                }
                if (cmbmes.SelectedIndex == 7)
                {
                    mes = "08";
                }
                if (cmbmes.SelectedIndex == 8)
                {
                    mes = "09";
                }
                if (cmbmes.SelectedIndex == 9)
                {
                    mes = "10";
                }
                if (cmbmes.SelectedIndex == 10)
                {
                    mes = "11";
                }
                if (cmbmes.SelectedIndex == 11)
                {
                    mes = "12";
                }


            DateTime oPrimerDiaDelMes, oUltimoDiaDelMes;
            int dia = 0;
            if (cmbdia.SelectedIndex == 1)
            {
                oPrimerDiaDelMes = new DateTime(Convert.ToInt32(cmbano.Text), Convert.ToInt32(mes), 1);

                //Y de la siguiente forma obtenemos el ultimo dia del mes
                //agregamos 1 mes al objeto anterior y restamos 1 día.
                oUltimoDiaDelMes = oPrimerDiaDelMes.AddMonths(1).AddDays(-1);
                dia = oUltimoDiaDelMes.Day;
            }
            else
            {
                dia = 15;
            }
            string dia2 = dia.ToString();
            #endregion

            /*<-------------PRESTAMOS OTORGADOS----------------------------------------------------------------------->*/

            #region -Prestamos Otorgados-
            SqlCommand cmdpres = new SqlCommand("SELECT pp.fechapago, p.numpagare, " +
                "ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio," +
                " pp.montoprestamo, " +
                "ROUND(dbo.f_Saldo_NumPago(pp.numpago, p.idpagare),2,0), " +
                "s.razonsocial, " +
                "ISNULL(RTRIM(nombre1) + ' ' + " +
                "ISNULL(RTRIM(nombre2), '') + ' ' + " +
                "RTRIM(appaterno) + ' ' + " +
                "ISNULL(RTRIM(APMATERNO), ''), '') As nombcomp, " +
                "pp.numquincenas, " +
                "pp.numpago, " +
                "p.status, " +
                "ROUND(pp.pago,2,0) " +
                "FROM  pagaresperiodos pp, clientes c, pagares p, vales v, sucursales s " +
                "WHERE pp.idrecibo IS NULL " +
                "AND pp.fechapago = '" + ano + "-" + mes + "-" + dia + "' " +
                "AND p.status IN('P', 'D') " +
                "AND p.iddistribuidor = (SELECT idcliente FROM clientes WHERE numdistribuidor = '" + ident2 + "') " +
                "AND p.idpagare = pp.idpagare " +
                "AND c.idcliente = p.idcliente " +
                "AND  c.idcliente <> v.idcliente " +
                "AND v.idpagare = pp.idpagare " +
                "AND p.idsucursal = s.idsucursal " +
                "AND p.tipopagare IS NULL " +

                "UNION " +

                "SELECT pp.fechapago, p.numpagare, " +
                "ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, " +
                "pp.montoprestamo, " +
                "ROUND(dbo.f_Saldo_NumPago(pp.numpago, p.idpagare),2,0), " +
                "s.razonsocial, " +
                "ISNULL(RTRIM(nombre1) + ' ' + " +
                "ISNULL(RTRIM(nombre2), '') + ' ' + " +
                "RTRIM(appaterno) + ' ' + " +
                "ISNULL(RTRIM(APMATERNO), ''), '') As nombcomp, " +
                "pp.numquincenas, " +
                "pp.numpago, " +
                "p.status, " +
                "ROUND(pp.pago,2,0) " +
                "FROM  pagaresperiodos pp, clientes c, pagares p, valesvirtuales v, sucursales s " +
                "WHERE pp.idrecibo IS NULL " +
                "AND pp.fechapago = '" + ano + "-" + mes + "-" + dia + "' " +
                "AND p.status IN('P', 'D') " +
                "AND p.iddistribuidor = (SELECT idcliente FROM clientes WHERE numdistribuidor = '" + ident2 + "') " +
                "AND p.idpagare = pp.idpagare " +
                "AND c.idcliente = p.idcliente " +
                "AND  c.idcliente <> v.iddist " +
                "AND v.idpagare = pp.idpagare " +
                "AND p.idsucursal = s.idsucursal", cn);

                SqlDataAdapter da = new SqlDataAdapter(cmdpres);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvpotorgados.DataSource = dt;
                decimal totalpotorgados = 0;


                dgvpotorgados.Columns[0].HeaderText = "FECHA PAGO".ToString();
                dgvpotorgados.Columns[1].HeaderText = "PAGARE".ToString();
                dgvpotorgados.Columns[2].HeaderText = "VALE".ToString();
                dgvpotorgados.Columns[3].HeaderText = "MONTO VALE".ToString();
                dgvpotorgados.Columns[4].HeaderText = "ADEUDO".ToString();
                dgvpotorgados.Columns[5].HeaderText = "SUCURSAL".ToString();
                dgvpotorgados.Columns[6].HeaderText = "CLIENTE".ToString();
                dgvpotorgados.Columns[7].HeaderText = "QUINCENAS".ToString();
                dgvpotorgados.Columns[8].HeaderText = "NUM. PAGOS".ToString();
                dgvpotorgados.Columns[9].HeaderText = "TIPO".ToString();
                dgvpotorgados.Columns[10].HeaderText = "PAGO MINIMO".ToString();






                DateTime fechacorte = DateTime.Parse(dia + "-" + mes + "-" + ano);
                string info = cmbdist.Text;
                string[] sepa;
                sepa = info.Split(' ');
                string nombre = sepa[2] + " " + sepa[3] + " " + sepa[4] + " " + sepa[5];





                lbltotalpotorgados.Text = "0";
                for (int i = 0; i < dgvpotorgados.Rows.Count - 1; i++)
                {
                    totalpotorgados += Convert.ToDecimal(dgvpotorgados[10, i].Value);
                    lbltotalpotorgados.Text = Math.Round(totalpotorgados, 2).ToString("N2");
                }

                for (int i = 0; i < dgvpotorgados.Rows.Count - 1; i++)
                {

                    if (Convert.ToDateTime(dgvpotorgados[0, i].Value) < Convert.ToDateTime(fechacorte))
                    {
                        dgvpotorgados[9, i].Value = "MORA";
                    }
                    else
                    {
                        dgvpotorgados[9, i].Value = "DESC";
                    }

                }
                #endregion


                /*<----------------PRESTAMOS PERSONALES-------------------------------------------------------------------->*/


                #region - PRESTAMOS PERSONALES -

                SqlCommand cmdpp = new SqlCommand("SELECT pp.fechapago, p.numpagare, " +
                    "ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, " +
                    "pp.montoprestamo, ROUND(dbo.f_Saldo_NumPago(pp.numpago, p.idpagare),2,0), " +
                    "s.razonsocial, ISNULL(RTRIM(nombre1) + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + " +
                    "ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(APMATERNO), ''), '') As nombcomp, " +
                    "pp.numquincenas, pp.numpago, p.status, ROUND(pp.pago, 2 ,0) " +
                    "FROM  pagaresperiodos pp, clientes c, pagares p, vales v, sucursales s " +
                    "WHERE pp.idrecibo IS NULL " +
                    "AND pp.fechapago = '" + ano + "-" + mes + "-" + dia + "' " +
                    "AND p.status IN('P', 'D') " +
                    "AND p.iddistribuidor = (SELECT idcliente FROM clientes WHERE numdistribuidor = '" + ident2 + "') " +
                    "AND p.idpagare = pp.idpagare " +
                    "AND c.idcliente = p.idcliente " +
                    "AND c.idcliente = v.idcliente " +
                    "AND v.idpagare = pp.idpagare " +
                    "AND p.idsucursal = s.idsucursal " +
                    "AND p.tipopagare IS NULL " +
                    "UNION " +
                    "SELECT pp.fechapago, p.numpagare, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, " +
                    "pp.montoprestamo,ROUND(dbo.f_Saldo_NumPago(pp.numpago, p.idpagare),2,0), " +
                    "s.razonsocial, ISNULL(RTRIM(nombre1) + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + " +
                    "ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(APMATERNO), ''), '') As nombcomp, " +
                    "pp.numquincenas, pp.numpago, p.status, ROUND(pp.pago, 2 ,0) " +
                    "FROM  pagaresperiodos pp, clientes c, pagares p, valesvirtuales v, sucursales s " +
                    "WHERE pp.idrecibo IS NULL " +
                    "AND pp.fechapago = '" + ano + "-" + mes + "-" + dia + "' " +
                    "AND p.status IN('P', 'D') " +
                    "AND p.iddistribuidor = (SELECT idcliente FROM clientes WHERE numdistribuidor = '" + ident2 + "') " +
                    "AND p.idpagare = pp.idpagare " +
                    "AND c.idcliente = p.idcliente " +
                    "AND c.idcliente = v.iddist " +
                    "AND v.idpagare = pp.idpagare " +
                    "AND p.idsucursal = s.idsucursal", cn);

                SqlDataAdapter dapp = new SqlDataAdapter(cmdpp);
                DataTable dtpp = new DataTable();

                dapp.Fill(dtpp);
                dgvppersonales.DataSource = dtpp;

                for (int i = 0; i < dgvppersonales.Rows.Count - 1; i++)
                {
                    dgvppersonales[9, i].Value = "DESC";
                    dgvppersonales[10, i].ReadOnly = false;

                }

                decimal totalppersonales = 0;
                lbltotalppersonales.Text = "0";
                for (int i = 0; i < dgvppersonales.Rows.Count - 1; i++)
                {
                    totalppersonales += Convert.ToDecimal(dgvppersonales[10, i].Value);
                    this.lbltotalppersonales.Text = Math.Round(totalppersonales, 2).ToString("N2");
                    Convert.ToDecimal(totalppersonales);
                }

                #region - Cabeceras de la tabla -	
                dgvppersonales.Columns[0].HeaderText = "FECHA PAGO".ToString();
                dgvppersonales.Columns[1].HeaderText = "PAGARE".ToString();
                dgvppersonales.Columns[2].HeaderText = "VALE".ToString();
                dgvppersonales.Columns[3].HeaderText = "MONTO VALE".ToString();
                dgvppersonales.Columns[4].HeaderText = "ADEUDO".ToString();
                dgvppersonales.Columns[5].HeaderText = "SUCURSAL".ToString();
                dgvppersonales.Columns[6].HeaderText = "CLIENTE".ToString();
                dgvppersonales.Columns[7].HeaderText = "QUINCENAS".ToString();
                dgvppersonales.Columns[8].HeaderText = "NUM. PAGOS".ToString();
                dgvppersonales.Columns[9].HeaderText = "TIPO".ToString();
                dgvppersonales.Columns[10].HeaderText = "PAGO MINIMO".ToString();
                #endregion

                #endregion

                /*<-----------------PRESTAMOS EN MORA------------------------------------------------------------------->*/


                #region - PRESTAMOS EN MORA -
                SqlCommand cmdpmora = new SqlCommand("SELECT pp.fechapago, p.numpagare, " +
                    "ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, " +
                    "pp.montoprestamo, ROUND(dbo.f_Saldo_NumPago(pp.numpago, p.idpagare),2,0), " +
                    "s.razonsocial, ISNULL(RTRIM(nombre1) + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + " +
                    "RTRIM(appaterno) + ' ' + ISNULL(RTRIM(APMATERNO), ''), '') As nombcomp, " +
                    "pp.numquincenas, pp.numpago, p.status, ROUND(pp.pago,2,0) " +
                    "FROM  pagaresperiodos pp, clientes c, pagares p, vales v, sucursales s " +
                    "WHERE pp.idrecibo IS NULL AND pp.fechapago <'" + ano + "-" + mes + "-" + dia + "' " +
                    "AND p.status IN('P', 'D') " +
                    "AND p.iddistribuidor = (SELECT idcliente FROM clientes WHERE numdistribuidor = '" + ident2 + "') " +
                    "AND p.idpagare = pp.idpagare " +
                    "AND c.idcliente = p.idcliente " +
                    "AND c.idcliente <> v.idcliente " +
                    "AND v.idpagare = pp.idpagare " +
                    "AND p.idsucursal = s.idsucursal " +
                    "AND p.tipopagare IS NULL " +
                    "UNION " +
                    "SELECT pp.fechapago, p.numpagare, " +
                    "ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, " +
                    "pp.montoprestamo, ROUND(dbo.f_Saldo_NumPago(pp.numpago, p.idpagare),2,0), s.razonsocial, " +
                    "ISNULL(RTRIM(nombre1) + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + " +
                    "RTRIM(appaterno) + ' ' + ISNULL(RTRIM(APMATERNO), ''), '') As nombcomp, " +
                    "pp.numquincenas, pp.numpago, p.status, ROUND(pp.pago,2,0) " +
                    "FROM  pagaresperiodos pp, clientes c, pagares p, valesvirtuales v, sucursales s " +
                    "WHERE pp.idrecibo IS NULL " +
                    "AND pp.fechapago <'" + ano + "-" + mes + "-" + dia + "' " +
                    "AND p.status IN('P', 'D') " +
                    "AND p.iddistribuidor = (SELECT idcliente FROM clientes WHERE numdistribuidor = '" + ident2 + "') " +
                    "AND p.idpagare = pp.idpagare " +
                    "AND c.idcliente = p.idcliente " +
                    "AND c.idcliente <> v.iddist " +
                    "AND v.idpagare = pp.idpagare " +
                    "AND p.idsucursal = s.idsucursal", cn);

                SqlDataAdapter dapmora = new SqlDataAdapter(cmdpmora);
                DataTable dtpmora = new DataTable();

                dapmora.Fill(dtpmora);
                dgvpmora.DataSource = dtpmora;
                dgvpmora.ReadOnly = true;



                decimal totalpomora = 0;
                lbltotalpomora.Text = "0";
                for (int i = 0; i < dgvpmora.Rows.Count - 1; i++)
                {

                    totalpomora += Convert.ToDecimal(dgvpmora[10, i].Value);
                    this.lbltotalpomora.Text = Math.Round(totalpomora, 2).ToString("N2");
                }

                dgvpmora.Columns[0].HeaderText = "FECHA PAGO".ToString();
                dgvpmora.Columns[1].HeaderText = "PAGARE".ToString();
                dgvpmora.Columns[2].HeaderText = "VALE".ToString();
                dgvpmora.Columns[3].HeaderText = "MONTO VALE".ToString();
                dgvpmora.Columns[4].HeaderText = "ADEUDO".ToString();
                dgvpmora.Columns[5].HeaderText = "SUCURSAL".ToString();
                dgvpmora.Columns[6].HeaderText = "CLIENTE".ToString();
                dgvpmora.Columns[7].HeaderText = "QUINCENAS".ToString();
                dgvpmora.Columns[8].HeaderText = "NUM. PAGOS".ToString();
                dgvpmora.Columns[9].HeaderText = "TIPO".ToString();
                dgvpmora.Columns[10].HeaderText = "PAGO MINIMO".ToString();

                #endregion

                /*<------------PRESTAMOS PERSONALES EN MORA----------------------------------------------------------------------->*/

                #region - PRESTAMOS PERSONALES EN MORA -
                SqlCommand cmdppmora = new SqlCommand("SELECT pp.fechapago, p.numpagare, " +
                    "ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, " +
                    "pp.montoprestamo, ROUND(dbo.f_Saldo_NumPago(pp.numpago, p.idpagare), 2, 0), s.razonsocial, " +
                    "ISNULL(RTRIM(nombre1) + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + " +
                    "RTRIM(appaterno) + ' ' + ISNULL(RTRIM(APMATERNO), ''), '') As nombcomp, " +
                    "pp.numquincenas, pp.numpago, p.status, ROUND(pp.pago, 2, 0)  " +
                    "FROM  pagaresperiodos pp, clientes c, pagares p, vales v, sucursales s " +
                    "WHERE pp.idrecibo IS NULL " +
                    "AND pp.fechapago < '" + ano + "-" + mes + "-" + dia + "' " +
                    "AND p.status IN('P', 'D') " +
                    "AND p.iddistribuidor = (SELECT idcliente FROM clientes WHERE numdistribuidor = '" + ident2 + "') " +
                    "AND p.idpagare = pp.idpagare " +
                    "AND c.idcliente = p.idcliente " +
                    "AND c.idcliente = v.idcliente " +
                    "AND v.idpagare = pp.idpagare " +
                    "AND p.idsucursal = s.idsucursal " +
                    "AND p.tipopagare IS NULL " +
                    "UNION " +
                    "SELECT pp.fechapago, p.numpagare, " +
                    "ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, pp.montoprestamo, " +
                    "ROUND(dbo.f_Saldo_NumPago(pp.numpago, p.idpagare), 2, 0), s.razonsocial, " +
                    "ISNULL(RTRIM(nombre1) + ' ' + " +
                    "ISNULL(RTRIM(nombre2), '') + ' ' + " +
                    "RTRIM(appaterno) + ' ' + " +
                    "ISNULL(RTRIM(APMATERNO), ''), '') As nombcomp, " +
                    "pp.numquincenas, pp.numpago, p.status, ROUND(pp.pago, 2, 0) " +
                    "FROM  pagaresperiodos pp, clientes c, pagares p, valesvirtuales v, sucursales s " +
                    "WHERE pp.idrecibo IS NULL " +
                    "AND pp.fechapago < '" + ano + "-" + mes + "-" + dia + "' " +
                    "AND p.status IN('P', 'D') " +
                    "AND p.iddistribuidor = (SELECT idcliente FROM clientes WHERE numdistribuidor = '" + ident2 + "') " +
                    "AND p.idpagare = pp.idpagare " +
                    "AND c.idcliente = p.idcliente " +
                    "AND c.idcliente = v.iddist " +
                    "AND v.idpagare = pp.idpagare " +
                    "AND p.idsucursal = s.idsucursal", cn);

                SqlDataAdapter dappmora = new SqlDataAdapter(cmdppmora);
                DataTable dtppmora = new DataTable();

                dappmora.Fill(dtppmora);
                dgvppmora.DataSource = dtppmora;

                for (int i = 0; i < dgvppmora.Rows.Count - 1; i++)
                {
                    dgvppmora[9, i].Value = "MORA";
                    dgvppmora[9, i].ReadOnly = true;

                }


                decimal totalppmora = 0;
                lbltotalppmora.Text = "0";
                for (int i = 0; i < dgvppmora.Rows.Count - 1; i++)
                {
                    totalppmora += Convert.ToDecimal(dgvppmora[10, i].Value);
                    this.lbltotalppmora.Text = Math.Round(totalppmora, 2).ToString("N2");
                }

                dgvppmora.Columns[0].HeaderText = "FECHA PAGO".ToString();
                dgvppmora.Columns[1].HeaderText = "PAGARE".ToString();
                dgvppmora.Columns[2].HeaderText = "VALE".ToString();
                dgvppmora.Columns[3].HeaderText = "MONTO VALE".ToString();
                dgvppmora.Columns[4].HeaderText = "ADEUDO".ToString();
                dgvppmora.Columns[5].HeaderText = "SUCURSAL".ToString();
                dgvppmora.Columns[6].HeaderText = "CLIENTE".ToString();
                dgvppmora.Columns[7].HeaderText = "QUINCENAS".ToString();
                dgvppmora.Columns[8].HeaderText = "NUM. PAGOS".ToString();
                dgvppmora.Columns[9].HeaderText = "TIPO".ToString();
                dgvppmora.Columns[10].HeaderText = "PAGO MINIMO".ToString();

            #endregion

            /*<--------------COMISIONES-------------------------------------------------------------------------------------------------------------------------------------------------------->*/




            #region-COMISIONES

            lDataAccess.SQL = "SELECT diaini, comision, diafin, orden FROM comisiones WHERE orden < 6 ORDER BY orden";

            dgvfechas.DataSource = lDataAccess.Llena_Tabla();

            DateTime fecha = new DateTime(Convert.ToInt32(ano), Convert.ToInt32(mes), dia);

            fecha = fecha.AddDays(-1);
   
            string fechass = "";
            int diaini = 0, diafin = 0, orden = 0, counter = 1; ;
            decimal comision = 0,otorgados = 0, compor = 0, clientes = 0;

            lDataAccess.SQL = String.Format("SELECT COUNT(fecha) fechas FROM diasfestivos WHERE fecha = '{0}'", DateFormat(fecha));
            lDataAccess.Buscar_Primero();


            if (fecha.DayOfWeek == DayOfWeek.Sunday || Convert.ToInt32(lDataAccess.Renglon["fechas"]) >= 1)
            {
                fecha = fecha.AddDays(-1);

                lDataAccess.SQL = String.Format("SELECT COUNT(fecha) fechas FROM diasfestivos WHERE fecha = '{0}'", DateFormat(fecha));
                lDataAccess.Buscar_Primero();
                if (fecha.DayOfWeek == DayOfWeek.Sunday || Convert.ToInt32(lDataAccess.Renglon["fechas"]) >= 1)
                {
                    fecha = fecha.AddDays(-1);

                }

            }
            //int prueba = 0;

            new DateTime(Convert.ToInt32(ano), Convert.ToInt32(mes), dia);
            for (int i = 0; i < dgvfechas.Rows.Count - 1; i++)
            {
                diaini = Convert.ToInt32(dgvfechas[0, i].Value);

                diafin = Convert.ToInt32(dgvfechas[2, i].Value);


                if (Chckcomespe.Checked && i == 0)
                {
                    comision = Convert.ToDecimal(txtporcentaje.Text);
                }
                else
                {
                    comision = Convert.ToDecimal(dgvfechas[1, i].Value);
                }

               

                orden = Convert.ToInt32(dgvfechas[3, i].Value);

                for (int j = diaini; j <= diafin; j++)
                {
                    for (int k = 0; k <= counter; k++)
                    {
                        lDataAccess.SQL = String.Format("SELECT COUNT(fecha) fecha FROM diasfestivos WHERE fecha = '{0}'", DateFormat(fecha.AddDays(counter)));
                        lDataAccess.Buscar_Primero();
                        if (lDataAccess.Renglon != null && Convert.ToInt32(lDataAccess.Renglon["fecha"]) >= 1)
                        {
                            counter++;
                        }
                        else
                        {
                            break;
                        }
                    }


                    for (int h = 0; h <= counter; h++)
                    {
                        lDataAccess.SQL = String.Format("SELECT COUNT(fecha) fechas FROM diasfestivos WHERE fecha = '{0}'", DateFormat(fecha));
                        lDataAccess.Buscar_Primero();
                        //if(prueba == 0)
                        //{
                        //    if (j == -1)
                        //    {
                        //        fecha = fecha.AddDays(-1);
                        //        prueba++;
                        //    }
                        //}
                     

                        if (fecha.DayOfWeek == DayOfWeek.Sunday || Convert.ToInt32(lDataAccess.Renglon["fechas"]) >= 1)
                        {
                          
                         
                                fecha = fecha.AddDays(1);

                        }
                    }


                    fechass += fecha.ToString("dd MMMM") + ", ";


                   
                        fecha = fecha.AddDays(1);

                }
                compor = comision / Convert.ToDecimal(100);
                otorgados = totalpotorgados * compor;
                clientes = totalpotorgados - otorgados;
                dgvcomisiones2.Rows.Add(fechass, comision.ToString(), Math.Round(otorgados,2), Math.Round(clientes, 2), Math.Round(totalppersonales,2), Math.Round((clientes + totalppersonales), 2));
                fechass = "";

                if (i == dgvfechas.Rows.Count - 2)
                {

                    lDataAccess.SQL = "SELECT diaini, comision, diafin, orden FROM comisiones ORDER BY orden";
                    lDataAccess.Buscar_Ultimo();
                    decimal comisonMORA =( Convert.ToDecimal(lDataAccess.Renglon["comision"]) / Convert.ToDecimal(100));
                    otorgados = totalpotorgados * comisonMORA;
                    clientes = totalpotorgados + otorgados;


                    dgvcomisiones2.Rows.Add(fecha.ToString("dd MMMM") + " en adelante", "+0.10", Math.Round(otorgados, 2), Math.Round(clientes, 2), Math.Round(totalppersonales, 2), Math.Round((clientes + totalppersonales), 2));
                }


            }
            #endregion




            dgvpenalizacion.Rows.Clear();

            decimal penalizacion = (Convert.ToDecimal(totalpomora) + Convert.ToDecimal(totalppmora)) * Convert.ToDecimal(.10);
            decimal clientepena = Convert.ToDecimal(totalpomora) + penalizacion;
            decimal totalpena = clientepena + Convert.ToDecimal(totalppmora);

            DateTime diapena = DateTime.Parse(dia + "-" + mes + "-" + ano);
            string diapena2 = diapena.ToString("dd MMMM");
            dgvpenalizacion.Rows.Insert(0, diapena2, "MORA", "10.00", penalizacion, Convert.ToDouble(clientepena), Convert.ToDouble(totalppmora), Math.Round(totalpena));


            decimal totalgeneral = Convert.ToDecimal(lbltotalpotorgados.Text) + Convert.ToDecimal(lbltotalppersonales.Text) + Convert.ToDecimal(lbltotalpomora.Text) + Convert.ToDecimal(lbltotalppmora.Text);
            lbltotalgeneral.Text = totalgeneral.ToString("N2");
            lblnumrenglones.Text = Convert.ToString(dgvpotorgados.Rows.Count - 1 + dgvppersonales.Rows.Count - 1);

            //}
            //    catch
            //    {
            //        MessageBox.Show("Ocurrio un error, revise que el dia seleccionado concuerde con el mes");
            //    }
        }

        private void Chckcomespe_CheckedChanged(object sender, EventArgs e)
        {
            if (Chckcomespe.Checked)
            {
                button3.Enabled = true;
                txtporcentaje.Enabled = true;
            }
            else
            {
                button3.Enabled = false;
                txtporcentaje.Enabled = false;
            }
           
        }
    }
}
