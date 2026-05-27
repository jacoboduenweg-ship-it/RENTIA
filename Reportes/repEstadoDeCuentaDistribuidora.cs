using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace ValesOro.Reportes
{
    public partial class repEstadoDeCuentaDistribuidora : DevExpress.XtraReports.UI.XtraReport
    {
        public repEstadoDeCuentaDistribuidora()
        {
            InitializeComponent();
        }

        double grandTotal = 0;

        private void xrLabel15_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ((XRLabel)sender).Text = grandTotal.ToString("c2");
        }

        private void xrLabel_SummaryCalculated(object sender, TextFormatEventArgs e)
        {
            if (e.Value != null)
                grandTotal += Convert.ToDouble(e.Value);
        }
    }
}
