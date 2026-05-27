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
    public partial class REPORTERelacionRecibosDist : Form
    {
        public List<DatosRelacionRecibosDist> datosrecibosdist = new List<DatosRelacionRecibosDist>();
        public REPORTERelacionRecibosDist()
        {
            InitializeComponent();
        }

        private void REPORTERelacionRecibosDist_Load(object sender, EventArgs e)
        {

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet0", datosrecibosdist));
            this.reportViewer1.RefreshReport();
        }

        private void ReportViewer1_Load(object sender, EventArgs e)
        {
            System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings();
            //ps.Landscape = true;
            ps.Margins = new System.Drawing.Printing.Margins(5, 5, 5, 5);
            reportViewer1.SetPageSettings(ps);
        }
    }
}
