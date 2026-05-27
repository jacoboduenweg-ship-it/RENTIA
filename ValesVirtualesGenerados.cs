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
    public partial class ValesVirtualesGenerados : Common
    {
        public ValesVirtualesGenerados()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format("SELECT vv.folio, vv.nombrecliente, RTRIM(ISNULL(d.nombre1, '')) + ' ' + RTRIM(ISNULL(d.nombre2, '')) + ' ' + RTRIM(ISNULL(d.appaterno, '')) + ' ' + RTRIM(ISNULL(d.apmaterno, '')), vv.status, vv.monto, vv.plazo, vv.fecha FROM valesvirtuales vv, clientes d WHERE d.idcliente = vv.iddist AND vv.fecha BETWEEN '{0}' AND '{1}'", DateFormat(fecha1.Value), DateFormat(fecha2.Value));

            dgvvalesvirtuales.DataSource = lDataAccess.Llena_Tabla();


            for (int i = 0; i < dgvvalesvirtuales.Rows.Count - 1; i++)
            {
                if (dgvvalesvirtuales[3, i].Value.ToString() == "P")
                {
                    dgvvalesvirtuales[3, i].Value = "CANJEADO";
                }
                else
                {
                    dgvvalesvirtuales[3, i].Value = "NO CANJEADO";
                }

                if (dgvvalesvirtuales[5, i].Value.ToString() == "0")
                {
                    dgvvalesvirtuales[3, i].Value = "NO ESPECIFICADO";
                }
            }
            decimal totalmonto = 0;
           
            for (int i = 0; i < dgvvalesvirtuales.Rows.Count - 1; i++)
            {
                totalmonto += Convert.ToDecimal(dgvvalesvirtuales[4, i].Value);
                
            }
            lbltotal.Text = totalmonto.ToString("C");
            lblvales.Text = (dgvvalesvirtuales.Rows.Count - 1).ToString();

        }

        private void ValesVirtualesGenerados_Load(object sender, EventArgs e)
        {

        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            FormValesVirtuales formValesVirtuales = new FormValesVirtuales();

            for (int i = 0; i < dgvvalesvirtuales.Rows.Count - 1; i++)
            {
                DatosValeVirtuales datosValeVirtuales = new DatosValeVirtuales();

                datosValeVirtuales.folio = Convert.ToInt32(dgvvalesvirtuales[0, i].Value);
                datosValeVirtuales.nombrecliente = dgvvalesvirtuales[1, i].Value.ToString();
                datosValeVirtuales.dist = dgvvalesvirtuales[2, i].Value.ToString();
                datosValeVirtuales.status = dgvvalesvirtuales[3, i].Value.ToString();
                datosValeVirtuales.monto = Convert.ToDecimal(dgvvalesvirtuales[4, i].Value);
                datosValeVirtuales.plazo = dgvvalesvirtuales[5, i].Value.ToString();
                datosValeVirtuales.fecha = Convert.ToDateTime(dgvvalesvirtuales[6, i].Value);
                datosValeVirtuales.total = lbltotal.Text;
                datosValeVirtuales.conteovales = lblvales.Text;
                datosValeVirtuales.fechaini = Convert.ToDateTime(DateFormat(fecha1.Value));
                datosValeVirtuales.fechafin = Convert.ToDateTime(DateFormat(fecha2.Value));

                formValesVirtuales.datosValesVirtuales.Add(datosValeVirtuales);


            }
            formValesVirtuales.Show();

        }
    }
}
