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
    public partial class InteresCapRest2 : Common
    {
        public InteresCapRest2()
        {
            InitializeComponent();
        }

        private void InteresCapRest2_Load(object sender, EventArgs e)
        {
            
                todos();
            
          

        }

        private void SimpleButton2_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();

            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                DatosInteresCapital2 datosInteresCapital2 = new DatosInteresCapital2();

                datosInteresCapital2.nombre = (string)dataGridView1[0, i].Value;
                datosInteresCapital2.apagar = (decimal)Convert.ToDecimal(dataGridView1[2, i].Value);
                datosInteresCapital2.interes = (decimal)Convert.ToDecimal(dataGridView1[6, i].Value);
                datosInteresCapital2.capital = (decimal)Convert.ToDecimal(dataGridView1[3, i].Value);
                datosInteresCapital2.prestado = (decimal)Convert.ToDecimal(dataGridView1[1, i].Value);
                datosInteresCapital2.totalapagar = (decimal)Convert.ToDecimal(lbltotalmonto.Text);
                datosInteresCapital2.totalcapital = (decimal)Convert.ToDecimal(lblbtotalcapital.Text);
                datosInteresCapital2.totalinteres = (decimal)Convert.ToDecimal(lbltotalinteres.Text);
                datosInteresCapital2.totalprestado = (decimal)Convert.ToDecimal(lblprestado.Text);
                datosInteresCapital2.hoy = (DateTime)DateTime.Now;
                datosInteresCapital2.capitaltotal = (decimal)Convert.ToDecimal(dataGridView1[1, i].Value);
                datosInteresCapital2.capitalrest = (decimal)Convert.ToDecimal(dataGridView1[4, i].Value);
                datosInteresCapital2.interestotal = (decimal)Convert.ToDecimal(dataGridView1[5, i].Value);
                datosInteresCapital2.interesrest = (decimal)Convert.ToDecimal(dataGridView1[8, i].Value);
                datosInteresCapital2.comision = (decimal)Convert.ToDecimal(dataGridView1[7, i].Value);


              




                form11.DatosCapitalInteres.Add(datosInteresCapital2);
            }
            form11.Show();
        }

        private void Rdbmorosas_CheckedChanged(object sender, EventArgs e)
        {

            if (rdbactivos.Checked == true)
                activos();

            if (rdbmorosas.Checked == true)
                morosos();

            if (rdbtodos.Checked == true)
                todos();
            
        }

        

        public void todos()
        {

            lDataAccess.SQL = "SELECT ISNULL(idcliente, 0) FROM clientes WHERE tipocliente = 'D'";
            dataGridView2.DataSource = lDataAccess.Llena_Tabla();

            dataGridView1.Rows.Clear();

            for (int i = 0; i < dataGridView2.Rows.Count - 1; i++)
            {
                decimal capital = 0, apagar = 0, interes = 0, prestado = 0, capitaltotal = 0, interestotal = 0, interes2 = 0, comision = 0;
                int iddist = Convert.ToInt32(dataGridView2[0, i].Value);

                lDataAccess.SQL = String.Format("SELECT CONVERT(varchar(1000), numdistribuidor) + ' - ' +  RTRIM(ISNULL(nombre1, '')) + ' ' + RTRIM(ISNULL(nombre2, '')) + ' ' + RTRIM(ISNULL(appaterno, '')) + ' ' + RTRIM(ISNULL(apmaterno, '')) AS nombre FROM clientes WHERE idcliente = {0}", iddist);
                lDataAccess.Buscar_Primero();
                string nombre = lDataAccess.Renglon["nombre"].ToString();
                dataGridView3.DataSource = null;
                lDataAccess.SQL = String.Format("SELECT idpagare, status FROM pagares WHERE iddistribuidor = {0} AND status IN('D', 'P')  ", iddist);
                dataGridView3.DataSource = lDataAccess.Llena_Tabla();

                for (int j = 0; j < dataGridView3.Rows.Count - 1; j++)
                {
                    int idpagare = Convert.ToInt32(dataGridView3[0, j].Value);

                    lDataAccess.SQL = String.Format("SELECT montoprestamototal montoprestamototal FROM pagaresperiodos WHERE idpagare = {0}", idpagare);
                    lDataAccess.Buscar_Primero();

                    apagar += Convert.ToDecimal(lDataAccess.Renglon["montoprestamototal"]);
                   

                    lDataAccess.SQL = String.Format("SELECT SUM(cantidad) - SUM(cantidaddesc) capital FROM pagospagare WHERE idpagare = {0} AND concepto = 'CAPITAL'", idpagare);
                    lDataAccess.Buscar_Primero();

                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["capital"] is DBNull)
                    {
                        capital += 0;
                    }
                    else
                    {
                        capital += Convert.ToDecimal(lDataAccess.Renglon["capital"]);
                    }
                  

                    

                    lDataAccess.SQL = String.Format("SELECT SUM(cantidad) - SUM(cantidaddesc) interes FROM pagospagare WHERE idpagare = {0} AND concepto = 'INTERES'", idpagare);
                    lDataAccess.Buscar_Primero();
                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["interes"] is DBNull)
                    {
                        interes += 0;
                    }
                    else
                    {
                        interes += Convert.ToDecimal(lDataAccess.Renglon["interes"]);
                    }
                    
                    

                    lDataAccess.SQL = String.Format("SELECT montoprestamo montoprestamo FROM pagaresperiodos WHERE idpagare = {0}", idpagare);
                    lDataAccess.Buscar_Primero();
                    prestado += Convert.ToDecimal(lDataAccess.Renglon["montoprestamo"]);

                    lDataAccess.SQL = String.Format("SELECT SUM(cantidad) - SUM(cantidaddesc) comision FROM pagospagare WHERE idpagare = {0} AND concepto = 'COMISION'", idpagare);
                    lDataAccess.Buscar_Primero();
                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["comision"] is DBNull)
                    {
                        comision += 0;
                    }
                    else
                    {
                        comision += Convert.ToDecimal(lDataAccess.Renglon["comision"]);
                    }
               

                }

                capitaltotal = prestado - capital;
                interestotal = apagar - prestado;
                interes2 = interestotal - interes - comision;

                dataGridView1.Rows.Add(nombre, prestado, apagar, capital, capitaltotal, interestotal, interes, comision,interes2);



            }

            decimal total1 = 0, total2 = 0, total3 = 0, total4 = 0;
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                total1 += Convert.ToDecimal(dataGridView1[1, i].Value);
                total2 += Convert.ToDecimal(dataGridView1[2, i].Value);
                total3 += Convert.ToDecimal(dataGridView1[3, i].Value);
                total4 += Convert.ToDecimal(dataGridView1[4, i].Value);
            }

            lblbtotalcapital.Text = total1.ToString("N");
            lblprestado.Text = total2.ToString("N");
            lbltotalinteres.Text = total3.ToString("N");
            lbltotalmonto.Text = total4.ToString("N");
        }
        public void morosos()
        {


            lDataAccess.SQL = "SELECT ISNULL(idcliente, 0) FROM clientes WHERE tipocliente = 'D' AND status = 'N'";
            dataGridView2.DataSource = lDataAccess.Llena_Tabla();

            dataGridView1.Rows.Clear();

            for (int i = 0; i < dataGridView2.Rows.Count - 1; i++)
            {
                decimal capital = 0, apagar = 0, interes = 0, prestado = 0, capitaltotal, interestotal, interes2, comision = 0;
                int iddist = Convert.ToInt32(dataGridView2[0, i].Value);

                lDataAccess.SQL = String.Format("SELECT RTRIM(ISNULL(nombre1, '')) + ' ' + RTRIM(ISNULL(nombre2, '')) + ' ' + RTRIM(ISNULL(appaterno, '')) + ' ' + RTRIM(ISNULL(apmaterno, '')) AS nombre FROM clientes WHERE idcliente = {0}", iddist);
                lDataAccess.Buscar_Primero();
                string nombre = lDataAccess.Renglon["nombre"].ToString();
                dataGridView3.DataSource = null;
                lDataAccess.SQL = String.Format("SELECT idpagare, status FROM pagares WHERE iddistribuidor = {0} AND status IN('D', 'P')  ", iddist);
                dataGridView3.DataSource = lDataAccess.Llena_Tabla();

                for (int j = 0; j < dataGridView3.Rows.Count - 1; j++)
                {
                    int idpagare = Convert.ToInt32(dataGridView3[0, j].Value);

                    lDataAccess.SQL = String.Format("SELECT montoprestamototal montoprestamototal FROM pagaresperiodos WHERE idpagare = {0}", idpagare);
                    lDataAccess.Buscar_Primero();

                    apagar += Convert.ToDecimal(lDataAccess.Renglon["montoprestamototal"]);




                    lDataAccess.SQL = String.Format("SELECT SUM(cantidad) - SUM(cantidaddesc) capital FROM pagospagare WHERE idpagare = {0} AND concepto = 'CAPITAL'", idpagare);
                    lDataAccess.Buscar_Primero();

                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["capital"] is DBNull)
                    {
                        capital += 0;
                    }
                    else
                    {
                        capital += Convert.ToDecimal(lDataAccess.Renglon["capital"]);
                    }

                    lDataAccess.SQL = String.Format("SELECT SUM(cantidad) - SUM(cantidaddesc) interes FROM pagospagare WHERE idpagare = {0} AND concepto = 'INTERES'", idpagare);
                    lDataAccess.Buscar_Primero();
                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["interes"] is DBNull)
                    {
                        interes += 0;
                    }
                    else
                    {
                        interes += Convert.ToDecimal(lDataAccess.Renglon["interes"]);
                    }
                    lDataAccess.SQL = String.Format("SELECT montoprestamo montoprestamo FROM pagaresperiodos WHERE idpagare = {0}", idpagare);
                    lDataAccess.Buscar_Primero();
                    prestado += Convert.ToDecimal(lDataAccess.Renglon["montoprestamo"]);

                    lDataAccess.SQL = String.Format("SELECT SUM(cantidad) - SUM(cantidaddesc) comision FROM pagospagare WHERE idpagare = {0} AND concepto = 'COMISION'", idpagare);
                    lDataAccess.Buscar_Primero();
                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["comision"] is DBNull)
                    {
                        comision += 0;
                    }
                    else
                    {
                        comision += Convert.ToDecimal(lDataAccess.Renglon["comision"]);
                    }

                }

                capitaltotal = prestado - capital;
                interestotal = apagar - prestado;
                interes2 = interestotal - interes - comision;

                dataGridView1.Rows.Add(nombre, prestado, apagar, capital, capitaltotal, interestotal, interes, comision, interes2);

            }

            decimal total1 = 0, total2 = 0, total3 = 0, total4 = 0;
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                total1 += Convert.ToDecimal(dataGridView1[1, i].Value);
                total2 += Convert.ToDecimal(dataGridView1[2, i].Value);
                total3 += Convert.ToDecimal(dataGridView1[3, i].Value);
                total4 += Convert.ToDecimal(dataGridView1[4, i].Value);
            }

            lblbtotalcapital.Text = total1.ToString("N");
            lblprestado.Text = total2.ToString("N");
            lbltotalinteres.Text = total3.ToString("N");
            lbltotalmonto.Text = total4.ToString("N");
        }
        public void activos()
        {


            lDataAccess.SQL = "SELECT ISNULL(idcliente, 0) FROM clientes WHERE tipocliente = 'D' AND status = 'S'";
            dataGridView2.DataSource = lDataAccess.Llena_Tabla();

            dataGridView1.Rows.Clear();

            for (int i = 0; i < dataGridView2.Rows.Count - 1; i++)
            {
                decimal capital = 0, apagar = 0, interes = 0, prestado = 0, capitaltotal, interestotal, interes2, comision=0;
                int iddist = Convert.ToInt32(dataGridView2[0, i].Value);

                lDataAccess.SQL = String.Format("SELECT RTRIM(ISNULL(nombre1, '')) + ' ' + RTRIM(ISNULL(nombre2, '')) + ' ' + RTRIM(ISNULL(appaterno, '')) + ' ' + RTRIM(ISNULL(apmaterno, '')) AS nombre FROM clientes WHERE idcliente = {0}", iddist);
                lDataAccess.Buscar_Primero();
                string nombre = lDataAccess.Renglon["nombre"].ToString();
                dataGridView3.DataSource = null;
                lDataAccess.SQL = String.Format("SELECT idpagare, status FROM pagares WHERE iddistribuidor = {0} AND status IN('D', 'P')  ", iddist);
                dataGridView3.DataSource = lDataAccess.Llena_Tabla();

                for (int j = 0; j < dataGridView3.Rows.Count - 1; j++)
                {
                    int idpagare = Convert.ToInt32(dataGridView3[0, j].Value);

                    lDataAccess.SQL = String.Format("SELECT montoprestamototal montoprestamototal FROM pagaresperiodos WHERE idpagare = {0}", idpagare);
                    lDataAccess.Buscar_Primero();

                    apagar += Convert.ToDecimal(lDataAccess.Renglon["montoprestamototal"]);



                    lDataAccess.SQL = String.Format("SELECT SUM(cantidad) - SUM(cantidaddesc) capital FROM pagospagare WHERE idpagare = {0} AND concepto = 'CAPITAL'", idpagare);
                    lDataAccess.Buscar_Primero();

                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["capital"] is DBNull)
                    {
                        capital += 0;
                    }
                    else
                    {
                        capital += Convert.ToDecimal(lDataAccess.Renglon["capital"]);
                    }

                    lDataAccess.SQL = String.Format("SELECT SUM(cantidad) - SUM(cantidaddesc) interes FROM pagospagare WHERE idpagare = {0} AND concepto = 'INTERES'", idpagare);
                    lDataAccess.Buscar_Primero();
                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["interes"] is DBNull)
                    {
                        interes += 0;
                    }
                    else
                    {
                        interes += Convert.ToDecimal(lDataAccess.Renglon["interes"]);
                    }

                    lDataAccess.SQL = String.Format("SELECT montoprestamo montoprestamo FROM pagaresperiodos WHERE idpagare = {0}", idpagare);
                    lDataAccess.Buscar_Primero();
                    prestado += Convert.ToDecimal(lDataAccess.Renglon["montoprestamo"]);

                    lDataAccess.SQL = String.Format("SELECT SUM(cantidad) - SUM(cantidaddesc) comision FROM pagospagare WHERE idpagare = {0} AND concepto = 'COMISION' GROUP BY cantidaddesc", idpagare);
                    lDataAccess.Buscar_Primero();
                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["comision"] is DBNull)
                    {
                        comision += 0;
                    }
                    else
                    {
                        comision += Convert.ToDecimal(lDataAccess.Renglon["comision"]);
                    }

                }

                capitaltotal = prestado - capital;
                interestotal = apagar - prestado;
                interes2 = interestotal - interes - comision;

                dataGridView1.Rows.Add(nombre, prestado, apagar, capital, capitaltotal, interestotal, interes, comision, interes2);


            }

            decimal total1 = 0, total2 = 0, total3 = 0, total4 = 0;
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                total1 += Convert.ToDecimal(dataGridView1[1, i].Value);
                total2 += Convert.ToDecimal(dataGridView1[2, i].Value);
                total3 += Convert.ToDecimal(dataGridView1[3, i].Value);
                total4 += Convert.ToDecimal(dataGridView1[4, i].Value);
            }

            lblbtotalcapital.Text = total1.ToString("N");
            lblprestado.Text = total2.ToString("N");
            lbltotalinteres.Text = total3.ToString("N");
            lbltotalmonto.Text = total4.ToString("N");
        }

        private void Rdbtodos_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbactivos.Checked == true)
                activos();

            if (rdbmorosas.Checked == true)
                morosos();

            if (rdbtodos.Checked == true)
                todos();
        }

        private void Rdbactivos_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbactivos.Checked == true)
                activos();

            if (rdbmorosas.Checked == true)
                morosos();

            if (rdbtodos.Checked == true)
                todos();
        }
    }
}
