using CorteCaja;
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
	public partial class FormRecibos : Form
	{
		public List<datospotorgados> datospotorgados = new List<datospotorgados>();
		public List<datosgenerales> datosgenerales = new List<datosgenerales>();
        public List<datosppersonales> datosppersonales = new List<datosppersonales>(); 
		public FormRecibos()
		{
			InitializeComponent();
		}

		private void FormRecibos_Load(object sender, EventArgs e)
		{
			reportViewer1.LocalReport.DataSources.Clear();
			reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet2", datospotorgados));
			reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet8", datosgenerales));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet3", datosppersonales));

			this.reportViewer1.RefreshReport();
		}

		private void reportViewer1_Load(object sender, EventArgs e)
		{
			System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings();
			ps.Margins = new System.Drawing.Printing.Margins(0, 0, 35, 0);

			reportViewer1.SetPageSettings(ps);
		}
	}
}
