namespace ValesOro
{
    partial class IngresosEgresos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IngresosEgresos));
            this.lblegresostotal = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvegresos = new System.Windows.Forms.DataGridView();
            this.lblingresostotal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnreporte = new DevExpress.XtraEditors.SimpleButton();
            this.dgvingresos = new System.Windows.Forms.DataGridView();
            this.fechafin = new System.Windows.Forms.DateTimePicker();
            this.fechaini = new System.Windows.Forms.DateTimePicker();
            this.btnbuscar = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvegresos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvingresos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblegresostotal
            // 
            this.lblegresostotal.AutoSize = true;
            this.lblegresostotal.Location = new System.Drawing.Point(602, 425);
            this.lblegresostotal.Name = "lblegresostotal";
            this.lblegresostotal.Size = new System.Drawing.Size(13, 13);
            this.lblegresostotal.TabIndex = 23;
            this.lblegresostotal.Text = "$";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(538, 425);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 13);
            this.label6.TabIndex = 22;
            this.label6.Text = "TOTAL:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 62);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 13);
            this.label4.TabIndex = 21;
            this.label4.Text = "INGRESOS";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 263);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 20;
            this.label3.Text = "EGRESOS";
            // 
            // dgvegresos
            // 
            this.dgvegresos.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvegresos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvegresos.Location = new System.Drawing.Point(12, 283);
            this.dgvegresos.Name = "dgvegresos";
            this.dgvegresos.Size = new System.Drawing.Size(697, 139);
            this.dgvegresos.TabIndex = 19;
            // 
            // lblingresostotal
            // 
            this.lblingresostotal.AutoSize = true;
            this.lblingresostotal.Location = new System.Drawing.Point(602, 226);
            this.lblingresostotal.Name = "lblingresostotal";
            this.lblingresostotal.Size = new System.Drawing.Size(13, 13);
            this.lblingresostotal.TabIndex = 18;
            this.lblingresostotal.Text = "$";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(538, 226);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "TOTAL:";
            // 
            // btnreporte
            // 
            this.btnreporte.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnreporte.ImageOptions.Image")));
            this.btnreporte.Location = new System.Drawing.Point(578, 446);
            this.btnreporte.Name = "btnreporte";
            this.btnreporte.Size = new System.Drawing.Size(131, 41);
            this.btnreporte.TabIndex = 16;
            this.btnreporte.Text = "Reporte";
            this.btnreporte.Click += new System.EventHandler(this.Btnreporte_Click);
            // 
            // dgvingresos
            // 
            this.dgvingresos.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvingresos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvingresos.Location = new System.Drawing.Point(12, 85);
            this.dgvingresos.Name = "dgvingresos";
            this.dgvingresos.Size = new System.Drawing.Size(697, 138);
            this.dgvingresos.TabIndex = 15;
            // 
            // fechafin
            // 
            this.fechafin.Location = new System.Drawing.Point(232, 14);
            this.fechafin.Name = "fechafin";
            this.fechafin.Size = new System.Drawing.Size(200, 20);
            this.fechafin.TabIndex = 14;
            // 
            // fechaini
            // 
            this.fechaini.Location = new System.Drawing.Point(12, 14);
            this.fechaini.Name = "fechaini";
            this.fechaini.Size = new System.Drawing.Size(200, 20);
            this.fechaini.TabIndex = 13;
            // 
            // btnbuscar
            // 
            this.btnbuscar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnbuscar.ImageOptions.Image")));
            this.btnbuscar.Location = new System.Drawing.Point(438, 7);
            this.btnbuscar.Name = "btnbuscar";
            this.btnbuscar.Size = new System.Drawing.Size(115, 41);
            this.btnbuscar.TabIndex = 12;
            this.btnbuscar.Text = "Buscar";
            this.btnbuscar.Click += new System.EventHandler(this.Btnbuscar_Click);
            // 
            // IngresosEgresos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(726, 499);
            this.Controls.Add(this.lblegresostotal);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvegresos);
            this.Controls.Add(this.lblingresostotal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnreporte);
            this.Controls.Add(this.dgvingresos);
            this.Controls.Add(this.fechafin);
            this.Controls.Add(this.fechaini);
            this.Controls.Add(this.btnbuscar);
            this.Name = "IngresosEgresos";
            this.Text = "IngresosEgresos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvegresos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvingresos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblegresostotal;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvegresos;
        private System.Windows.Forms.Label lblingresostotal;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.SimpleButton btnreporte;
        private System.Windows.Forms.DataGridView dgvingresos;
        private System.Windows.Forms.DateTimePicker fechafin;
        private System.Windows.Forms.DateTimePicker fechaini;
        private DevExpress.XtraEditors.SimpleButton btnbuscar;
    }
}