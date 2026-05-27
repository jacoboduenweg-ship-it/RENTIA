using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v2;
using Google.Apis.Drive.v2.Data;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace ValesOro
{
    public partial class Excel : Common
    {

    

     
        public Excel()
        {
            InitializeComponent();
        }

        private void Excel_Load(object sender, EventArgs e)
        {
           
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
     

        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {
            //try
            //{ 

            lDataAccess.SQL = String.Format("SELECT p.fecha, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar), pp.montoprestamo, " +
                           "ISNULL(RTRIM(c.nombre1), '') + ' ' + ISNULL(RTRIM(c.nombre2), '') + ' ' + ISNULL(RTRIM(c.appaterno), '') + ' ' + ISNULL(RTRIM(c.apmaterno), '') Nombre, " +
                           "RTRIM(s.serie) + CAST(p.numpagare AS varchar) numpagare, ROUND(pp.montoprestamototal, 0), pp.numquincenas, " +
                           "ROUND(pp.pago, 2), d.numdistribuidor, pp.fecha " +
                           "FROM pagares p, vales v, clientes c, " +
                           "pagaresperiodos pp, clientes d, " +
                           "sucursales s  " +
                           "WHERE p.idcliente = c.idcliente " +
                           "AND p.idsucursal = s.idsucursal " +
                           "AND pp.numpago = 1 " +
                           "AND v.idcliente = d.idcliente " +
                           "AND v.idpagare = p.idpagare  " +
                           "AND p.idpagare = pp.idpagare " +
                           "AND p.fecha >= '{0}' " +
                           "AND p.fecha < '{1}' " +
                           "AND p.tipopagare IS NULL " +
                           "GROUP BY p.fecha, v.folio, pp.montoprestamo, " +
                           "c.nombre1, c.nombre2, c.appaterno, c.apmaterno, " +
                           "p.numpagare, pp.montoprestamototal, " +
                           "pp.numquincenas, p.status, d.numdistribuidor, " +
                           "pp.fecha, pp.pago, s.serie,  p.tipopagare  " +
                           "UNION " +
                           "SELECT p.fecha, ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar), pp.montoprestamo, " +
                           "ISNULL(RTRIM(c.nombre1), '') + ' ' + ISNULL(RTRIM(c.nombre2), '') + ' ' + " +
                           "ISNULL(RTRIM(c.appaterno), '') + ' ' + ISNULL(RTRIM(c.apmaterno), '') Nombre, " +
                           "RTRIM(s.serie) + CAST(p.numpagare AS varchar) numpagare, ROUND(pp.montoprestamototal, 0), " +
                           "pp.numquincenas, ROUND(pp.pago, 2), d.numdistribuidor, pp.fecha FROM pagares p, " +
                           "valesvirtuales v, clientes c, pagaresperiodos pp, clientes d, sucursales s " +
                           "WHERE p.idcliente = c.idcliente " +
                           "AND p.idsucursal = s.idsucursal " +
                           "AND pp.numpago = 1 " +
                           "AND v.iddist = d.idcliente " +
                           "AND v.idpagare = p.idpagare " +
                           "AND p.idpagare = pp.idpagare " +
                           "AND p.fecha >= '{0}' " +
                           "AND p.fecha < '{1}' GROUP BY p.fecha, v.folio, pp.montoprestamo, c.nombre1, " +
                           "c.nombre2, c.appaterno, c.apmaterno, p.numpagare, pp.montoprestamototal, pp.numquincenas, p.status, " +
                           "d.numdistribuidor, pp.fecha, pp.pago, s.serie,  p.tipopagare ",
                           DateFormat(fecha1.Value), DateFormat(fecha2.Value.AddDays(1)));

            dgvinfo.DataSource = lDataAccess.Llena_Tabla();

            dgvinfo.Columns[0].HeaderText = "FECHA".ToString();
            dgvinfo.Columns[1].HeaderText = "VALE".ToString();
            dgvinfo.Columns[2].HeaderText = "MONTO PRESTADO".ToString();
            dgvinfo.Columns[3].HeaderText = "CLIENTE".ToString();
            dgvinfo.Columns[4].HeaderText = "PAGARE".ToString();
            dgvinfo.Columns[5].HeaderText = "TOTAL A PAGAR".ToString();
            dgvinfo.Columns[6].HeaderText = "QUINCENAS".ToString();
            dgvinfo.Columns[7].HeaderText = "PAGO".ToString();
            dgvinfo.Columns[8].HeaderText = "NUM. DISTRIBUIDORA".ToString();
            dgvinfo.Columns[9].HeaderText = "PRIMER PAGO".ToString();

            dgvinfo.Columns[0].DefaultCellStyle.Format = "yyyy/MM/dd";
            dgvinfo.Columns[2].DefaultCellStyle.Format = "C";
            dgvinfo.Columns[5].DefaultCellStyle.Format = "C";
            dgvinfo.Columns[8].DefaultCellStyle.Format = "yyyy/MM/dd";
            dgvinfo.Columns[9].DefaultCellStyle.Format = "C";

            dgvinfo.Sort(dgvinfo.Columns[8], ListSortDirection.Ascending);

            if (dgvinfo.DataSource != null)
            {
                SaveFileDialog fichero = new SaveFileDialog();
                fichero.Filter = "Excel (*.xls)|*.xls";
                if (fichero.ShowDialog() == DialogResult.OK)
                {
                    Microsoft.Office.Interop.Excel.Application aplicacion;
                    Microsoft.Office.Interop.Excel.Workbook libros_trabajo;
                    Microsoft.Office.Interop.Excel.Worksheet hoja_trabajo;
                    aplicacion = new Microsoft.Office.Interop.Excel.Application();
                    libros_trabajo = aplicacion.Workbooks.Add();
                    hoja_trabajo = (Microsoft.Office.Interop.Excel.Worksheet)libros_trabajo.Worksheets.get_Item(1);

                    //exportar cabeceras dgvLog
                    for (int i = 1; i <= this.dgvinfo.Columns.Count; i++)
                    {
                        hoja_trabajo.Cells[1, i] = this.dgvinfo.Columns[i - 1].HeaderText;
                    }

                    //Recorremos el DataGridView rellenando la hoja de trabajo con los datos
                    for (int i = 0; i < dgvinfo.Rows.Count - 1; i++)
                    {
                        for (int j = 0; j < dgvinfo.Columns.Count; j++)
                        {
                            hoja_trabajo.Cells[i + 2, j + 1] = dgvinfo.Rows[i].Cells[j].Value;
                        }
                    }

                    libros_trabajo.SaveAs(fichero.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal);
                    libros_trabajo.Close(true);
                    aplicacion.Quit();
                }
            }
                MessageBox.Show("Archivo generado con exito.");

        //}
        //    catch
        //    {
        //        MessageBox.Show("Error.");
        //    }

        }






       










    }
}
