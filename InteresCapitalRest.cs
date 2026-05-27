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
    public partial class InteresCapitalRest : Common
    {

        
        int numdist;
        public InteresCapitalRest()
        {
            InitializeComponent();
        }

        private void InteresCapitalRest_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT CONVERT(varchar(1000), numdistribuidor) + ' - ' + ISNULL(RTRIM(nombre1), '') + ' ' + ISNULL(RTRIM(nombre2), '') + ' ' + ISNULL(RTRIM(appaterno), '') + ' ' + ISNULL(RTRIM(apmaterno), '') nombrecompleto FROM clientes WHERE tipocliente = 'D'";
            comboBox1.ValueMember = "nombrecompleto";
            comboBox1.DataSource = lDataAccess.Llena_Tabla();
        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {
            string idcliente = comboBox1.Text;
            string[] idsep;
            idsep = idcliente.Split(' ');
            int iddist = Convert.ToInt32(idsep[0]);
            numdist = iddist;

            lDataAccess.SQL = String.Format("SELECT idcliente FROM clientes WHERE numdistribuidor = {0}", numdist);
            lDataAccess.Buscar_Primero();
            int idc = Convert.ToInt32(lDataAccess.Renglon["idcliente"]);

            DataTable table = new DataTable();


        /*1*/    table.Columns.Add("PAGARE", typeof(int));
        /*2*/    table.Columns.Add("VALE", typeof(string));
        /*3*/    table.Columns.Add("FECHA", typeof(DateTime));
        /*4*/    table.Columns.Add("CLIENTE", typeof(string));
        /*5*/    table.Columns.Add("MONTOPRESTADO", typeof(decimal));
        /*6*/    table.Columns.Add("TOTALPAGAR", typeof(decimal));
        /*7*/    table.Columns.Add("CAPITAL PAGADO", typeof(decimal));
        /*8*/    table.Columns.Add("SALDO INSOLUTO", typeof(decimal));
        /*9*/    table.Columns.Add("INTERES", typeof(decimal));
        /*10*/   table.Columns.Add("INTERES PAGADO", typeof(decimal));
        /*11*/   table.Columns.Add("COMISION", typeof(decimal));
        /*12*/   table.Columns.Add("INTERES RESTANTE", typeof(decimal));

            lDataAccess.SQL = String.Format("SELECT idpagare FROM pagares WHERE status IN('P', 'D') AND iddistribuidor = {0}", idc);
            dgvinfo.DataSource = lDataAccess.Llena_Tabla();

            string nombre = "", vale = "";
            int pagare = 0;
            decimal prestado = 0, apagar = 0, capital = 0, interes = 0, capitalR = 0, interesR = 0;
            DateTime fecha;

            for (int i = 0; i < dgvinfo.Rows.Count - 1; i++)
            {
                int idpagare = Convert.ToInt32(dgvinfo[0, i].Value);

                lDataAccess.SQL = String.Format("SELECT ISNULL(RTRIM(c.appaterno), '') + ' ' + " +
                    "ISNULL(RTRIM(c.apmaterno), '') + ' ' + ISNULL(RTRIM(c.nombre1), '') + ' ' + " +
                    "ISNULL(RTRIM(c.nombre2), '') Nombre ,p.numpagare Pagare, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) Vale, " +
                    "pp.montoprestamo Prestado, pp.montoprestamototal Total, pp.montoprestamo capital, " +
                    "(pp.montoprestamototal - pp.montoprestamo) interes, p.fecha fecha " +
                    "FROM clientes c, pagares p, vales v, pagaresperiodos pp " +
                    "WHERE p.idpagare = {0} " +
                    "AND pp.idpagare = p.idpagare " +
                    "AND v.idpagare = p.idpagare " +
                    "AND c.idcliente = p.idcliente  " +
                    "AND p.tipopagare IS NULL " +
                    "GROUP BY c.nombre1, p.numpagare, v.folio, pp.montoprestamo, pp.montoprestamototal, " +
                    "c.nombre2, c.appaterno, c.apmaterno, p.fecha , p.tipopagare " +
                    "UNION " +
                    "SELECT ISNULL(RTRIM(c.appaterno), '') + ' ' + ISNULL(RTRIM(c.apmaterno), '') + ' ' + " +
                    "ISNULL(RTRIM(c.nombre1), '') + ' ' + ISNULL(RTRIM(c.nombre2), '') Nombre ,p.numpagare Pagare, " +
                    "ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) Vale, pp.montoprestamo Prestado, " +
                    "pp.montoprestamototal Total, pp.montoprestamo capital, " +
                    "(pp.montoprestamototal - pp.montoprestamo) interes, p.fecha fecha FROM clientes c, pagares p, " +
                    "valesvirtuales v, pagaresperiodos pp WHERE p.idpagare = {0} " +
                    "AND pp.idpagare = p.idpagare " +
                    "AND v.idpagare = p.idpagare " +
                    "AND c.idcliente = p.idcliente " +
                    "GROUP BY c.nombre1, p.numpagare, v.folio, pp.montoprestamo, pp.montoprestamototal, " +
                    "c.nombre2, c.appaterno, c.apmaterno, p.fecha, p.tipopagare", idpagare);
           
                lDataAccess.Buscar_Primero();

                nombre = lDataAccess.Renglon["Nombre"].ToString();
                vale = lDataAccess.Renglon["Vale"].ToString();
                pagare = Convert.ToInt32(lDataAccess.Renglon["Pagare"]);
                prestado = Convert.ToDecimal(lDataAccess.Renglon["Prestado"]);
                apagar = Convert.ToDecimal(lDataAccess.Renglon["Total"]);
                capital = Convert.ToDecimal(lDataAccess.Renglon["Capital"]);
                interes = Convert.ToDecimal(lDataAccess.Renglon["Interes"]);
                fecha = Convert.ToDateTime(lDataAccess.Renglon["fecha"]);


                lDataAccess.SQL = String.Format("SELECT (ISNULL(SUM(cantidad), 0) - ISNULL(SUM(cantidaddesc), 0)) capital2 FROM pagospagare WHERE concepto = 'CAPITAL' AND idpagare = {0}", idpagare);
                lDataAccess.Buscar_Primero();
                decimal cappagado = Convert.ToDecimal(lDataAccess.Renglon["capital2"]);

                lDataAccess.SQL = String.Format("SELECT (ISNULL(SUM(cantidad), 0) - ISNULL(SUM(cantidaddesc), 0)) interes2 FROM pagospagare WHERE concepto = 'INTERES' AND idpagare = {0}", idpagare);
                lDataAccess.Buscar_Primero();
                decimal intpagado = Convert.ToDecimal(lDataAccess.Renglon["interes2"]);

                lDataAccess.SQL = String.Format("SELECT (ISNULL(SUM(cantidad), 0) - ISNULL(SUM(cantidaddesc), 0)) comision FROM pagospagare WHERE concepto = 'COMISION' AND idpagare = {0}", idpagare);
                lDataAccess.Buscar_Primero();
                decimal comision = Convert.ToDecimal(lDataAccess.Renglon["comision"]);

                capitalR = capital - cappagado;
                interesR = interes - intpagado - comision;


                table.Rows.Add(pagare, vale, fecha.ToString("dd/MM/yyyy"), nombre, prestado, apagar, cappagado, capitalR, interes, intpagado, comision, interesR);
                dgvpagares.DataSource = table;

            }

            decimal totalmonto = 0, totalpagar = 0, totalcappagado = 0, totalcaprest = 0, totalinteres = 0, totalintpagado = 0, totalintrest = 0, totalcomision = 0;

            for(int i = 0; i < dgvpagares.Rows.Count - 1; i++)
            {
                totalmonto += Convert.ToDecimal(dgvpagares[4, i].Value);
                totalpagar += Convert.ToDecimal(dgvpagares[5, i].Value);
                totalcappagado += Convert.ToDecimal(dgvpagares[6, i].Value);
                totalcaprest += Convert.ToDecimal(dgvpagares[7, i].Value);
                totalinteres += Convert.ToDecimal(dgvpagares[8, i].Value);
                totalintpagado += Convert.ToDecimal(dgvpagares[9, i].Value);
                totalintrest += Convert.ToDecimal(dgvpagares[11, i].Value);
                totalcomision += Convert.ToDecimal(dgvpagares[10, i].Value);


            }

            lblprestamo.Text = totalmonto.ToString("C");
            lblpagar.Text = totalpagar.ToString("C");
            lblcappagado.Text = totalcappagado.ToString("C");
            lblcaprest.Text = totalcaprest.ToString("C");
            lblinteres.Text = totalinteres.ToString("C");
            lblintpagado.Text = totalintpagado.ToString("C");
            lblintrest.Text = totalintrest.ToString("C");
            lblcomision.Text = totalcomision.ToString("C");

            



        }

        private void SimpleButton2_Click(object sender, EventArgs e)
        {
            Form1 reporteform = new Form1();

            int conteo = dgvpagares.Rows.Count - 2;
            for (int i = 0; i < dgvpagares.Rows.Count - 1; i++)
            {
                Datoscapitalrestante dtoscaprest = new Datoscapitalrestante();


                dtoscaprest.distribuidora = (string)comboBox1.Text;
                dtoscaprest.cliente = (string)dgvpagares.Rows[i].Cells[3].Value;
                dtoscaprest.fecha = (DateTime)dgvpagares.Rows[i].Cells[2].Value;
                dtoscaprest.pagare = (int)dgvpagares.Rows[i].Cells[0].Value;
                dtoscaprest.vale = (string)dgvpagares.Rows[i].Cells[1].Value;
                dtoscaprest.prestado = (decimal)dgvpagares.Rows[i].Cells[4].Value;
                dtoscaprest.apagar = (decimal)dgvpagares.Rows[i].Cells[5].Value;
                dtoscaprest.fechahoy = (DateTime)DateTime.Now;
                dtoscaprest.capitalpagado = (decimal)dgvpagares.Rows[i].Cells[6].Value;
                dtoscaprest.capitalrestante = (decimal)dgvpagares.Rows[i].Cells[7].Value;
                dtoscaprest.interes = (decimal)dgvpagares.Rows[i].Cells[8].Value;
                dtoscaprest.interespagado = (decimal)dgvpagares.Rows[i].Cells[9].Value;
                dtoscaprest.interesrestante = (decimal)dgvpagares.Rows[i].Cells[11].Value;
                dtoscaprest.totalmonto = (string)lblprestamo.Text;
                dtoscaprest.totalpagar = (string)lblpagar.Text;
                dtoscaprest.totalcappagado = (string)lblcappagado.Text;
                dtoscaprest.totalcaprest = (string)lblcaprest.Text;
                dtoscaprest.totalinteres = (string)lblinteres.Text;
                dtoscaprest.totalintpagado = (string)lblintpagado.Text;
                dtoscaprest.totalintrest = (string)lblintrest.Text;
                dtoscaprest.conteopagares = (int)conteo;
                dtoscaprest.comision = (decimal)dgvpagares.Rows[i].Cells[10].Value;
                dtoscaprest.totalcomision = (string)lblcomision.Text;
                


                reporteform.datos.Add(dtoscaprest);

            }
            reporteform.Show();
        }
    }
}
