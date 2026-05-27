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
    public partial class ReporteResumenDist : Form
    {
        public List<DatosResumenDist> datosresumnedist = new List<DatosResumenDist>();
        public ReporteResumenDist()
        {
            InitializeComponent();
        }

        private void ReporteResumenDist_Load(object sender, EventArgs e)
        {

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet0", datosresumnedist));


            this.reportViewer1.RefreshReport();
        }

        private void ReportViewer1_Load(object sender, EventArgs e)
        {
            System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings();
         
            ps.Margins = new System.Drawing.Printing.Margins(35, 35, 35, 35);
            reportViewer1.SetPageSettings(ps);
        }
    }
}
