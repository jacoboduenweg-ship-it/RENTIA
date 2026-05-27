namespace ValesOro
{
	partial class Form3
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
			Microsoft.Reporting.WinForms.ReportDataSource reportDataSource4 = new Microsoft.Reporting.WinForms.ReportDataSource();
			this.datospotorgadosBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.datosppersonalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.datoscomisionBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.datosgeneralesBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
			((System.ComponentModel.ISupportInitialize)(this.datospotorgadosBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.datosppersonalesBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.datoscomisionBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.datosgeneralesBindingSource)).BeginInit();
			this.SuspendLayout();
			// 
			// datospotorgadosBindingSource
			// 
			this.datospotorgadosBindingSource.DataMember = "datospotorgados";
			// 
			// datosppersonalesBindingSource
			// 
			this.datosppersonalesBindingSource.DataMember = "datosppersonales";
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
			reportDataSource2.Name = "DataSet3";
			reportDataSource2.Value = this.datosppersonalesBindingSource;
			reportDataSource3.Name = "DataSet6";
			reportDataSource3.Value = this.datoscomisionBindingSource;
			reportDataSource4.Name = "DataSet8";
			reportDataSource4.Value = this.datosgeneralesBindingSource;
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource3);
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource4);
			this.reportViewer1.LocalReport.ReportEmbeddedResource = "ValesOro.Report2.rdlc";
			this.reportViewer1.Location = new System.Drawing.Point(0, 0);
			this.reportViewer1.Name = "reportViewer1";
			//this.reportViewer1.ServerReport.BearerToken = null;
			this.reportViewer1.Size = new System.Drawing.Size(800, 450);
			this.reportViewer1.TabIndex = 0;
			this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
			// 
			// Form3
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.reportViewer1);
			this.Name = "Form3";
			this.Text = "Form3";
			this.Load += new System.EventHandler(this.Form3_Load);
			((System.ComponentModel.ISupportInitialize)(this.datospotorgadosBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.datosppersonalesBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.datoscomisionBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.datosgeneralesBindingSource)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
		private System.Windows.Forms.BindingSource datospotorgadosBindingSource;
		private System.Windows.Forms.BindingSource datosppersonalesBindingSource;
		private System.Windows.Forms.BindingSource datoscomisionBindingSource;
		private System.Windows.Forms.BindingSource datosgeneralesBindingSource;
	}
}