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
    public partial class LiberarListadosApp : Common
    {
        public LiberarListadosApp()
        {
            InitializeComponent();
        }

        private void LiberarListadosApp_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT CONVERT(varchar(1000), c.numdistribuidor) + ' - ' + ISNULL(RTRIM(c.nombre1), '') + ' ' + ISNULL(RTRIM(c.nombre2), '') + ' ' + ISNULL(RTRIM(c.appaterno), '') + ' ' + ISNULL(RTRIM(c.apmaterno), '') nombrecompleto, lb.fechalistado ultimolistado FROM clientes c, liberarlistados lb WHERE c.status = 'S' AND c.tipocliente = 'D' AND c.numdistribuidor > 1 AND lb.idcliente = c.idcliente ";

            dgvlistados.DataSource = lDataAccess.Llena_Tabla();

            dgvlistados.Columns[1].HeaderText = "Distribuidor".ToString();
            dgvlistados.Columns[2].HeaderText = "Ultima fecha liberada".ToString();

            dgvlistados.Columns[1].Width = 300;

           

            cmbdia.SelectedIndex = 0;
            cmbmes.SelectedIndex = Convert.ToInt32(DateTime.Now.Month - 1);
            cmbano.SelectedText = Convert.ToString(DateTime.Now.Year);

            cmbdia2.SelectedIndex = 0;
            cmbmes2.SelectedIndex = Convert.ToInt32(DateTime.Now.Month - 1);
            cmbano2.SelectedText = Convert.ToString(DateTime.Now.Year);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {


            string mes = "";

            string ano = cmbano2.Text;


           
            if (cmbmes2.SelectedIndex == 0)
            {
                mes = "01";
            }
            if (cmbmes2.SelectedIndex == 1)
            {
                mes = "02";
            }
            if (cmbmes2.SelectedIndex == 2)
            {
                mes = "03";
            }
            if (cmbmes2.SelectedIndex == 3)
            {
                mes = "04";
            }
            if (cmbmes2.SelectedIndex == 4)
            {
                mes = "05";
            }
            if (cmbmes2.SelectedIndex == 5)
            {
                mes = "06";
            }
            if (cmbmes2.SelectedIndex == 6)
            {
                mes = "07";
            }
            if (cmbmes2.SelectedIndex == 7)
            {
                mes = "08";
            }
            if (cmbmes2.SelectedIndex == 8)
            {
                mes = "09";
            }
            if (cmbmes2.SelectedIndex == 9)
            {
                mes = "10";
            }
            if (cmbmes2.SelectedIndex == 10)
            {
                mes = "11";
            }
            if (cmbmes2.SelectedIndex == 11)
            {
                mes = "12";
            }
            DateTime oPrimerDiaDelMes, oUltimoDiaDelMes;
            int dia = 0;
            if (cmbdia2.SelectedIndex == 1)
            {
                oPrimerDiaDelMes = new DateTime(Convert.ToInt32(cmbano2.Text), Convert.ToInt32(mes), 1);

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
          

            DateTime fecha = new DateTime(Convert.ToInt32(ano), Convert.ToInt32(mes), dia);


            for (int i = 0; i < dgvlistados.Rows.Count - 1; i++)
            {
                bool seleccionados = dgvlistados.Rows.OfType<DataGridViewRow>().
                       Any(x => Convert.ToBoolean(x.Cells[0].Value) == true);


                string numdist = dgvlistados.Rows[i].Cells[1].Value.ToString();
                string[] idsep;
                idsep = numdist.Split(' ');
                int iddist = Convert.ToInt32(idsep[0]);

                lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE numdistribuidor = {0}", iddist);
                lDataAccess.Buscar_Primero();
                int idcliente = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

                

                if (Convert.ToBoolean(dgvlistados.Rows[i].Cells[0].Value) == true)
                {
                    //MessageBox.Show("Filas seleccionadas es: " + idcliente);

                    lDataAccess.SQL = String.Format("UPDATE liberarlistados SET fechalistado = '{0}' WHERE idcliente = {1}", DateFormat(fecha), idcliente);

                    lDataAccess.Ejecutar();

                }

                
            }

                MessageBox.Show("Listados liberados.");


            lDataAccess.SQL = "SELECT CONVERT(varchar(1000), c.numdistribuidor) + ' - ' + ISNULL(RTRIM(c.nombre1), '') + ' ' + ISNULL(RTRIM(c.nombre2), '') + ' ' + ISNULL(RTRIM(c.appaterno), '') + ' ' + ISNULL(RTRIM(c.apmaterno), '') nombrecompleto, lb.fechalistado ultimolistado FROM clientes c, liberarlistados lb WHERE c.status = 'S' AND c.tipocliente = 'D' AND c.numdistribuidor > 1 AND lb.idcliente = c.idcliente ";

            dgvlistados.DataSource = lDataAccess.Llena_Tabla();

            dgvlistados.Columns[1].HeaderText = "Distribuidor".ToString();
            dgvlistados.Columns[2].HeaderText = "Ultima fecha liberada".ToString();

            dgvlistados.Columns[1].Width = 300;

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbdia_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void cmbdia_Leave(object sender, EventArgs e)
        {
            dgvdias.Rows.Clear();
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

            #region-COMISIONES

            lDataAccess.SQL = "SELECT diaini, comision, diafin, orden FROM comisiones WHERE orden < 6 ORDER BY orden";

            dgvfechas.DataSource = lDataAccess.Llena_Tabla();

            DateTime fecha = new DateTime(Convert.ToInt32(ano), Convert.ToInt32(mes), dia);

            fecha = fecha.AddDays(-1);

            string fechass = "";
            int diaini = 0, diafin = 0, orden = 0, counter = 1; ;
            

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
            int prueba = 0;

            new DateTime(Convert.ToInt32(ano), Convert.ToInt32(mes), dia);
            for (int i = 0; i < dgvfechas.Rows.Count - 1; i++)
            {
                diaini = Convert.ToInt32(dgvfechas[0, i].Value);

                diafin = Convert.ToInt32(dgvfechas[2, i].Value);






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
                        if (prueba == 0)
                        {
                            if (j == -1)
                            {
                                fecha = fecha.AddDays(-1);
                                prueba++;
                            }
                        }


                        if (fecha.DayOfWeek == DayOfWeek.Sunday || Convert.ToInt32(lDataAccess.Renglon["fechas"]) >= 1)
                        {


                            fecha = fecha.AddDays(1);

                        }
                    }


                    fechass += fecha.ToString("dd MMMM") + ", ";


                    fecha = fecha.AddDays(1);

                }

                dgvdias.Rows.Add(fechass);
                fechass = "";
              
                if (i == dgvfechas.Rows.Count - 2)
                {

                    lDataAccess.SQL = "SELECT diaini, comision, diafin, orden FROM comisiones ORDER BY orden";
                    lDataAccess.Buscar_Ultimo();

                    

                    dgvdias.Rows.Add(fecha.ToString("dd MMMM"));
                }


            }
            #endregion
        }

        private void btnfechas_Click(object sender, EventArgs e)
        {

            lDataAccess.SQL = "TRUNCATE TABLE diascomision";

            lDataAccess.Ejecutar();

            for (int i = 0; i < dgvdias.Rows.Count - 1; i++)
            {
                lDataAccess.SQL = String.Format("INSERT INTO diascomision(dias) VALUES('{0}')", dgvdias[0, i].Value);
                lDataAccess.Ejecutar();
            }

            MessageBox.Show("Dias modificados exitosamente!");
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvlistados.Rows.Count - 1; i++)
            {
               

                if(Convert.ToBoolean(dgvlistados.Rows[i].Cells[0].Value) == true)
                {
                    dgvlistados.Rows[i].Cells[0].Value = false;
                }
                else
                {
                    dgvlistados.Rows[i].Cells[0].Value = true;
                }
            }
        }
    }
}
