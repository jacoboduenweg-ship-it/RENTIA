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
    public partial class InteresCapitalxDist : Common
    {
        public InteresCapitalxDist()
        {
            InitializeComponent();
        }

        private void InteresCapitalxDist_Load(object sender, EventArgs e)
        {
            todos();
        }


        public void todos()
        {
            lDataAccess.SQL = "SELECT ISNULL(c.numdistribuidor, 0) NUMDIST, " +
                            "RTRIM(ISNULL(c.nombre1, '')) + ' ' +  " +
                            "RTRIM(ISNULL(c.nombre2, '')) + ' ' + " +
                            "RTRIM(ISNULL(c.appaterno, '')) + ' ' + " +
                            "RTRIM(ISNULL(c.apmaterno, '')) AS DISTRIBUIDOR, " +
                            "SUM(rdc.monto + rdi.monto) MONTO, SUM(rdc.monto) CAPITAL, " +
                            "SUM(rdi.monto) INTERES " +
                            "FROM recibos r, recibosdetalle rdc, recibosdetalle rdi, clientes c " +
                            "WHERE rdc.concepto = 'CAPITAL' " +
                            "AND rdi.concepto = 'INTERES' " +
                            "AND rdc.idrecibo = r.idrecibo " +
                            "AND rdi.idrecibo = r.idrecibo " +
                            "AND c.idcliente = r.idcliente " +
                            "GROUP BY c.numdistribuidor, c.nombre1, c.nombre2, c.appaterno, c.apmaterno " +
                            "ORDER BY c.numdistribuidor";
            dataGridView1.DataSource = lDataAccess.Llena_Tabla();

            decimal monto = 0, interes = 0, capital = 0;

            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                monto += Convert.ToDecimal(dataGridView1[2, i].Value);
                interes += Convert.ToDecimal(dataGridView1[3, i].Value);
                capital += Convert.ToDecimal(dataGridView1[4, i].Value);
            }
            lbltotalmonto.Text = monto.ToString("C");
            lblbtotalcapital.Text = capital.ToString("C");
            lbltotalinteres.Text = interes.ToString("C");

            dataGridView1.Columns[2].DefaultCellStyle.Format = "C";
            dataGridView1.Columns[3].DefaultCellStyle.Format = "C";
            dataGridView1.Columns[4].DefaultCellStyle.Format = "C";
        }
        public void morosos()
        {
            lDataAccess.SQL = "SELECT ISNULL(c.numdistribuidor, 0) NUMDIST, " +
                           "RTRIM(ISNULL(c.nombre1, '')) + ' ' +  " +
                           "RTRIM(ISNULL(c.nombre2, '')) + ' ' + " +
                           "RTRIM(ISNULL(c.appaterno, '')) + ' ' + " +
                           "RTRIM(ISNULL(c.apmaterno, '')) AS DISTRIBUIDOR, " +
                           "SUM(rdc.monto + rdi.monto) MONTO, SUM(rdc.monto) CAPITAL, " +
                           "SUM(rdi.monto) INTERES " +
                           "FROM recibos r, recibosdetalle rdc, recibosdetalle rdi, clientes c " +
                           "WHERE c.status = 'N' " +
                           "AND rdc.concepto = 'CAPITAL' " +
                           "AND rdi.concepto = 'INTERES' " +
                           "AND rdc.idrecibo = r.idrecibo " +
                           "AND rdi.idrecibo = r.idrecibo " +
                           "AND c.idcliente = r.idcliente " +
                           "GROUP BY c.numdistribuidor, c.nombre1, c.nombre2, c.appaterno, c.apmaterno " +
                           "ORDER BY c.numdistribuidor";
            dataGridView1.DataSource = lDataAccess.Llena_Tabla();

            decimal monto = 0, interes = 0, capital = 0;
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                monto += Convert.ToDecimal(dataGridView1[2, i].Value);
                interes += Convert.ToDecimal(dataGridView1[3, i].Value);
                capital += Convert.ToDecimal(dataGridView1[4, i].Value);
            }
            lbltotalmonto.Text = monto.ToString("C");
            lblbtotalcapital.Text = capital.ToString("C");
            lbltotalinteres.Text = interes.ToString("C");

            dataGridView1.Columns[2].DefaultCellStyle.Format = "C";
            dataGridView1.Columns[3].DefaultCellStyle.Format = "C";
            dataGridView1.Columns[4].DefaultCellStyle.Format = "C";
        }
        public void activos()
        {
            lDataAccess.SQL = "SELECT ISNULL(c.numdistribuidor, 0) NUMDIST, " +
                   "RTRIM(ISNULL(c.nombre1, '')) + ' ' +  " +
                   "RTRIM(ISNULL(c.nombre2, '')) + ' ' + " +
                   "RTRIM(ISNULL(c.appaterno, '')) + ' ' + " +
                   "RTRIM(ISNULL(c.apmaterno, '')) AS DISTRIBUIDOR, " +
                   "SUM(rdc.monto + rdi.monto) MONTO, SUM(rdc.monto) CAPITAL, " +
                   "SUM(rdi.monto) INTERES " +
                   "FROM recibos r, recibosdetalle rdc, recibosdetalle rdi, clientes c " +
                   "WHERE c.status = 'S' " +
                   "AND rdc.concepto = 'CAPITAL' " +
                   "AND rdi.concepto = 'INTERES' " +
                   "AND rdc.idrecibo = r.idrecibo " +
                   "AND rdi.idrecibo = r.idrecibo " +
                   "AND c.idcliente = r.idcliente " +
                   "GROUP BY c.numdistribuidor, c.nombre1, c.nombre2, c.appaterno, c.apmaterno " +
                   "ORDER BY c.numdistribuidor";
            dataGridView1.DataSource = lDataAccess.Llena_Tabla();

            decimal monto = 0, interes = 0, capital = 0;
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                monto += Convert.ToDecimal(dataGridView1[2, i].Value);
                interes += Convert.ToDecimal(dataGridView1[3, i].Value);
                capital += Convert.ToDecimal(dataGridView1[4, i].Value);
            }
            lbltotalmonto.Text = monto.ToString("C");
            lblbtotalcapital.Text = capital.ToString("C");
            lbltotalinteres.Text = interes.ToString("C");

            dataGridView1.Columns[2].DefaultCellStyle.Format = "C";
            dataGridView1.Columns[3].DefaultCellStyle.Format = "C";
            dataGridView1.Columns[4].DefaultCellStyle.Format = "C";
        }

        private void Rdbactivos_CheckedChanged(object sender, EventArgs e)
        {
            activos();
        }

        private void Rdbmorosas_CheckedChanged(object sender, EventArgs e)
        {
            morosos();
        }

        private void Rdbtodos_CheckedChanged(object sender, EventArgs e)
        {
            todos();
        }

        private void SimpleButton2_Click(object sender, EventArgs e)
        {
            Form10 form10 = new Form10();

            string estado = "";
            if (rdbactivos.Checked == true)
            {
                estado = "ACTIVOS";
            }
            if(rdbmorosas.Checked == true)
            {
                estado = "MOROSOS";
            }
            if(rdbtodos.Checked == true)
            {
                estado = "TODOS";
            }

            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                DatosCapitalInteresxDist datosCapitalInteresxDist = new DatosCapitalInteresxDist();

                datosCapitalInteresxDist.status = (string)estado;
                datosCapitalInteresxDist.numdist = (int)Convert.ToInt32(dataGridView1.Rows[i].Cells[0].Value);
                datosCapitalInteresxDist.nombre = (string)dataGridView1.Rows[i].Cells[1].Value;
                datosCapitalInteresxDist.monto = (decimal)Convert.ToDecimal(dataGridView1.Rows[i].Cells[2].Value);
                datosCapitalInteresxDist.interes = (decimal)Convert.ToDecimal(dataGridView1.Rows[i].Cells[3].Value); 
                datosCapitalInteresxDist.capital = (decimal)Convert.ToDecimal(dataGridView1.Rows[i].Cells[4].Value); 
                datosCapitalInteresxDist.totalmonto = (string)lbltotalmonto.Text;
                datosCapitalInteresxDist.totalinteres = (string)lbltotalinteres.Text;
                datosCapitalInteresxDist.totalcapital = (string)lblbtotalcapital.Text;

                form10.DatosCapitalInteresxDists.Add(datosCapitalInteresxDist);
            }
            form10.Show();
        }
    }
}
