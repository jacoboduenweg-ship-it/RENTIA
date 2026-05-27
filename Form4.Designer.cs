namespace ValesOro
{
	partial class Form4
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource3 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.datospotorgadosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.datoscomisionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.datosgeneralesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pagaresperiodosTableAdapter1 = new ValesOro.dsDatosTableAdapters.pagaresperiodosTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.datospotorgadosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datoscomisionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datosgeneralesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // datospotorgadosBindingSource
            // 
            this.datospotorgadosBindingSource.DataMember = "datospotorgados";
            // 
            // datoscomisionBindingSource
            // 
            this.datoscomisionBindingSource.DataMember = "datoscomision";
            // 
            // datosgeneralesBindingSource
            // 
            this.datosgeneralesBindingSource.DataMember = "datosgenerales";
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet2";
            reportDataSource1.Value = this.datospotorgadosBindingSource;
            reportDataSource2.Name = "DataSet6";
            reportDataSource2.Value = this.datoscomisionBindingSource;
            reportDataSource3.Name = "DataSet8";
            reportDataSource3.Value = this.datosgeneralesBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource3);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "ValesOro.Report3.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(600, 366);
            this.reportViewer1.TabIndex = 3;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // pagaresperiodosTableAdapter1
            // 
            this.pagaresperiodosTableAdapter1.ClearBeforeFill = true;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.reportViewer1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form4";
            this.Text = "Form4";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.datospotorgadosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datoscomisionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datosgeneralesBindingSource)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion

		private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
		private System.Windows.Forms.BindingSource datospotorgadosBindingSource;
		private System.Windows.Forms.BindingSource datoscomisionBindingSource;
		private System.Windows.Forms.BindingSource datosgeneralesBindingSource;
        private dsDatosTableAdapters.pagaresperiodosTableAdapter pagaresperiodosTableAdapter1;
    }
}