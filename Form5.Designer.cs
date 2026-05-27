namespace ValesOro
{
	partial class Form5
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
			this.datospmoraBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.datosppmoraBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.datospenalizacionBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.datosgeneralesBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
			((System.ComponentModel.ISupportInitialize)(this.datospmoraBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.datosppmoraBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.datospenalizacionBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.datosgeneralesBindingSource)).BeginInit();
			this.SuspendLayout();
			// 
			// datospmoraBindingSource
			// 
			this.datospmoraBindingSource.DataMember = "datospmora";
			// 
			// datosppmoraBindingSource
			// 
			this.datosppmoraBindingSource.DataMember = "datosppmora";
			// 
			// datospenalizacionBindingSource
			// 
			this.datospenalizacionBindingSource.DataMember = "datospenalizacion";
			// 
			// datosgeneralesBindingSource
			// 
			this.datosgeneralesBindingSource.DataMember = "datosgenerales";
			// 
			// reportViewer1
			// 
			this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
			reportDataSource1.Name = "DataSet4";
			reportDataSource1.Value = this.datospmoraBindingSource;
			reportDataSource2.Name = "DataSet5";
			reportDataSource2.Value = this.datosppmoraBindingSource;
			reportDataSource3.Name = "DataSet7";
			reportDataSource3.Value = this.datospenalizacionBindingSource;
			reportDataSource4.Name = "DataSet8";
			reportDataSource4.Value = this.datosgeneralesBindingSource;
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource3);
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource4);
			this.reportViewer1.LocalReport.ReportEmbeddedResource = "ValesOro.Report4.rdlc";
			this.reportViewer1.Location = new System.Drawing.Point(0, 0);
			this.reportViewer1.Name = "reportViewer1";
			//this.reportViewer1.ServerReport.BearerToken = null;
			this.reportViewer1.Size = new System.Drawing.Size(800, 450);
			this.reportViewer1.TabIndex = 0;
			this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
			// 
			// Form5
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.reportViewer1);
			this.Name = "Form5";
			this.Text = "Form5";
			this.Load += new System.EventHandler(this.Form5_Load);
			((System.ComponentModel.ISupportInitialize)(this.datospmoraBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.datosppmoraBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.datospenalizacionBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.datosgeneralesBindingSource)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
		private System.Windows.Forms.BindingSource datospmoraBindingSource;
		private System.Windows.Forms.BindingSource datospenalizacionBindingSource;
		private System.Windows.Forms.BindingSource datosgeneralesBindingSource;
		private System.Windows.Forms.BindingSource datosppmoraBindingSource;
	}
}