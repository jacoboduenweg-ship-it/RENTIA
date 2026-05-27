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
    public partial class PRUEBAAAA : Common
    {
        public PRUEBAAAA()
        {
            InitializeComponent();

            

            lDataAccess.SQL = "SELECT diaini, comision, diafin, orden FROM comisiones WHERE orden < 6 ORDER BY orden";

            dgvcomisiones.DataSource = lDataAccess.Llena_Tabla();

        }

        private void Button1_Click(object sender, EventArgs e)
        {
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

            lDataAccess.SQL = String.Format("SELECT fecha FROM diasfestivos WHERE DATEPART(YEAR, fecha) = {0}", Convert.ToInt32(cmbano.Text)) ;

            dgvfestivos.DataSource = lDataAccess.Llena_Tabla();

            int dia = 0;
            if(cmbdias.SelectedIndex == 0)
            {
                dia = 15;
            }
            else
            {
                dia = DateTime.DaysInMonth(2021,Convert.ToInt32(mes));
            }

            
            DateTime fecha =   new DateTime(2021, Convert.ToInt32(mes), dia);

            fecha = fecha.AddDays(-1);
            //DateTime fecha2 = new DateTime(2021, Convert.ToInt32(mes), dia);


            string fechass = "";
            int diaini = 0, diafin = 0, orden = 0, counter = 1; ;
            decimal comision = 0;

            //DateTime fechafestiva = new DateTime();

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


            new DateTime(2021, Convert.ToInt32(mes), dia);
            for (int i = 0; i < dgvcomisiones.Rows.Count - 1; i++)
            {
                diaini = Convert.ToInt32(dgvcomisiones[0, i].Value);

                diafin = Convert.ToInt32(dgvcomisiones[2, i].Value);

                comision = Convert.ToDecimal(dgvcomisiones[1, i].Value);

                orden = Convert.ToInt32(dgvcomisiones[3, i].Value);

              

                for (int j = diaini; j <= diafin; j++)
                {

                      
                 
                  
                        for(int k = 0; k <= counter; k++)
                        {
                        lDataAccess.SQL = String.Format("SELECT COUNT(fecha) fecha FROM diasfestivos WHERE fecha = '{0}'", DateFormat(fecha.AddDays(counter)));
                        lDataAccess.Buscar_Primero();
                        if(lDataAccess.Renglon != null && Convert.ToInt32(lDataAccess.Renglon["fecha"]) >= 1)
                        {
                            counter++;
                        }
                        else
                        {
                            break;
                        }
                        }


                        for(int h = 0; h <= counter; h++)
                        {
                            lDataAccess.SQL = String.Format("SELECT COUNT(fecha) fechas FROM diasfestivos WHERE fecha = '{0}'", DateFormat(fecha));
                            lDataAccess.Buscar_Primero();


                            if (fecha.DayOfWeek == DayOfWeek.Sunday || Convert.ToInt32(lDataAccess.Renglon["fechas"]) >= 1)
                            {
                                fecha = fecha.AddDays(1);
                            }
                        }

                       
                    fechass += fecha.ToString("dd MMMM") + ", ";
                    //MessageBox.Show(fechass);
                    
                    fecha = fecha.AddDays(1);
                   
                }

                dgvdias.Rows.Add(fechass);
                fechass = "";

                if (i == dgvcomisiones.Rows.Count - 2)
                {
                    dgvdias.Rows.Add(fecha.ToString("dd MMMM") + " en adelante");
                }


            }



        }
    }
}
