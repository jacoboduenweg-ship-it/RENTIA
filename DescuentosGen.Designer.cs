namespace ValesOro
{
    partial class DescuentosGen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DescuentosGen));
            this.lbltotal = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdbporcentaje = new System.Windows.Forms.RadioButton();
            this.rdbcantidad = new System.Windows.Forms.RadioButton();
            this.txtporcentaje2 = new System.Windows.Forms.TextBox();
            this.txtcantidad2 = new System.Windows.Forms.TextBox();
            this.simpleButton7 = new DevExpress.XtraEditors.SimpleButton();
            this.dgvpagos = new System.Windows.Forms.DataGridView();
            this.simpleButton6 = new DevExpress.XtraEditors.SimpleButton();
            this.label6 = new System.Windows.Forms.Label();
            this.txtpagare = new System.Windows.Forms.TextBox();
            this.simpleButton4 = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton5 = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.dgvllenartabla = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.chksindesc = new System.Windows.Forms.CheckBox();
            this.chkvalevirtual = new System.Windows.Forms.CheckBox();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpagos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvllenartabla)).BeginInit();
            this.SuspendLayout();
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Location = new System.Drawing.Point(511, 349);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(10, 13);
            this.lbltotal.TabIndex = 39;
            this.lbltotal.Text = " ";
            this.lbltotal.Click += new System.EventHandler(this.Lbltotal_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(471, 349);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 13);
            this.label7.TabIndex = 38;
            this.label7.Text = "Total:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdbporcentaje);
            this.groupBox2.Controls.Add(this.rdbcantidad);
            this.groupBox2.Controls.Add(this.txtporcentaje2);
            this.groupBox2.Controls.Add(this.txtcantidad2);
            this.groupBox2.Location = new System.Drawing.Point(16, 349);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(215, 81);
            this.groupBox2.TabIndex = 37;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Descuento";
            // 
            // rdbporcentaje
            // 
            this.rdbporcentaje.AutoSize = true;
            this.rdbporcentaje.Location = new System.Drawing.Point(7, 45);
            this.rdbporcentaje.Name = "rdbporcentaje";
            this.rdbporcentaje.Size = new System.Drawing.Size(76, 17);
            this.rdbporcentaje.TabIndex = 18;
            this.rdbporcentaje.TabStop = true;
            this.rdbporcentaje.Text = "Porcentaje";
            this.rdbporcentaje.UseVisualStyleBackColor = true;
            this.rdbporcentaje.CheckedChanged += new System.EventHandler(this.Rdbporcentaje_CheckedChanged);
            // 
            // rdbcantidad
            // 
            this.rdbcantidad.AutoSize = true;
            this.rdbcantidad.Location = new System.Drawing.Point(7, 21);
            this.rdbcantidad.Name = "rdbcantidad";
            this.rdbcantidad.Size = new System.Drawing.Size(67, 17);
            this.rdbcantidad.TabIndex = 17;
            this.rdbcantidad.TabStop = true;
            this.rdbcantidad.Text = "Cantidad";
            this.rdbcantidad.UseVisualStyleBackColor = true;
            this.rdbcantidad.CheckedChanged += new System.EventHandler(this.Rdbcantidad_CheckedChanged);
            // 
            // txtporcentaje2
            // 
            this.txtporcentaje2.Enabled = false;
            this.txtporcentaje2.Location = new System.Drawing.Point(109, 45);
            this.txtporcentaje2.Name = "txtporcentaje2";
            this.txtporcentaje2.Size = new System.Drawing.Size(100, 20);
            this.txtporcentaje2.TabIndex = 16;
            // 
            // txtcantidad2
            // 
            this.txtcantidad2.Enabled = false;
            this.txtcantidad2.Location = new System.Drawing.Point(109, 18);
            this.txtcantidad2.Name = "txtcantidad2";
            this.txtcantidad2.Size = new System.Drawing.Size(100, 20);
            this.txtcantidad2.TabIndex = 15;
            // 
            // simpleButton7
            // 
            this.simpleButton7.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton7.ImageOptions.Image")));
            this.simpleButton7.Location = new System.Drawing.Point(240, 369);
            this.simpleButton7.Name = "simpleButton7";
            this.simpleButton7.Size = new System.Drawing.Size(121, 45);
            this.simpleButton7.TabIndex = 36;
            this.simpleButton7.Text = "Aplicar Desc.";
            this.simpleButton7.Click += new System.EventHandler(this.SimpleButton7_Click_1);
            // 
            // dgvpagos
            // 
            this.dgvpagos.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvpagos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpagos.Location = new System.Drawing.Point(16, 62);
            this.dgvpagos.Name = "dgvpagos";
            this.dgvpagos.Size = new System.Drawing.Size(727, 268);
            this.dgvpagos.TabIndex = 35;
            // 
            // simpleButton6
            // 
            this.simpleButton6.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton6.ImageOptions.Image")));
            this.simpleButton6.Location = new System.Drawing.Point(631, 12);
            this.simpleButton6.Name = "simpleButton6";
            this.simpleButton6.Size = new System.Drawing.Size(110, 42);
            this.simpleButton6.TabIndex = 34;
            this.simpleButton6.Text = "Buscar";
            this.simpleButton6.Click += new System.EventHandler(this.SimpleButton6_Click_1);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 26);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 13);
            this.label6.TabIndex = 33;
            this.label6.Text = "Num. Pagare";
            // 
            // txtpagare
            // 
            this.txtpagare.Location = new System.Drawing.Point(88, 23);
            this.txtpagare.Name = "txtpagare";
            this.txtpagare.Size = new System.Drawing.Size(100, 20);
            this.txtpagare.TabIndex = 32;
            // 
            // simpleButton4
            // 
            this.simpleButton4.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton4.ImageOptions.Image")));
            this.simpleButton4.Location = new System.Drawing.Point(547, 366);
            this.simpleButton4.Name = "simpleButton4";
            this.simpleButton4.Size = new System.Drawing.Size(94, 45);
            this.simpleButton4.TabIndex = 31;
            this.simpleButton4.Text = "Aceptar";
            this.simpleButton4.Click += new System.EventHandler(this.SimpleButton4_Click_1);
            // 
            // simpleButton5
            // 
            this.simpleButton5.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton5.ImageOptions.Image")));
            this.simpleButton5.Location = new System.Drawing.Point(647, 365);
            this.simpleButton5.Name = "simpleButton5";
            this.simpleButton5.Size = new System.Drawing.Size(94, 46);
            this.simpleButton5.TabIndex = 30;
            this.simpleButton5.Text = "Cancelar";
            this.simpleButton5.Click += new System.EventHandler(this.SimpleButton5_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(367, 370);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(101, 45);
            this.simpleButton1.TabIndex = 40;
            this.simpleButton1.Text = "Recibo";
            this.simpleButton1.Click += new System.EventHandler(this.SimpleButton1_Click);
            // 
            // dgvllenartabla
            // 
            this.dgvllenartabla.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvllenartabla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvllenartabla.Location = new System.Drawing.Point(296, 62);
            this.dgvllenartabla.Name = "dgvllenartabla";
            this.dgvllenartabla.Size = new System.Drawing.Size(209, 268);
            this.dgvllenartabla.TabIndex = 41;
            this.dgvllenartabla.Visible = false;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(204, 22);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(251, 21);
            this.comboBox1.TabIndex = 42;
            // 
            // chksindesc
            // 
            this.chksindesc.AutoSize = true;
            this.chksindesc.Location = new System.Drawing.Point(474, 12);
            this.chksindesc.Name = "chksindesc";
            this.chksindesc.Size = new System.Drawing.Size(107, 17);
            this.chksindesc.TabIndex = 43;
            this.chksindesc.Text = "Quitar descuento";
            this.chksindesc.UseVisualStyleBackColor = true;
            this.chksindesc.CheckedChanged += new System.EventHandler(this.Chksindesc_CheckedChanged);
            // 
            // chkvalevirtual
            // 
            this.chkvalevirtual.AutoSize = true;
            this.chkvalevirtual.Location = new System.Drawing.Point(474, 35);
            this.chkvalevirtual.Name = "chkvalevirtual";
            this.chkvalevirtual.Size = new System.Drawing.Size(102, 17);
            this.chkvalevirtual.TabIndex = 44;
            this.chkvalevirtual.Text = "Vale electronico";
            this.chkvalevirtual.UseVisualStyleBackColor = true;
            // 
            // DescuentosGen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(759, 439);
            this.Controls.Add(this.chkvalevirtual);
            this.Controls.Add(this.chksindesc);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.dgvllenartabla);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.simpleButton7);
            this.Controls.Add(this.dgvpagos);
            this.Controls.Add(this.simpleButton6);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtpagare);
            this.Controls.Add(this.simpleButton4);
            this.Controls.Add(this.simpleButton5);
            this.Name = "DescuentosGen";
            this.Text = "DescuentosGen";
            this.Load += new System.EventHandler(this.DescuentosGen_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpagos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvllenartabla)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdbporcentaje;
        private System.Windows.Forms.RadioButton rdbcantidad;
        private System.Windows.Forms.TextBox txtporcentaje2;
        private System.Windows.Forms.TextBox txtcantidad2;
        private DevExpress.XtraEditors.SimpleButton simpleButton7;
        private System.Windows.Forms.DataGridView dgvpagos;
        private DevExpress.XtraEditors.SimpleButton simpleButton6;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtpagare;
        private DevExpress.XtraEditors.SimpleButton simpleButton4;
        private DevExpress.XtraEditors.SimpleButton simpleButton5;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.DataGridView dgvllenartabla;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.CheckBox chksindesc;
        private System.Windows.Forms.CheckBox chkvalevirtual;
    }
}