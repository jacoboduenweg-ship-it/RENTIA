namespace ValesOro
{
	partial class FormRecibos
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
			this.datospotorgadosBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.datosgeneralesBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
			((System.ComponentModel.ISupportInitialize)(this.datospotorgadosBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.datosgeneralesBindingSource)).BeginInit();
			this.SuspendLayout();
			// 
			// datospotorgadosBindingSource
			// 
			this.datospotorgadosBindingSource.DataMember = "datospotorgados";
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
			reportDataSource2.Name = "DataSet8";
			reportDataSource2.Value = this.datosgeneralesBindingSource;
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
			this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
			this.reportViewer1.LocalReport.ReportEmbeddedResource = "ValesOro.Report10.rdlc";
			this.reportViewer1.Location = new System.Drawing.Point(0, 0);
			this.reportViewer1.Name = "reportViewer1";
			//this.reportViewer1.ServerReport.BearerToken = null;
			this.reportViewer1.Size = new System.Drawing.Size(800, 450);
			this.reportViewer1.TabIndex = 0;
			this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
			// 
			// FormRecibos
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.reportViewer1);
			this.Name = "FormRecibos";
			this.Text = "FormRecibos";
			this.Load += new System.EventHandler(this.FormRecibos_Load);
			((System.ComponentModel.ISupportInitialize)(this.datospotorgadosBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.datosgeneralesBindingSource)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
		private System.Windows.Forms.BindingSource datospotorgadosBindingSource;
		private System.Windows.Forms.BindingSource datosgeneralesBindingSource;
	}
}