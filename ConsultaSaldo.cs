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
    public partial class ConsultaSaldo : Common
    {
        public ConsultaSaldo()
        {
            InitializeComponent();
        }

        private void ConsultaSaldo_Load(object sender, EventArgs e)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Num. Distribuidor", typeof(int));
            table.Columns.Add("Nombre", typeof(string));
            table.Columns.Add("Credito Disponible", typeof(string));
            table.Columns.Add("Status", typeof(string));



            lDataAccess.SQL = "SELECT  numdistribuidor ," +
                "RTRIM(nombre1) nombre1, " +
                "RTRIM(nombre2) nombre2, " +
                "RTRIM(appaterno) appaterno, " +
                "RTRIM(apmaterno) apmaterno " +
                "FROM clientes WHERE tipocliente = 'D' AND idcliente <> 8";
            GCsaldos.DataSource = lDataAccess.Llena_Tabla();
        
            for (int i = 0; i < gdSaldos.DataRowCount; i++)
            {

                lDataAccess.SQL = String.Format(" SELECT numdistribuidor ," +
                 "RTRIM(nombre1) nombre1, " +
                "RTRIM(nombre2) nombre2, " +
                "RTRIM(appaterno) appaterno, " +
                "RTRIM(apmaterno) apmaterno, " +
                "ISNULL(dbo.f_CreditoDisponible({0}), 0) creditodisponible, " +
                "RTRIM(status) status " +
                "FROM clientes " +
                "WHERE tipocliente = 'D' AND numdistribuidor = {0}",
                    gdSaldos.GetRowCellValue(i, "numdistribuidor").ToString()
                 
                    );

                lDataAccess.Buscar_Primero();
                string status = "";

                if (lDataAccess.Renglon["status"].ToString() == "S")
                {
                    status = "ACTIVA";
                }
                else
                {
                    status = "BLOQUEADA";
                }

                table.Rows.Add(lDataAccess.Renglon["numdistribuidor"].ToString(), lDataAccess.Renglon["nombre1"].ToString() + " " + lDataAccess.Renglon["nombre2"].ToString() + " " + lDataAccess.Renglon["appaterno"].ToString() + " " + lDataAccess.Renglon["apmaterno"].ToString(), Convert.ToDecimal(lDataAccess.Renglon["creditodisponible"].ToString()).ToString("C2"), status);
                gcsaldos2.DataSource = table;
                gdsaldos2.Columns[0].Width = 25;
                gdsaldos2.Columns[2].Width = 30;
            }


        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
