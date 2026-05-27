namespace ValesOro
{
    partial class ResumenDist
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ResumenDist));
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dgvtotalvales = new System.Windows.Forms.DataGridView();
            this.dgvrecibos = new System.Windows.Forms.DataGridView();
            this.RECIBOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PORCOMISION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PAGOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COMISION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pagototal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PORCENTAJE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.dgvvacia = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblpagado = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblporciento = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblcomision = new System.Windows.Forms.Label();
            this.lblrecibos = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvtotalvales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvrecibos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvvacia)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(13, 12);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(247, 21);
            this.comboBox1.TabIndex = 0;
            // 
            // dgvtotalvales
            // 
            this.dgvtotalvales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvtotalvales.Location = new System.Drawing.Point(13, 56);
            this.dgvtotalvales.Name = "dgvtotalvales";
            this.dgvtotalvales.Size = new System.Drawing.Size(437, 73);
            this.dgvtotalvales.TabIndex = 1;
            // 
            // dgvrecibos
            // 
            this.dgvrecibos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvrecibos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.RECIBOS,
            this.PORCOMISION,
            this.PAGOS,
            this.COMISION,
            this.pagototal,
            this.PORCENTAJE});
            this.dgvrecibos.Location = new System.Drawing.Point(15, 147);
            this.dgvrecibos.Name = "dgvrecibos";
            this.dgvrecibos.Size = new System.Drawing.Size(437, 197);
            this.dgvrecibos.TabIndex = 2;
            // 
            // RECIBOS
            // 
            this.RECIBOS.HeaderText = "NUM. RECIBOS";
            this.RECIBOS.Name = "RECIBOS";
            this.RECIBOS.ReadOnly = true;
            this.RECIBOS.Width = 80;
            // 
            // PORCOMISION
            // 
            this.PORCOMISION.HeaderText = "% COMISION";
            this.PORCOMISION.Name = "PORCOMISION";
            this.PORCOMISION.ReadOnly = true;
            this.PORCOMISION.Width = 80;
            // 
            // PAGOS
            // 
            this.PAGOS.HeaderText = "MONTOPAGOS";
            this.PAGOS.Name = "PAGOS";
            this.PAGOS.ReadOnly = true;
            // 
            // COMISION
            // 
            this.COMISION.HeaderText = "COMISION GANADA";
            this.COMISION.Name = "COMISION";
            this.COMISION.ReadOnly = true;
            this.COMISION.Width = 80;
            // 
            // pagototal
            // 
            this.pagototal.HeaderText = "PAGO TOTAL";
            this.pagototal.Name = "pagototal";
            // 
            // PORCENTAJE
            // 
            this.PORCENTAJE.HeaderText = "%";
            this.PORCENTAJE.Name = "PORCENTAJE";
            this.PORCENTAJE.ReadOnly = true;
            this.PORCENTAJE.Width = 50;
            // 
            // btnGuardar
            // 
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(354, 8);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(96, 42);
            this.btnGuardar.TabIndex = 14;
            this.btnGuardar.Text = "Buscar";
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton1.Location = new System.Drawing.Point(354, 359);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(96, 42);
            this.simpleButton1.TabIndex = 15;
            this.simpleButton1.Text = "Reporte";
            this.simpleButton1.Click += new System.EventHandler(this.SimpleButton1_Click);
            // 
            // dgvvacia
            // 
            this.dgvvacia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvvacia.Location = new System.Drawing.Point(288, 8);
            this.dgvvacia.Name = "dgvvacia";
            this.dgvvacia.Size = new System.Drawing.Size(48, 42);
            this.dgvvacia.TabIndex = 16;
            this.dgvvacia.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 359);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "Total Recibos:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(162, 359);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 18;
            this.label2.Text = "Total Pagado:";
            // 
            // lblpagado
            // 
            this.lblpagado.AutoSize = true;
            this.lblpagado.Location = new System.Drawing.Point(239, 359);
            this.lblpagado.Name = "lblpagado";
            this.lblpagado.Size = new System.Drawing.Size(35, 13);
            this.lblpagado.TabIndex = 19;
            this.lblpagado.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 388);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 13);
            this.label4.TabIndex = 20;
            this.label4.Text = "Total Comision:";
            // 
            // lblporciento
            // 
            this.lblporciento.AutoSize = true;
            this.lblporciento.Location = new System.Drawing.Point(210, 391);
            this.lblporciento.Name = "lblporciento";
            this.lblporciento.Size = new System.Drawing.Size(35, 13);
            this.lblporciento.TabIndex = 21;
            this.lblporciento.Text = "label5";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(162, 391);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 13);
            this.label6.TabIndex = 22;
            this.label6.Text = "Total %";
            // 
            // lblcomision
            // 
            this.lblcomision.AutoSize = true;
            this.lblcomision.Location = new System.Drawing.Point(97, 388);
            this.lblcomision.Name = "lblcomision";
            this.lblcomision.Size = new System.Drawing.Size(35, 13);
            this.lblcomision.TabIndex = 23;
            this.lblcomision.Text = "label7";
            // 
            // lblrecibos
            // 
            this.lblrecibos.AutoSize = true;
            this.lblrecibos.Location = new System.Drawing.Point(94, 359);
            this.lblrecibos.Name = "lblrecibos";
            this.lblrecibos.Size = new System.Drawing.Size(35, 13);
            this.lblrecibos.TabIndex = 24;
            this.lblrecibos.Text = "label8";
            // 
            // ResumenDist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(462, 413);
            this.Controls.Add(this.lblrecibos);
            this.Controls.Add(this.lblcomision);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblporciento);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblpagado);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvvacia);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.dgvrecibos);
            this.Controls.Add(this.dgvtotalvales);
            this.Controls.Add(this.comboBox1);
            this.Name = "ResumenDist";
            this.Text = "ResumenDist";
            this.Load += new System.EventHandler(this.ResumenDist_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvtotalvales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvrecibos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvvacia)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridView dgvtotalvales;
        private System.Windows.Forms.DataGridView dgvrecibos;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.DataGridView dgvvacia;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblpagado;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblporciento;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblcomision;
        private System.Windows.Forms.Label lblrecibos;
        private System.Windows.Forms.DataGridViewTextBoxColumn RECIBOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn PORCOMISION;
        private System.Windows.Forms.DataGridViewTextBoxColumn PAGOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn COMISION;
        private System.Windows.Forms.DataGridViewTextBoxColumn pagototal;
        private System.Windows.Forms.DataGridViewTextBoxColumn PORCENTAJE;
    }
}