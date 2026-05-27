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
    public partial class ReportePEntregados : Form

    {
        public List<DatosPagareEntregados> datosPagareEntregados = new List<DatosPagareEntregados>();
        public ReportePEntregados()
        {
            InitializeComponent();
        }

        private void ReportePEntregados_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet0", datosPagareEntregados));


            reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
          
        }

        private void ReportViewer1_Load(object sender, EventArgs e)
        {
            System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings();
            ps.Landscape = true;
            ps.Margins = new System.Drawing.Printing.Margins(10, 10, 10, 10);
            reportViewer1.SetPageSettings(ps);
        }
    }
}
