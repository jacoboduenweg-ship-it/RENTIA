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
    public partial class PagosAbonos : Common
    {
        public PagosAbonos()
        {
            InitializeComponent();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
           


            lDataAccess.SQL = String.Format("SELECT p.numpagare Pagare, " +
                                            "s.razonsocial Sucursal," +
                                            "ISNULL(RTRIM(c.nombre1), '') + ' ' + ISNULL(RTRIM(c.nombre2), '') + ' ' + ISNULL(RTRIM(c.appaterno), '') + ' ' + ISNULL(RTRIM(c.apmaterno), '') Nombre, " +
                                            "r.numrecibo Recibo, " +
                                            "pgc.cantidad Capital, " +
                                            "pgi.cantidad Interes, " +
                                            "((pgco.cantidad * 100) / (pgc.cantidad + pgi.cantidad + pgco.cantidad)) Comision, " +
                                            "(pgc.cantidad + pgi.cantidad) Total " +
                                            "FROM " +
                                            "pagares p, " +
                                            "pagospagare pgc, " +
                                            "sucursales s, " +
                                            "clientes c, " +
                                            "recibos r, " +
                                            "pagospagare pgi, " +
                                            "pagospagare pgco " +
                                            "WHERE pgc.fecha BETWEEN '{0}' AND '{1}' " +
                                            "AND pgc.idpagare = p.idpagare " +
                                            "AND pgi.idpagare = p.idpagare " +
                                            "AND pgco.idpagare = p.idpagare " +
                                            "AND pgc.idsucursal = s.idsucursal " +
                                            "AND p.idcliente = c.idcliente " +
                                            "AND pgc.numrecibo = r.numrecibo " +
                                            "AND pgi.numrecibo = r.numrecibo " +
                                            "AND pgco.numrecibo = r.numrecibo " +
                                            "AND pgc.concepto = 'CAPITAL' " +
                                            "AND pgi.concepto = 'INTERES' " +
                                            "AND pgco.concepto = 'COMISION' ", 
                                            DateFormat(fechaini.Value), 
                                            DateFormat(fechafin.Value));
            dgvpagosabonos.DataSource = lDataAccess.Llena_Tabla();


          

            lblpagos.Text = Convert.ToString(dgvpagosabonos.Rows.Count - 1);
            decimal total = 0, capital = 0, interes = 0;
            for(int i = 0; i < dgvpagosabonos.Rows.Count - 1; i++)
            {
                total += Convert.ToDecimal(dgvpagosabonos[7, i].Value);
                capital += Convert.ToDecimal(dgvpagosabonos[4, i].Value);
                interes += Convert.ToDecimal(dgvpagosabonos[5, i].Value);
            }

            lbltotal.Text = total.ToString("C");
            lblcapital.Text = capital.ToString("C");
            lblinteres.Text = interes.ToString("C");



            //for(int i = 0; i < dgvpagosabonos.Rows.Count - 1; i++)
            //{
            //    if (i > 1)
            //    {
            //        if (dgvpagosabonos[3, i].Value != dgvpagosabonos[3, i - 1].Value)
            //        {
            //            dgvpagosabonos.Rows.Add(capital, interes, total);
            //        }
            //    }
            //}

        }

        private void Lblinteres_Click(object sender, EventArgs e)
        {

        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {
            FormDatosAbono formpa = new FormDatosAbono();

            for (int i = 0; i < dgvpagosabonos.Rows.Count - 1; i++)
            {
                DatoPagosAbonos datoPagosAbonos = new DatoPagosAbonos();

                datoPagosAbonos.fechaini = (DateTime)fechaini.Value;
                datoPagosAbonos.fechafin = (DateTime)fechafin.Value;
                datoPagosAbonos.pagare = (int)dgvpagosabonos.Rows[i].Cells[0].Value;
                datoPagosAbonos.sucursal = (string)dgvpagosabonos.Rows[i].Cells[1].Value;
                datoPagosAbonos.nombre = (string)dgvpagosabonos.Rows[i].Cells[2].Value;
                datoPagosAbonos.recibo = (int)dgvpagosabonos.Rows[i].Cells[3].Value;

                datoPagosAbonos.capital = (decimal)Convert.ToDecimal(dgvpagosabonos.Rows[i].Cells[4].Value);

                datoPagosAbonos.interes = (decimal)Convert.ToDecimal(dgvpagosabonos.Rows[i].Cells[5].Value);
                datoPagosAbonos.comision = (decimal)Convert.ToDecimal(dgvpagosabonos.Rows[i].Cells[6].Value);
                datoPagosAbonos.total = (decimal)Convert.ToDecimal(dgvpagosabonos.Rows[i].Cells[7].Value);
                datoPagosAbonos.totalgeneral = (string)lbltotal.Text;
                datoPagosAbonos.totalcapital = (string)lblcapital.Text;
                datoPagosAbonos.totalinteres = (string)lblinteres.Text;
                datoPagosAbonos.numpagos = (int)Convert.ToInt32(lblpagos.Text);


                formpa.datospagosabono.Add(datoPagosAbonos);


            }
            formpa.Show();
        }
    }
}
