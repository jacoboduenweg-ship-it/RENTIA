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
    public partial class Form13 : Form
    {
        public List<Datosbonos> datosbonos = new List<Datosbonos>();
        public List<Datosbonosasignados> bonosasignados = new List<Datosbonosasignados>();
        public List<Datosbonoscanjedos> bonoscanjedos = new List<Datosbonoscanjedos>();
        public List<Datosbonosgenerales> datosbonosgen = new List<Datosbonosgenerales>();
        public Form13()
        {
            InitializeComponent();
        }

        private void Form13_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet0", datosbonos));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", datosbonosgen));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet2", bonosasignados));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet3", bonoscanjedos));
            this.reportViewer1.RefreshReport();
        }

        private void ReportViewer1_Load(object sender, EventArgs e)
        {
            System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings();
            //ps.Landscape = true;
            ps.Margins = new System.Drawing.Printing.Margins(10, 10, 10, 10);
            reportViewer1.SetPageSettings(ps);
        }
    }
}
