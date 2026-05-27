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
	public partial class Form2 : Form
	{
		public List<datospotorgados> datospotorgados = new List<datospotorgados>();
		public List<datosppersonales> datosppersonales = new List<datosppersonales>();
		public List<datospmora> datospmora = new List<datospmora>();
		public List<datosppmora> datosppmora = new List<datosppmora>();
		public List<datoscomision> datoscomision = new List<datoscomision>();
		public List<datospenalizacion> datospenalizacion = new List<datospenalizacion>();
		public List<datosgenerales> datosgenerales = new List<datosgenerales>();
		public Form2()
		{
			InitializeComponent();
		}

		private void Form2_Load(object sender, EventArgs e)
		{
			reportViewer1.LocalReport.DataSources.Clear();
			reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet2", datospotorgados));
			reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet3", datosppersonales));
			reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet4", datospmora));
			reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet5", datosppmora));
			reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet6", datoscomision));
			reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet7", datospenalizacion));
			reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet8", datosgenerales));

			this.reportViewer1.RefreshReport();
		}

		private void reportViewer1_Load(object sender, EventArgs e)
		{
			System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings();
			ps.Landscape = true;
			ps.Margins = new System.Drawing.Printing.Margins(35, 35, 35, 35);
			reportViewer1.SetPageSettings(ps);
		}
	}
}
