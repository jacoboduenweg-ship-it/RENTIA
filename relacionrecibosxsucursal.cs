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
    public partial class relacionrecibosxsucursal : Form
    {
        public List<datosrelacionxsucursal> datosRelacionReporte = new List<datosrelacionxsucursal>();
        public relacionrecibosxsucursal()
        {
            InitializeComponent();
        }

        private void relacionrecibosxsucursal_Load(object sender, EventArgs e)
        {

       
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
            System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings();

            ps.Margins = new System.Drawing.Printing.Margins(35, 35, 35, 35);
            reportViewer1.SetPageSettings(ps);
        }

        private void relacionrecibosxsucursal_Load_1(object sender, EventArgs e)
        {

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", datosRelacionReporte));


            reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
        }
    }
}
