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
    public partial class ReporteCaja : Form
    {
        public List<Datoscajas> datoscaja = new List<Datoscajas>();
        public List<datoscajaegreso> datoscajaegreso = new List<datoscajaegreso>();
        public ReporteCaja()
        {
            InitializeComponent();
        }

        private void ReporteCaja_Load(object sender, EventArgs e)
        {
            reportViewer2.LocalReport.DataSources.Clear();
            reportViewer2.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", datoscaja));
            reportViewer2.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet2", datoscajaegreso));


            reportViewer2.RefreshReport();
            this.reportViewer2.RefreshReport();
        }

        private void reportViewer2_Load(object sender, EventArgs e)
        {
            System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings();
            ps.Landscape = true;
            ps.Margins = new System.Drawing.Printing.Margins(35, 35, 35, 35);
            reportViewer2.SetPageSettings(ps);
        }
    }
}
