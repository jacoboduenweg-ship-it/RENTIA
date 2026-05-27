namespace ValesOro
{
    partial class RelacionRecibosDist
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RelacionRecibosDist));
            this.dgvrelacion = new System.Windows.Forms.DataGridView();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.fechafin = new System.Windows.Forms.DateTimePicker();
            this.fechaini = new System.Windows.Forms.DateTimePicker();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnreporte = new DevExpress.XtraEditors.SimpleButton();
            this.lbltotal = new System.Windows.Forms.Label();
            this.Total = new System.Windows.Forms.Label();
            this.lbldescuento = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblcomision = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblinteres = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lblcapital = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lblintmora = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvrelacion)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvrelacion
            // 
            this.dgvrelacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvrelacion.Location = new System.Drawing.Point(10, 59);
            this.dgvrelacion.Name = "dgvrelacion";
            this.dgvrelacion.Size = new System.Drawing.Size(775, 239);
            this.dgvrelacion.TabIndex = 0;
            // 
            // btnGuardar
            // 
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(692, 11);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(96, 42);
            this.btnGuardar.TabIndex = 18;
            this.btnGuardar.Text = "Buscar";
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(214, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 17;
            this.label2.Text = "Fecha Final";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 16;
            this.label1.Text = "Fecha Inicial";
            // 
            // fechafin
            // 
            this.fechafin.Location = new System.Drawing.Point(217, 29);
            this.fechafin.Name = "fechafin";
            this.fechafin.Size = new System.Drawing.Size(192, 20);
            this.fechafin.TabIndex = 15;
            // 
            // fechaini
            // 
            this.fechaini.Location = new System.Drawing.Point(10, 30);
            this.fechaini.Name = "fechaini";
            this.fechaini.Size = new System.Drawing.Size(192, 20);
            this.fechaini.TabIndex = 14;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(425, 30);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(233, 21);
            this.comboBox1.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(422, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 13);
            this.label3.TabIndex = 20;
            this.label3.Text = "Distribuidores";
            // 
            // btnreporte
            // 
            this.btnreporte.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnreporte.ImageOptions.Image")));
            this.btnreporte.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnreporte.Location = new System.Drawing.Point(634, 306);
            this.btnreporte.Name = "btnreporte";
            this.btnreporte.Size = new System.Drawing.Size(151, 42);
            this.btnreporte.TabIndex = 21;
            this.btnreporte.Text = "Generar Reporte";
            this.btnreporte.Click += new System.EventHandler(this.Btnreporte_Click);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Location = new System.Drawing.Point(196, 369);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(10, 13);
            this.lbltotal.TabIndex = 24;
            this.lbltotal.Text = " ";
            // 
            // Total
            // 
            this.Total.AutoSize = true;
            this.Total.Location = new System.Drawing.Point(156, 369);
            this.Total.Name = "Total";
            this.Total.Size = new System.Drawing.Size(34, 13);
            this.Total.TabIndex = 25;
            this.Total.Text = "Total:";
            // 
            // lbldescuento
            // 
            this.lbldescuento.AutoSize = true;
            this.lbldescuento.Location = new System.Drawing.Point(80, 369);
            this.lbldescuento.Name = "lbldescuento";
            this.lbldescuento.Size = new System.Drawing.Size(10, 13);
            this.lbldescuento.TabIndex = 26;
            this.lbldescuento.Text = " ";
            this.lbldescuento.Click += new System.EventHandler(this.Lbldescuento_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 369);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 13);
            this.label9.TabIndex = 27;
            this.label9.Text = "Descuento:";
            // 
            // lblcomision
            // 
            this.lblcomision.AutoSize = true;
            this.lblcomision.Location = new System.Drawing.Point(318, 320);
            this.lblcomision.Name = "lblcomision";
            this.lblcomision.Size = new System.Drawing.Size(10, 13);
            this.lblcomision.TabIndex = 28;
            this.lblcomision.Text = " ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(260, 320);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(52, 13);
            this.label11.TabIndex = 29;
            this.label11.Text = "Comision:";
            // 
            // lblinteres
            // 
            this.lblinteres.AutoSize = true;
            this.lblinteres.Location = new System.Drawing.Point(184, 320);
            this.lblinteres.Name = "lblinteres";
            this.lblinteres.Size = new System.Drawing.Size(10, 13);
            this.lblinteres.TabIndex = 30;
            this.lblinteres.Text = " ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(136, 320);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(42, 13);
            this.label13.TabIndex = 31;
            this.label13.Text = "Interes:";
            // 
            // lblcapital
            // 
            this.lblcapital.AutoSize = true;
            this.lblcapital.Location = new System.Drawing.Point(60, 320);
            this.lblcapital.Name = "lblcapital";
            this.lblcapital.Size = new System.Drawing.Size(10, 13);
            this.lblcapital.TabIndex = 32;
            this.lblcapital.Text = " ";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(12, 320);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(42, 13);
            this.label15.TabIndex = 33;
            this.label15.Text = "Capital:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(394, 320);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(52, 13);
            this.label16.TabIndex = 35;
            this.label16.Text = "Int. Mora:";
            // 
            // lblintmora
            // 
            this.lblintmora.AutoSize = true;
            this.lblintmora.Location = new System.Drawing.Point(452, 320);
            this.lblintmora.Name = "lblintmora";
            this.lblintmora.Size = new System.Drawing.Size(10, 13);
            this.lblintmora.TabIndex = 34;
            this.lblintmora.Text = " ";
            // 
            // RelacionRecibosDist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.lblintmora);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.lblcapital);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.lblinteres);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.lblcomision);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lbldescuento);
            this.Controls.Add(this.Total);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.btnreporte);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fechafin);
            this.Controls.Add(this.fechaini);
            this.Controls.Add(this.dgvrelacion);
            this.Name = "RelacionRecibosDist";
            this.Text = "RelacionRecibosDist";
            this.Load += new System.EventHandler(this.RelacionRecibosDist_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvrelacion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvrelacion;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker fechafin;
        private System.Windows.Forms.DateTimePicker fechaini;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label3;
        private DevExpress.XtraEditors.SimpleButton btnreporte;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label Total;
        private System.Windows.Forms.Label lbldescuento;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblcomision;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblinteres;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblcapital;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lblintmora;
    }
}