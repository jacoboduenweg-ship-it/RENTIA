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
    public partial class BonosSurtidos : Common
    {
        public BonosSurtidos()
        {
            InitializeComponent();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            int contador1 = 0, contador2 = 0, contador3 = 0;
            decimal total1 = 0, total2 = 0, total3 = 0; 

            if (rdbalta.Checked)
            {
          
                lDataAccess.SQL = String.Format("SELECT folio, montobono, usuarioalta, fechaalta FROM bonos WHERE fechaalta >= '{0}' AND fechaalta < '{1}'", DateFormat(fecha1.Value), DateFormat(fecha2.Value));
                dataGridView1.DataSource = lDataAccess.Llena_Tabla();

                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    total1 += Convert.ToDecimal(dataGridView1[1, i].Value);
                    contador1++;
                }
                lbltotal.Text = total1.ToString();
                lblnumbonos.Text = contador1.ToString();
            }
            if (rdbasignados.Checked)
            {
                
                lDataAccess.SQL = String.Format("SELECT b.folio, b.montobono, b.usuarioasignacion, b.fechaasignacion, " +
                    "ISNULL(RTRIM(c.appaterno), '') + ' ' +  ISNULL(RTRIM(c.apmaterno), '') + ' ' +  ISNULL(RTRIM(c.nombre1), '') + ' ' +  ISNULL(RTRIM(c.nombre2), '') cliente " +
                    "FROM bonos b, clientes c " +
                    "WHERE c.idcliente = b.idcliente " +
                    "AND b.idcliente IS NOT NULL AND b.fechaasignacion >= '{0}' AND b.fechaasignacion <= '{1}'", DateFormat(fecha1.Value), DateFormat(fecha2.Value));

                dataGridView1.DataSource = lDataAccess.Llena_Tabla();

             
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    total2 += Convert.ToDecimal(dataGridView1[1, i].Value);
                    contador2++;
                }
                
                    
                
                lbltotal.Text = total2.ToString();
                lblnumbonos.Text = contador2.ToString();
            }
            if (rdbcanjeados.Checked)
            {
             
                lDataAccess.SQL = String.Format("SELECT b.folio, b.montobono, b.usuariocanje, b.fechacanje, p.numpagare, s.razonsocial, " +
                    "ISNULL(RTRIM(c.appaterno), '') + ' ' +  ISNULL(RTRIM(c.apmaterno), '') + ' ' + ISNULL(RTRIM(c.nombre1), '') + ' ' + ISNULL(RTRIM(c.nombre2), '') " +
                    "FROM bonos b, clientes c, pagares p, sucursales s " +
                    "WHERE p.idpagare = b.idpagare AND c.idcliente = b.idcliente AND s.idsucursal = b.idsucursal " +
                    "AND b.idpagare IS NOT NULL AND b.fechacanje  >= '{0} 00:00:00.000' AND b.fechacanje < '{1} 23:59:59.000'", DateFormat(fecha1.Value), DateFormat(fecha2.Value));

                dataGridView1.DataSource = lDataAccess.Llena_Tabla();

             

                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    total3 += Convert.ToDecimal(dataGridView1[1, i].Value);
                    contador3++;
                }
                lbltotal.Text = total3.ToString();
                lblnumbonos.Text = contador3.ToString();
            }

        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {
            int contador1 = 0, contador2 = 0, contador3 = 0;
         


            if (rdbalta.Checked)
            {

                for(int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    contador1++;
                }
                Form13 form132 = new Form13();

                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                   
                    Datosbonosgenerales datosbonosgenerales = new Datosbonosgenerales();
                    datosbonosgenerales.fecha1 = (DateTime)fecha1.Value;
                    datosbonosgenerales.fecha2 = (DateTime)fecha2.Value;

                    Datosbonos datosbonos = new Datosbonos();
                    datosbonos.fecha1 = (DateTime)fecha1.Value;
                    datosbonos.fecha2 = (DateTime)fecha2.Value;
                    datosbonos.fechaalta = (DateTime)dataGridView1.Rows[i].Cells[3].Value;
                    datosbonos.folio = (int)dataGridView1.Rows[i].Cells[0].Value;
                    datosbonos.montobono = (decimal)dataGridView1.Rows[i].Cells[1].Value;
                    datosbonos.usuarioalta = (string)dataGridView1.Rows[i].Cells[2].Value;
                    datosbonos.contador = contador1;
                    form132.datosbonos.Add(datosbonos);
                    form132.datosbonosgen.Add(datosbonosgenerales);


                }
                form132.Show();
            }
            if (rdbasignados.Checked)
            {
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    contador2++;
                }

                Form13 form132 = new Form13();

                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    
                    Datosbonosgenerales datosbonosgenerales = new Datosbonosgenerales();
                    datosbonosgenerales.fecha1 = (DateTime)fecha1.Value;
                    datosbonosgenerales.fecha2 = (DateTime)fecha2.Value;


                    Datosbonosasignados datosbonos = new Datosbonosasignados();

                    datosbonos.fechaasignacion = (DateTime)dataGridView1.Rows[i].Cells[3].Value;
                    datosbonos.folioasigando = (int)dataGridView1.Rows[i].Cells[0].Value;
                    datosbonos.montobono = (decimal)dataGridView1.Rows[i].Cells[1].Value;
                    datosbonos.usuarioasigno = (string)dataGridView1.Rows[i].Cells[2].Value;
                    datosbonos.cliente = (string)dataGridView1.Rows[i].Cells[4].Value;
                    datosbonos.contador = contador2;
                    form132.bonosasignados.Add(datosbonos);
                    form132.datosbonosgen.Add(datosbonosgenerales);

                }
                form132.Show();
            }
            if (rdbcanjeados.Checked)
            {
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    contador3++;
                }

                Form13 form132 = new Form13();

                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    
                    Datosbonosgenerales datosbonosgenerales = new Datosbonosgenerales();
                    datosbonosgenerales.fecha1 = (DateTime)fecha1.Value;
                    datosbonosgenerales.fecha2 = (DateTime)fecha2.Value;

                    Datosbonoscanjedos datosbonos = new Datosbonoscanjedos();

                    datosbonos.fechacanje = (DateTime)dataGridView1.Rows[i].Cells[3].Value;
                    datosbonos.folio = (int)dataGridView1.Rows[i].Cells[0].Value;
                    datosbonos.montobono = (decimal)dataGridView1.Rows[i].Cells[1].Value;
                    datosbonos.usuariocanje = (string)dataGridView1.Rows[i].Cells[2].Value;
                    datosbonos.cliente = (string)dataGridView1.Rows[i].Cells[6].Value;
                    datosbonos.sucursal = (string)dataGridView1.Rows[i].Cells[5].Value;
                    datosbonos.numpagare = (int)dataGridView1.Rows[i].Cells[4].Value;
                    datosbonos.contador = contador3;
                    form132.bonoscanjedos.Add(datosbonos);
                    form132.datosbonosgen.Add(datosbonosgenerales);

                }
                form132.Show();
            }
        }

        private void BonosSurtidos_Load(object sender, EventArgs e)
        {

       
        }

        
    }
}
