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
    public partial class ValesDelDia : Common
    {
        public ValesDelDia()
        {
            InitializeComponent();
        }
        decimal totalvaleC = 0, totalprestamoC = 0;
        private void btnbuscar_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format("SELECT p.numpagare AS Pagare, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) AS folio, p.status AS Status, ISNULL(RTRIM(c.nombre1), '') + ' ' + ISNULL(RTRIM(c.nombre2), '') + ' ' + ISNULL(RTRIM(c.appaterno), '') + ' ' + ISNULL(RTRIM(c.apmaterno), '') AS Cliente, p.prestamo AS PrestamoTotal, pd.prestamo AS PrestamoVale,pd.fecha AS Fecha, ISNULL(RTRIM(d.nombre1), '') + ' ' + ISNULL(RTRIM(d.nombre2), '') + ' ' + ISNULL(RTRIM(d.appaterno), '') + ' ' + ISNULL(RTRIM(d.apmaterno), '') AS distribuidor FROM pagares p, clientes c, pagaresdetalle pd, clientes d, vales v WHERE pd.fecha BETWEEN '{0}' AND '{1}' AND p.fecha BETWEEN '{0}' AND '{1}' AND p.idpagare = pd.idpagare AND pd.idvale = v.idvale AND v.idcliente = d.idcliente AND p.idcliente = c.idcliente AND p.idsucursal = {2} AND p.tipopagare IS NULL UNION SELECT p.numpagare AS Pagare, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) AS folio, p.status AS Status, ISNULL(RTRIM(c.nombre1), '') + ' ' + ISNULL(RTRIM(c.nombre2), '') + ' ' + ISNULL(RTRIM(c.appaterno), '') + ' ' + ISNULL(RTRIM(c.apmaterno), '') AS Cliente, p.prestamo AS PrestamoTotal, pd.prestamo AS PrestamoVale, pd.fecha AS Fecha, ISNULL(RTRIM(d.nombre1), '') + ' ' + ISNULL(RTRIM(d.nombre2), '') + ' ' + ISNULL(RTRIM(d.appaterno), '') + ' ' + ISNULL(RTRIM(d.apmaterno), '') AS distribuidor FROM pagares p, clientes c, pagaresdetalle pd, clientes d, valesvirtuales v WHERE pd.fecha BETWEEN '{0}' AND '{1}' AND p.fecha BETWEEN '{0}' AND '{1}' AND p.idpagare = pd.idpagare AND pd.idvale = v.idvale AND v.iddist = d.idcliente AND p.idcliente = c.idcliente AND p.idsucursal = {2} AND p.tipopagare IS NOT NULL ORDER BY numpagare",
                              DateFormat(fechaini.Value),
                              DateFormat(fechafin.Value),
                              IdSucursal
                              );
             
            dgvsucpopular.DataSource = lDataAccess.Llena_Tabla();


            for (int i = 0; i < dgvsucpopular.Rows.Count - 1; i++)
            {
                if(dgvsucpopular[2, i].Value.ToString() == "D")
                {
                    dgvsucpopular[2, i].Value = "DEBE";
                }
                if(dgvsucpopular[2, i].Value.ToString() == "C" || dgvsucpopular[2, i].Value.ToString() == "X")
                {
                    dgvsucpopular[2, i].Value = "CANCELADO";
                }
          
            }

            decimal totalprestamo = 0, totalvale = 0;

            for (int i = 0; i < dgvsucpopular.Rows.Count - 1; i++)
            {
                if (dgvsucpopular[2, i].Value.ToString() == "DEBE")
                {
                    totalprestamo += Convert.ToDecimal(dgvsucpopular[4, i].Value);
                    totalvale += Convert.ToDecimal(dgvsucpopular[5, i].Value);
                }
                else
                {
                    totalprestamoC += Convert.ToDecimal(dgvsucpopular[4, i].Value);
                    totalvaleC += Convert.ToDecimal(dgvsucpopular[5, i].Value);
                }
                lblconteopagares.Text = Convert.ToString(dgvsucpopular.Rows.Count - 1);
            }

            lbltotalprestamo.Text = totalprestamo.ToString("C");
            lbltotalvales.Text = totalvale.ToString("C");

            lblvalescancelados.Text = totalvaleC.ToString("C");
            lblprestamoscancelados.Text = totalprestamoC.ToString("C");

            lbltotalgeneral.Text = (totalprestamo + totalvale).ToString("C"); 
            //lbltotalgeneral.Text = total de vales de sucursales
        }

        private void btnreporte_Click(object sender, EventArgs e)
        {
            FormValesDia formvalesdias = new FormValesDia();


            lDataAccess.SQL = String.Format("SELECT RTRIM(razonsocial) razonsocial FROM sucursales WHERE idsucursal = {0}", IdSucursal);
            lDataAccess.Buscar_Primero();
            string sucursal = lDataAccess.Renglon["razonsocial"].ToString(); 
            for(int i = 0; i < dgvsucpopular.Rows.Count - 1; i++)
            {
                datosValesdiarios datosValesdiarios = new datosValesdiarios();

                datosValesdiarios.sucursal = (string)sucursal;
                datosValesdiarios.fechaini = (DateTime)fechaini.Value;
                datosValesdiarios.fechafin = (DateTime)fechafin.Value;
                datosValesdiarios.pagare = (string)dgvsucpopular.Rows[i].Cells[0].Value.ToString();
          
                datosValesdiarios.status = (string)dgvsucpopular.Rows[i].Cells[2].Value;
                datosValesdiarios.cliente = (string)dgvsucpopular.Rows[i].Cells[3].Value;

                datosValesdiarios.montoprestamo = (decimal)dgvsucpopular.Rows[i].Cells[4].Value;
                
                datosValesdiarios.montovale = (decimal)dgvsucpopular.Rows[i].Cells[5].Value;
                datosValesdiarios.conteopagare = (int)Convert.ToInt32(lblconteopagares.Text);
                datosValesdiarios.totalprestamo = (string)lbltotalprestamo.Text;
                datosValesdiarios.totalvale = (string)lbltotalvales.Text;

                datosValesdiarios.totalprestamoC = (string)lblprestamoscancelados.Text;
                datosValesdiarios.totalvaleC = (string)lblvalescancelados.Text;

                datosValesdiarios.distribuidor = (string)dgvsucpopular.Rows[i].Cells[7].Value;
                datosValesdiarios.vale = (string)dgvsucpopular.Rows[i].Cells[1].Value.ToString();

                formvalesdias.datosValesdiarios.Add(datosValesdiarios);


            }
            formvalesdias.Show();
        }

        private void ValesDelDia_Load(object sender, EventArgs e)
        {

        }
    }
}
