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
    public partial class FormValesDiaSucursales : Form
    {
        public List<valesdiariossucursaldomingo> datosValesdiarios = new List<valesdiariossucursaldomingo>();
        public List<valesdiariossucursaljardines> datossuc2 = new List<valesdiariossucursaljardines>();
        public List<valesdiriossucursalpopuar> datossuc3 = new List<valesdiriossucursalpopuar>();
        public List<valesdiariossucursalfidel> datossuc4 = new List<valesdiariossucursalfidel>();
        public List<valesdiariossucursalcarlos> datossuc5 = new List<valesdiariossucursalcarlos>();
        public List<valesdiariossucursalsantuario> datossuc6 = new List<valesdiariossucursalsantuario>();
        public List<valesdiariossucursalnazas> datossuc7 = new List<valesdiariossucursalnazas>();
        public List<DatosValesdiariosSucGenerales> datosgen = new List<DatosValesdiariosSucGenerales>();
        public FormValesDiaSucursales()
        {
            InitializeComponent();
        }

        private void FormValesDiaSucursales_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet0", datosValesdiarios));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", datossuc2));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet2", datossuc3));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet3", datossuc4));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet4", datossuc5));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet5", datossuc6));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet6", datossuc7));
            reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet7", datosgen));
           




            this.reportViewer1.RefreshReport();
        }

        private void ReportViewer1_Load(object sender, EventArgs e)
        {
            System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings();
            ps.Landscape = true;
            ps.Margins = new System.Drawing.Printing.Margins(35, 35, 35, 35);
            reportViewer1.SetPageSettings(ps);
        }
    }
}
