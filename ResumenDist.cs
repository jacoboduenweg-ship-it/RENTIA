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
    public partial class ResumenDist : Common
    {
       int id;
        int dist;
        public ResumenDist()
        {
            InitializeComponent();
        }

        private void ResumenDist_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT CONVERT(varchar(1000), numdistribuidor) + ' - ' + ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') nombrecompleto FROM clientes WHERE tipocliente = 'D'";
            comboBox1.ValueMember = "nombrecompleto";
            comboBox1.DataSource = lDataAccess.Llena_Tabla();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            dgvrecibos.Rows.Clear();


            string idcliente = comboBox1.Text;
            string[] idsep;
            idsep = idcliente.Split(' ');
            int iddist = Convert.ToInt32(idsep[0]);
            dist = iddist;
            lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE numdistribuidor = {0}", iddist);

            lDataAccess.Buscar_Primero();
            id = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

            lDataAccess.SQL = String.Format("SELECT(SELECT COUNT(folio) FROM vales WHERE idcliente = {0}) VALES, SUM(pd.prestamo) PRESTAMO, COUNT(v.folio) PAGARES, SUM(p.prestamo) MONTO FROM vales v, pagaresdetalle pd, pagares p WHERE v.idcliente = {0} AND v.idpagare = pd.idpagare AND v.idpagare = p.idpagare AND p.tipopagare IS NULL UNION SELECT(SELECT COUNT(folio) FROM valesvirtuales WHERE iddist = {0}) VALES, SUM(pd.prestamo) PRESTAMO, COUNT(v.folio) PAGARES, SUM(p.prestamo) MONTO FROM valesvirtuales v, pagaresdetalle pd, pagares p WHERE v.iddist = {0} AND v.idpagare = pd.idpagare AND v.idpagare = p.idpagare", id);
            dgvtotalvales.DataSource = lDataAccess.Llena_Tabla();

           
            lDataAccess.SQL = String.Format("SELECT idrecibo FROM recibos WHERE idcliente = {0} AND status <> 'C'", id);
            dgvvacia.DataSource = lDataAccess.Llena_Tabla();

            int numrecibo16 = 0, numrecibo15 = 0, numrecibo12 = 0, numrecibo75 = 0, numrecibo0 = 0, numrecibootras = 0;
            decimal capint16 = 0, capint15 = 0, capint12 = 0, capint75 = 0, capint0 = 0, capintotras = 0;
            decimal comisionpagada16 = 0, comisionpagada15 = 0, comisionpagada12 = 0, comisionpagada75 = 0, comisionpagada0 = 0, comisionpagadaotras = 0;

            for (int i = 0; i < dgvvacia.Rows.Count - 1; i++)
            {
                int idrecibo = Convert.ToInt32(dgvvacia[0, i].Value);

                lDataAccess.SQL = String.Format("SELECT SUM(monto) monto FROM recibosdetalle WHERE idrecibo = {0} AND concepto = 'CAPITAL'", idrecibo);
                lDataAccess.Buscar_Primero();
                decimal capital = Convert.ToDecimal(lDataAccess.Renglon["monto"]);

                lDataAccess.SQL = String.Format("SELECT SUM(monto) monto FROM recibosdetalle WHERE idrecibo = {0} AND concepto = 'INTERES'", idrecibo);
                lDataAccess.Buscar_Primero();
                decimal interes = Convert.ToDecimal(lDataAccess.Renglon["monto"]);

                lDataAccess.SQL = String.Format("SELECT SUM(monto) monto FROM recibosdetalle WHERE idrecibo = {0} AND concepto = 'COMISION'", idrecibo);
                lDataAccess.Buscar_Primero();
                decimal comision = 0;
                if (lDataAccess.Renglon == null || lDataAccess.Renglon["monto"] is DBNull) //Vale sin usar o sin asignar
                {
                    comision = 0;
                }
                else
                {
                    comision = Convert.ToDecimal(lDataAccess.Renglon["monto"]);
                }
                    

                decimal porcentaje = (comision * 100) / (comision + capital + interes);

               
                if(porcentaje == 21)
                {
                    numrecibo16++;
                    capint16 += (capital + interes);
                    comisionpagada16 += comision;
                }


                if (porcentaje == 18)
                {
                    numrecibo15++;
                    capint15 += (capital + interes);
                    comisionpagada15 += comision;

                }
                if(porcentaje == 12)
                {
                    numrecibo12++;
                    capint12 += (capital + interes);
                    comisionpagada12 += comision;
                }
                if(porcentaje == Convert.ToDecimal(7.5))
                {
                    numrecibo75++;
                    capint75 += (capital + interes);
                    comisionpagada75 += comision;
                }
                if(porcentaje == 0)
                {
                    numrecibo0++;
                    capint0 += (capital + interes);
                    comisionpagada0 += comision;
                }
                if(porcentaje != 21 && porcentaje != 18 && porcentaje != 12 && porcentaje != Convert.ToDecimal(7.5) && porcentaje != 0)
                {
                    numrecibootras++;
                    capintotras += (capital + interes);
                    comisionpagadaotras += comision;
                }
                        
            }   
            
           
            if(numrecibootras != 0)
            {
                dgvrecibos.Rows.Insert(0, numrecibootras, "Otras", capintotras, comisionpagadaotras, (capintotras + comisionpagadaotras), 0);
            }
            if (numrecibo0 != 0)
            {
                dgvrecibos.Rows.Insert(0, numrecibo0, "0.00%", capint0, comisionpagada0, (capint0 + comisionpagada0), 0);
            }
            if (numrecibo75 != 0)
            {
                dgvrecibos.Rows.Insert(0, numrecibo75, "7.50%", capint75, comisionpagada75, (capint75 + comisionpagada75), 0);
            }
            if (numrecibo12 != 0)
            {
                dgvrecibos.Rows.Insert(0, numrecibo12, "12.00%", capint12, comisionpagada12, (capint12 + comisionpagada12), 0);
            }
            if (numrecibo15 != 0)
            {
                dgvrecibos.Rows.Insert(0, numrecibo15, "18.00%", capint15, comisionpagada15, (capint15 + comisionpagada15), 0);
            }
            if (numrecibo16 != 0)
            {
                dgvrecibos.Rows.Insert(0, numrecibo16, "21.00%", capint16, comisionpagada16, (capint16 + comisionpagada16), 0);
            }



            dgvrecibos.Columns[4].DefaultCellStyle.Format = "c";

            decimal totalrecibos = 0;
            decimal totalmonto = 0, comision2 = 0, porciento = 0;
            for (int i = 0; i < dgvrecibos.Rows.Count - 1; i++)
            {
                totalrecibos += Convert.ToDecimal(dgvrecibos[0, i].Value);
                totalmonto += Convert.ToDecimal(dgvrecibos[2, i].Value);
                comision2 += Convert.ToDecimal(dgvrecibos[3, i].Value);
                
            }

           
            for (int i = 0; i < dgvrecibos.Rows.Count - 1; i++)
            {
                dgvrecibos[5, i].Value = Math.Round((Convert.ToDecimal(dgvrecibos[0, i].Value) / totalrecibos) * 100, 2);
                porciento += Convert.ToDecimal(dgvrecibos[5, i].Value);
            }

           
            lblrecibos.Text = totalrecibos.ToString();
            lblpagado.Text = totalmonto.ToString();
            lblcomision.Text = comision2.ToString();
            lblporciento.Text = porciento.ToString();
           


        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {

            lDataAccess.SQL = String.Format("SELECT fecha, credito FROM clientes WHERE idcliente = {0}", id);
            lDataAccess.Buscar_Primero();
            DateTime fecha =  Convert.ToDateTime(lDataAccess.Renglon["fecha"]);
            decimal limitecredito = Convert.ToDecimal(lDataAccess.Renglon["credito"]);

            lDataAccess.SQL = String.Format("SELECT dbo.f_CreditoDisponible({0}) creditodisp", dist);
            lDataAccess.Buscar_Primero();

            decimal creditodisp = Convert.ToDecimal(lDataAccess.Renglon["creditodisp"]);

            ReporteResumenDist formresumen= new ReporteResumenDist();

            

    

            for (int i = 0; i < dgvrecibos.Rows.Count - 1; i++)
            {

                DatosResumenDist datosResumenDist = new DatosResumenDist();
                datosResumenDist.fechaalta = (DateTime)fecha;
                datosResumenDist.distribuidor = (string)comboBox1.Text;
                datosResumenDist.creditolimit = (decimal)limitecredito;
                datosResumenDist.creditodisp = (decimal)creditodisp;
                datosResumenDist.fecha = (DateTime)DateTime.Now;

                datosResumenDist.totalvales = (int)dgvtotalvales.Rows[i].Cells[0].Value;

                datosResumenDist.montovales = (decimal)Convert.ToDecimal(dgvtotalvales.Rows[i].Cells[1].Value);

                datosResumenDist.pagares = (int)Convert.ToInt32(dgvtotalvales.Rows[i].Cells[2].Value);
                datosResumenDist.montopagares = (decimal)Convert.ToDecimal(dgvtotalvales.Rows[i].Cells[3].Value);

                datosResumenDist.numrecibos = (int)Convert.ToDecimal(dgvrecibos.Rows[i].Cells[0].Value);
                datosResumenDist.comisionporc = (string)dgvrecibos.Rows[i].Cells[1].Value.ToString();
                datosResumenDist.montorecibos = (decimal)Convert.ToDecimal(dgvrecibos.Rows[i].Cells[2].Value);
                datosResumenDist.comision = (decimal)Convert.ToDecimal(dgvrecibos.Rows[i].Cells[3].Value);
                datosResumenDist.porcentaje = (decimal)Convert.ToDecimal(dgvrecibos.Rows[i].Cells[4].Value);
                datosResumenDist.totalrecibos = (string)lblrecibos.Text;
                datosResumenDist.totalmontorecibos = (string)lblpagado.Text;
                datosResumenDist.totalcomision = (string)lblcomision.Text;
                datosResumenDist.totalporcentaje = (string)lblporciento.Text;


                formresumen.datosresumnedist.Add(datosResumenDist);


            }
            
            formresumen.Show();
        }
    }
}
