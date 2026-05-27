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
    public partial class RelacionRecibosDist : Common
    {
       
        public RelacionRecibosDist()
        {
            InitializeComponent();
        }

        private void RelacionRecibosDist_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT CONVERT(varchar(1000), numdistribuidor) + ' - ' + ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') nombrecompleto FROM clientes WHERE tipocliente = 'D'";
            comboBox1.ValueMember = "nombrecompleto";
            comboBox1.DataSource = lDataAccess.Llena_Tabla();
            
       
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
             string idcliente = comboBox1.Text;
            DataTable table = new DataTable();


            table.Columns.Add("FECHA", typeof(DateTime));
            table.Columns.Add("RECIBO", typeof(int));
            table.Columns.Add("SUCURSAL", typeof(string));
            table.Columns.Add("STATUS", typeof(string));
            table.Columns.Add("CAPITAL", typeof(decimal));
            table.Columns.Add("INTERES", typeof(decimal));
            table.Columns.Add("COMISION", typeof(decimal));
            table.Columns.Add("INTMO", typeof(decimal));
            table.Columns.Add("DESCUENTO", typeof(decimal));
            table.Columns.Add("PORCENTAJE", typeof(decimal));
            table.Columns.Add("TOTAL", typeof(decimal));

            
            string[] idsep;
            idsep = idcliente.Split(' ');
            int iddist = Convert.ToInt32(idsep[0]);
           

            lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE numdistribuidor = '{0}'", iddist);
            lDataAccess.Buscar_Primero();
            int distribuidor = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);
            lDataAccess.SQL = String.Format("SELECT r.idrecibo idrecibo, r.numrecibo numrecibo, r.fecha fecha, s.razonsocial sucursal, r.status status FROM recibos r, sucursales s WHERE fecha BETWEEN '{0}' AND '{1}' AND idcliente = {2} AND r.idsucursal = s.idsucursal", DateFormat(fechaini.Value), DateFormat(fechafin.Value), distribuidor);

            dgvrelacion.DataSource = lDataAccess.Llena_Tabla();
            int idrecibo = 0, numrecibo = 0;
           for(int i = 0; i < dgvrelacion.Rows.Count - 1; i++)
            {
                idrecibo = Convert.ToInt32(dgvrelacion[0, i].Value);
                numrecibo = Convert.ToInt32(dgvrelacion[1, i].Value);

                lDataAccess.SQL = String.Format("SELECT ISNULL(SUM(pagooriginal), 0) pago FROM pagospagare WHERE numrecibo = {0} AND concepto = 'CAPITAL'", numrecibo);
                lDataAccess.Buscar_Primero();
                decimal pagooriginal = Convert.ToDecimal(lDataAccess.Renglon["pago"]);

                lDataAccess.SQL = String.Format("SELECT (ISNULL(SUM(monto), 0) - ISNULL(SUM(cantidaddesc), 0)) capital  FROM recibosdetalle WHERE concepto = 'CAPITAL' AND idrecibo = {0}", idrecibo);
                lDataAccess.Buscar_Primero();
                decimal capital1 = Convert.ToDecimal(lDataAccess.Renglon["capital"]);

                lDataAccess.SQL = String.Format("SELECT (ISNULL(SUM(monto), 0) - ISNULL(SUM(cantidaddesc), 0)) interes FROM recibosdetalle WHERE concepto = 'INTERES' AND idrecibo = {0}", idrecibo);
                lDataAccess.Buscar_Primero();
                decimal interes1 = Convert.ToDecimal(lDataAccess.Renglon["interes"]);

                lDataAccess.SQL = String.Format("SELECT (ISNULL(SUM(monto), 0) - ISNULL(SUM(cantidaddesc), 0)) comision FROM recibosdetalle WHERE concepto = 'COMISION' AND idrecibo = {0}", idrecibo);
                lDataAccess.Buscar_Primero();
                decimal comision1 = Convert.ToDecimal(lDataAccess.Renglon["comision"]);

                decimal total = pagooriginal - (capital1 + interes1);
                decimal total1 = total - comision1;

                decimal descuento2 = 0;


                lDataAccess.SQL = String.Format("SELECT SUM(cantidaddesc) descuento FROM recibosdetalle WHERE idrecibo = {0}", idrecibo);
                lDataAccess.Buscar_Primero();

                if (lDataAccess.Renglon == null || lDataAccess.Renglon["descuento"] is DBNull)
                {
                    descuento2 = 0;
                }
                else
                {


                    descuento2 = Convert.ToDecimal(lDataAccess.Renglon["descuento"]);
                }

                try
                {
                    table.Rows.Add(dgvrelacion[2, i].Value, dgvrelacion[1, i].Value, dgvrelacion[3, i].Value, dgvrelacion[4, i].Value, capital1, interes1, comision1, comision1, descuento2, ((comision1 * 100) / (capital1 + interes1 + comision1)), 0);
                }
                catch
                {
                    table.Rows.Add(dgvrelacion[2, i].Value, dgvrelacion[1, i].Value, dgvrelacion[3, i].Value, dgvrelacion[4, i].Value, capital1, interes1, comision1, comision1, descuento2, 0, 0);
                }
                //string intmora = table.Rows[i]["INTMO"].ToString();

                decimal intmor = Convert.ToDecimal(table.Rows[i]["INTMO"]);

                if(intmor == 0)
                {
                    table.Rows[i]["INTMO"] = comision1 * Convert.ToDecimal(.10);
                }
                else
                {
                    table.Rows[i]["INTMO"] = 0;
                }
                
             
                table.Rows[i]["TOTAL"] = Convert.ToDecimal(table.Rows[i]["CAPITAL"]) + Convert.ToDecimal(table.Rows[i]["INTERES"]) + Convert.ToDecimal(table.Rows[i]["COMISION"]) + Convert.ToDecimal(table.Rows[i]["INTMO"]) + Convert.ToDecimal(table.Rows[i]["DESCUENTO"]);


            }
            dgvrelacion.DataSource = table;
            decimal capital = 0;
            decimal interes = 0;
            decimal comision = 0;
            decimal intmora = 0;
            decimal descuento = 0;
            for (int i = 0; i < dgvrelacion.Rows.Count - 1; i++)
            {
                if(dgvrelacion[3, i].Value.ToString() == "P")
                {
                    dgvrelacion[3, i].Value = "PAGANDO";
                }
                if (dgvrelacion[3, i].Value.ToString() == "C")
                {
                    dgvrelacion[3, i].Value = "CANCELADO";
                    dgvrelacion.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                }

                if (dgvrelacion[3, i].Value.ToString() != "CANCELADO")
                {


                    capital += Convert.ToDecimal(dgvrelacion[4, i].Value);
                    interes += Convert.ToDecimal(dgvrelacion[5, i].Value);
                    comision += Convert.ToDecimal(dgvrelacion[6, i].Value);
                    intmora += Convert.ToDecimal(dgvrelacion[7, i].Value);
                    descuento += Convert.ToDecimal(dgvrelacion[8, i].Value);
                }


                decimal total = capital + interes + comision + intmora + descuento;

                lblcapital.Text = capital.ToString();
                lblinteres.Text = interes.ToString();
                lblcomision.Text = comision.ToString();
                lblintmora.Text = intmora.ToString();
                lbldescuento.Text = descuento.ToString();
                lbltotal.Text = total.ToString();
            }

         

        }

        private void Lbldescuento_Click(object sender, EventArgs e)
        {

        }

        private void Btnreporte_Click(object sender, EventArgs e)
        {
            REPORTERelacionRecibosDist formrecibosdist = new REPORTERelacionRecibosDist();

            for (int i = 0; i < dgvrelacion.Rows.Count - 1; i++)
            {
                DatosRelacionRecibosDist datosRelacionRecibosDist = new DatosRelacionRecibosDist();

                datosRelacionRecibosDist.fechaini = (DateTime)fechaini.Value;
                datosRelacionRecibosDist.fechafin = (DateTime)fechafin.Value;
                datosRelacionRecibosDist.distribuidora = (string)comboBox1.Text;
                datosRelacionRecibosDist.fecha = (DateTime)dgvrelacion.Rows[i].Cells[0].Value;
                datosRelacionRecibosDist.recibo = (int)dgvrelacion.Rows[i].Cells[1].Value;
                datosRelacionRecibosDist.sucursal = (string)dgvrelacion.Rows[i].Cells[2].Value;

                datosRelacionRecibosDist.status = (string)dgvrelacion.Rows[i].Cells[3].Value;

                datosRelacionRecibosDist.capital = (decimal)Convert.ToDecimal(dgvrelacion.Rows[i].Cells[4].Value);
                datosRelacionRecibosDist.interes = (decimal)Convert.ToDecimal(dgvrelacion.Rows[i].Cells[5].Value);
                datosRelacionRecibosDist.comision = (decimal)Convert.ToDecimal(dgvrelacion.Rows[i].Cells[6].Value);
                datosRelacionRecibosDist.intmora = (decimal)Convert.ToDecimal(dgvrelacion.Rows[i].Cells[7].Value);
                datosRelacionRecibosDist.descuento = (decimal)Convert.ToDecimal(dgvrelacion.Rows[i].Cells[8].Value);
                datosRelacionRecibosDist.porcentaje = (decimal)Convert.ToDecimal(dgvrelacion.Rows[i].Cells[9].Value);
                datosRelacionRecibosDist.total = (decimal)Convert.ToDecimal(dgvrelacion.Rows[i].Cells[10].Value);

                datosRelacionRecibosDist.totalcapital = (decimal)Convert.ToDecimal(lblcapital.Text);
                datosRelacionRecibosDist.totalinteres = (decimal)Convert.ToDecimal(lblinteres.Text);
                datosRelacionRecibosDist.totalcomision = (decimal)Convert.ToDecimal(lblcomision.Text);
                datosRelacionRecibosDist.totalintmora = (decimal)Convert.ToDecimal(lblintmora.Text);
                datosRelacionRecibosDist.totaldescuento = (decimal)Convert.ToDecimal(lbldescuento.Text);
                datosRelacionRecibosDist.totalgeneral = (decimal)Convert.ToDecimal(lbltotal.Text);


                formrecibosdist.datosrecibosdist.Add(datosRelacionRecibosDist);


            }
            formrecibosdist.Show();
        }
    }
}
