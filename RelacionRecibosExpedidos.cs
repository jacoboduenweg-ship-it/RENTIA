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
    public partial class RelacionRecibosExpedidos : Common
    {
        public RelacionRecibosExpedidos()
        {
            InitializeComponent();
        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
              //MessageBox.Show(DateFormat(fechainicio.Value));
           
            DataTable table = new DataTable();

           /*0*/ table.Columns.Add("FECHA", typeof(DateTime));
           /*1*/ table.Columns.Add("RECIBO", typeof(int));
           /*2*/ table.Columns.Add("DISTRIBUIDOR(A)", typeof(int));
           /*3*/ table.Columns.Add("INTERES", typeof(decimal));
           /*4*/ table.Columns.Add("CAPITAL", typeof(decimal));
           /*5*/ table.Columns.Add("TOTAL", typeof(decimal));
           /*6*/ table.Columns.Add("STATUS", typeof(string));
           /*7*/ table.Columns.Add("SUCURSAL", typeof(string));

            lDataAccess.SQL = String.Format("SELECT idrecibo, numrecibo, idcliente, status, idsucursal " +
                    "FROM recibos WHERE fecha >= '{0}' AND fecha < '{1}' ",
                    DateFormat(fechainicio.Value),
                    DateFormat(fechafin.Value.AddDays(1))
                    
                    );
            
        
                                                     /*0*/      /*1*/      /*2*/              
        

            dgvfalso.DataSource = lDataAccess.Llena_Tabla();

            decimal totalcapital = 0;
            decimal totalinteres = 0;
            decimal totalgeneral = 0;
            string status = "";
            for (int i = 0; i < dgvfalso.Rows.Count - 1; i++)
            {
                lDataAccess.SQL = String.Format("SELECT " +
                    "(SELECT  c.numdistribuidor FROM clientes c, recibos r WHERE r.idcliente = {2} AND r.idcliente = c.idcliente AND r.numrecibo = {1}) DISTRIBUIDOR, " +
                    "(SELECT FORMAT (fecha, 'dd-MM-yy') fecha FROM recibos WHERE idrecibo = {0}) FECHA, " +
                    "(SELECT numrecibo FROM recibos WHERE idrecibo = {0}) RECIBO, " +
                    "(SELECT ISNULL(SUM(monto) - SUM(cantidaddesc), 0) INTERES FROM recibosdetalle WHERE idrecibo = {0} AND concepto = 'INTERES') INTERES, " +
                    "(SELECT ISNULL(SUM(monto) - SUM(cantidaddesc), 0) CAPITAL FROM recibosdetalle WHERE idrecibo = {0} AND concepto = 'CAPITAL') CAPITAL, " +
                    "(SELECT s.razonsocial FROM sucursales s, recibos r WHERE s.idsucursal = r.idsucursal AND r.idrecibo = {0}) SUCURSAL",
                    dgvfalso[0, i].Value,
                    dgvfalso[1, i].Value,
                    dgvfalso[2, i].Value
                     );
                lDataAccess.Buscar_Primero();

                if (dgvfalso[3, i].Value.ToString() == "C")
                    status = "CANCELADO";
                else
                    status = "ACTIVO";

                table.Rows.Add(lDataAccess.Renglon["FECHA"].ToString(),
                                lDataAccess.Renglon["RECIBO"].ToString(),
                                lDataAccess.Renglon["DISTRIBUIDOR"].ToString(),
                                Math.Round(Convert.ToDecimal(lDataAccess.Renglon["INTERES"]), 2).ToString(),
                                Math.Round(Convert.ToDecimal(lDataAccess.Renglon["CAPITAL"]), 2).ToString(),
                               Math.Round((Convert.ToDecimal(lDataAccess.Renglon["INTERES"]) + Convert.ToDecimal(lDataAccess.Renglon["CAPITAL"])), 2),
                               status,
                               lDataAccess.Renglon["SUCURSAL"].ToString()
                               );
                dgvreal.DataSource = table;

                if(dgvfalso[3, i].Value.ToString() == "C")
                {
                    
                }
                else
                {
                    totalinteres += Convert.ToDecimal(dgvreal[3, i].Value);
                    totalcapital += Convert.ToDecimal(dgvreal[4, i].Value);
                    totalgeneral += Convert.ToDecimal(dgvreal[5, i].Value);
                }



               


                lblnumrenglones.Text = Convert.ToString(dgvreal.Rows.Count - 1);


            }

            lblinteres.Text = totalinteres.ToString("C");
            lblcapital.Text = totalcapital.ToString("C");
            lblgeneral.Text = totalgeneral.ToString("C");
        }

        private void lblgeneral_Click(object sender, EventArgs e)
        {
            
        }

        private void btnreporte_Click(object sender, EventArgs e)
        {
            FormReporteRelacion formReporteRelacion = new FormReporteRelacion();
           


            for (int i = 0; i < dgvreal.Rows.Count - 1; i++)
            {
                datosRelacionReporte datosRelacionReporte = new datosRelacionReporte();

                datosRelacionReporte.fechaini = (DateTime)fechainicio.Value;
                datosRelacionReporte.fechafin = (DateTime)fechafin.Value;
                datosRelacionReporte.fecha = (DateTime)dgvreal.Rows[i].Cells[0].Value;
                datosRelacionReporte.numrecibo = (int)dgvreal.Rows[i].Cells[1].Value;
                datosRelacionReporte.numdist = (int)dgvreal.Rows[i].Cells[2].Value;
                datosRelacionReporte.interes = (decimal)dgvreal.Rows[i].Cells[3].Value;
                datosRelacionReporte.capital = (decimal)dgvreal.Rows[i].Cells[4].Value;
                datosRelacionReporte.totalintcap = (decimal)dgvreal.Rows[i].Cells[5].Value;
                datosRelacionReporte.totalint = (string)lblinteres.Text;
                datosRelacionReporte.totalcap = (string)lblcapital.Text;
                datosRelacionReporte.totalgeneral = (string)lblgeneral.Text;
                datosRelacionReporte.numrenglones = (string)lblnumrenglones.Text;
                datosRelacionReporte.status = (string)dgvreal.Rows[i].Cells[6].Value;
               datosRelacionReporte.sucursal = (string)dgvreal.Rows[i].Cells[7].Value;

                formReporteRelacion.datosRelacionReporte.Add(datosRelacionReporte);

            }
            formReporteRelacion.Show();
        }

        private void btnbuscar_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }
}
