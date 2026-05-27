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
    public partial class PagaresEntregados : Common
    {
        public PagaresEntregados()
        {
            InitializeComponent();
        }

        private void PagaresEntregados_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT CONVERT(varchar(1000), numdistribuidor) + ' - ' + RTRIM(nombre1) + ' ' + RTRIM(nombre2) + ' ' + RTRIM(appaterno) + ' ' + RTRIM(apmaterno) nombrecompleto FROM clientes WHERE tipocliente = 'D'";
            comboBox1.ValueMember = "nombrecompleto";
            comboBox1.DataSource = lDataAccess.Llena_Tabla();
        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {
            string idcliente = comboBox1.Text;
            string[] idsep;
            idsep = idcliente.Split(' ');
            int iddist = Convert.ToInt32(idsep[0]);

          


            lDataAccess.SQL = String.Format("SELECT p.fecha, v.folio, pp.montoprestamo, " +
                                            "ISNULL(RTRIM(c.nombre1) + ' ' + ISNULL(RTRIM(c.nombre2), '') + ' ' + RTRIM(c.appaterno) + ' ' + ISNULL(RTRIM(c.apmaterno), ''), '') As nombcomp, " +
                                            "p.numpagare numpagare, pp.numquincenas, " +
                                            "p.vencimiento, " +
                                            "MAX(rd.ultimamodificacion) ultimopago, p.statuspagare " +
                                            "status2, p.status status " +
                                            "FROM pagaresperiodos pp, " +
                                            "clientes c, recibosdetalle rd, pagares p, vales v " +
                                            "WHERE p.statuspagare = 'E' " +
                                            "AND p.status = 'C' " +
                                            "AND p.iddistribuidor = (SELECT idcliente FROM clientes WHERE numdistribuidor = {0}) " +
                                            "AND p.idpagare = pp.idpagare " +
                                            "AND c.idcliente = p.idcliente " +
                                            "AND c.idcliente <> v.idcliente " +
                                            "AND v.idpagare = pp.idpagare " +
                                            "AND p.idpagare = rd.idpagare " +
                                            "GROUP BY p.fecha, folio, montoprestamo, nombre1, " +
                                            "nombre2, appaterno, apmaterno, numpagare, " +
                                            "numquincenas,statuspagare, p.status, p.vencimiento",  iddist);

            dgvinfo.DataSource = lDataAccess.Llena_Tabla();

            for(int i = 0; i < dgvinfo.Rows.Count - 1; i++)
            {
                if(dgvinfo[8, i].Value.ToString() == "E")
                {
                    dgvinfo[8, i].Value = "SIN ENTREGAR";
                }

                if (dgvinfo[9, i].Value.ToString() == "C")
                {
                    dgvinfo[9, i].Value = "TERMINADO";
                }
            }


            dgvinfo.Columns[0].HeaderText = "FECHA";
            dgvinfo.Columns[1].HeaderText = "VALE";
            dgvinfo.Columns[2].HeaderText = "PRESTAMO";
            dgvinfo.Columns[3].HeaderText = "CLIENTE";
            dgvinfo.Columns[4].HeaderText = "PAGARE";
            dgvinfo.Columns[5].HeaderText = "QUINCENAS";
            dgvinfo.Columns[6].HeaderText = "VENCIMIENTO";
            dgvinfo.Columns[7].HeaderText = "ULTIMO PAGO";
            dgvinfo.Columns[8].HeaderText = "STATUS ENTREGADO";
            dgvinfo.Columns[9].HeaderText = "STATUS";
        }

        private void SimpleButton2_Click(object sender, EventArgs e)
        {
            for(int i = 0; i < dgvinfo.Rows.Count - 1; i++)
            {
                lDataAccess.SQL = String.Format("SELECT idpagare FROM pagares WHERE numpagare = {0}", Convert.ToInt32(dgvinfo[4, i].Value));

                lDataAccess.Buscar_Primero();
                int idpagare = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);
                MessageBox.Show(idpagare.ToString());

                lDataAccess.SQL = String.Format("UPDATE pagares SET statuspagare = 'R' WHERE idpagare = {0}", idpagare);
                lDataAccess.Ejecutar();
            }

            
        }

        private void Dgvinfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                dgvinfo.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void SimpleButton3_Click(object sender, EventArgs e)
        {
            ReportePEntregados reportePEntregados = new ReportePEntregados();



            for (int i = 0; i < dgvinfo.Rows.Count - 1; i++)
            {
                DatosPagareEntregados datosPagareEntregados = new DatosPagareEntregados();

                datosPagareEntregados.dist = (string)comboBox1.Text;
                datosPagareEntregados.fecha = (DateTime)dgvinfo.Rows[i].Cells[0].Value;
                datosPagareEntregados.vale = (string)dgvinfo.Rows[i].Cells[1].Value;
                datosPagareEntregados.montoprestamo = (decimal)dgvinfo.Rows[i].Cells[2].Value;
                datosPagareEntregados.nombre = (string)dgvinfo.Rows[i].Cells[3].Value;
                datosPagareEntregados.numpagare = (string)dgvinfo.Rows[i].Cells[4].Value.ToString();
                datosPagareEntregados.numquincenas = (string)dgvinfo.Rows[i].Cells[5].Value.ToString();
                datosPagareEntregados.statusentrega = (DateTime)dgvinfo.Rows[i].Cells[7].Value;
                datosPagareEntregados.ultimopago = (DateTime)dgvinfo.Rows[i].Cells[6].Value;
                datosPagareEntregados.status = (string)dgvinfo.Rows[i].Cells[8].Value;

                reportePEntregados.datosPagareEntregados.Add(datosPagareEntregados);

            }
            reportePEntregados.Show();
        }
    }
}
