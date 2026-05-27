using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ValesOro
{
    public partial class Reporteador : Form
    {
        public Reporteador()
        {
            InitializeComponent();
        }

        public Reporteador(XtraReport xr)
        {
            InitializeComponent();
            docvReporteador.DocumentSource = xr;
            xr.CreateDocument();
        }
    }
}
