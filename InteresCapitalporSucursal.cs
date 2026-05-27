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
    public partial class InteresCapitalporSucursal : Common
    {
        public InteresCapitalporSucursal()
        {
            InitializeComponent();
        }

        private void Btnbuscar_Click(object sender, EventArgs e)
        {
            DataTable tsucursales = new DataTable();

            lDataAccess.SQL = "SELECT idsucursal, razonsocial FROM sucursales";

            dgvsucursales.DataSource = lDataAccess.Llena_Tabla();


            tsucursales.Columns.Add("sucursal", typeof(string));
            tsucursales.Columns.Add("capital", typeof(decimal));
            tsucursales.Columns.Add("interes", typeof(decimal));
            tsucursales.Columns.Add("util", typeof(decimal));
            tsucursales.Columns.Add("porcentaje", typeof(decimal));
            tsucursales.Columns.Add("total", typeof(decimal));

            decimal interes = 0;
            decimal capital = 0;

            decimal totalinteres = 0;
            decimal totalcapital = 0;
            decimal totalporcentaje = 0;
            for (int i = 0; i < dgvsucursales.Rows.Count - 1; i++)
            {
                lDataAccess.SQL = String.Format("SELECT " +
                                                "(SELECT SUM(pp.cantidad - pp.cantidaddesc) INTERES " +
                                                "FROM pagospagare pp, pagares p " +
                                                "WHERE pp.concepto = 'INTERES' " +
                                                "AND p.idpagare = pp.idpagare " +
                                                "AND pp.fecha BETWEEN '{0} 00:00:00.000' AND '{1} 23:59:59.999' " +
                                                "AND p.idsucursal = {2}) INTERES, " +
                                                "(SELECT SUM(pp.cantidad - pp.cantidaddesc) CAPITAL " +
                                                "FROM pagospagare pp, pagares p " +
                                                "WHERE pp.concepto = 'CAPITAL' " +
                                                "AND pp.fecha BETWEEN '{0} 00:00:00.000' AND '{1} 23:59:59:999' " +
                                                "AND p.idpagare = pp.idpagare " +
                                                "AND p.idsucursal = {2}) CAPITAL",
                                                DateFormat(fechaini.Value),
                                                DateFormat(fechafin.Value),
                                                Convert.ToInt32(dgvsucursales[0, i].Value));
                lDataAccess.Buscar_Primero();

                if (lDataAccess.Renglon["INTERES"] is DBNull && lDataAccess.Renglon["CAPITAL"] is DBNull)
                {
                    interes = 0;
                    capital = 0;
                }
                else
                {
                    interes = Convert.ToDecimal(lDataAccess.Renglon["INTERES"]);
                    capital = Convert.ToDecimal(lDataAccess.Renglon["CAPITAL"]);

                    decimal utilidad = 0;
                    if (capital == 0)
                    {
                        utilidad = 100;
                    }
                    else
                    {
                        utilidad = (interes / capital) * 100;
                    }
                    tsucursales.Rows.Add(dgvsucursales[1, i].Value.ToString(), capital, interes, interes, utilidad, (interes + capital));
                }

                totalinteres = interes + totalinteres;
                totalcapital = capital + totalcapital;
               
                
            }
            totalporcentaje = (totalinteres / totalcapital) * 100;
            tsucursales.Rows.Add("TOTAL", totalcapital, totalinteres, totalinteres, totalporcentaje, totalinteres + totalcapital);
            dataGridView1.DataSource = tsucursales;

            dataGridView1.Columns["capital"].DefaultCellStyle.Format = "C";
            dataGridView1.Columns["interes"].DefaultCellStyle.Format = "C";
            dataGridView1.Columns["util"].DefaultCellStyle.Format = "C";
         
            dataGridView1.Columns["total"].DefaultCellStyle.Format = "C";

            dataGridView1.Columns[0].HeaderText = "SUCURSAL";
            dataGridView1.Columns[1].HeaderText = "CAPITAL".ToString();
            dataGridView1.Columns[2].HeaderText = "INTERES".ToString();
            dataGridView1.Columns[3].HeaderText = "UTILIDAD".ToString();
            dataGridView1.Columns[4].HeaderText = "%".ToString();
            dataGridView1.Columns[5].HeaderText = "TOTAL".ToString();



        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {
            pagosyabonos pagosyabonos = new pagosyabonos();

            for(int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                Datospagosabonos datospagosabonos = new Datospagosabonos();

                datospagosabonos.fechaini = (DateTime)fechaini.Value;
                datospagosabonos.fechafin = (DateTime)fechafin.Value;
                datospagosabonos.sucursal = (string)dataGridView1[0, i].Value.ToString();
                datospagosabonos.capital = (decimal)Convert.ToDecimal(dataGridView1[1, i].Value);
                datospagosabonos.interes = (decimal)Convert.ToDecimal(dataGridView1[2, i].Value);
                datospagosabonos.porcentaje = (decimal)Convert.ToDecimal(dataGridView1[4, i].Value);
                datospagosabonos.total = (decimal)Convert.ToDecimal(dataGridView1[5, i].Value);
                datospagosabonos.totaltotal = (decimal)Convert.ToDecimal(dataGridView1[5, dataGridView1.Rows.Count - 2].Value);
                datospagosabonos.hoy = (DateTime)DateTime.Now;

                pagosyabonos.datospagosabonos.Add(datospagosabonos);
            }
            pagosyabonos.Show();
        }
    }
}
