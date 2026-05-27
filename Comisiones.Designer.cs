namespace ValesOro
{
    partial class Comisiones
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Comisiones));
            this.dgvcomisiones = new System.Windows.Forms.DataGridView();
            this.txtorden = new System.Windows.Forms.TextBox();
            this.txtini = new System.Windows.Forms.TextBox();
            this.txtfin = new System.Windows.Forms.TextBox();
            this.txttipo = new System.Windows.Forms.TextBox();
            this.txtcomision = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnreporte = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcomisiones)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvcomisiones
            // 
            this.dgvcomisiones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvcomisiones.Location = new System.Drawing.Point(12, 12);
            this.dgvcomisiones.Name = "dgvcomisiones";
            this.dgvcomisiones.ReadOnly = true;
            this.dgvcomisiones.Size = new System.Drawing.Size(449, 150);
            this.dgvcomisiones.TabIndex = 0;
            this.dgvcomisiones.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgvcomisiones_CellContentClick);
            this.dgvcomisiones.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgvcomisiones_CellDoubleClick);
            // 
            // txtorden
            // 
            this.txtorden.Location = new System.Drawing.Point(11, 220);
            this.txtorden.Name = "txtorden";
            this.txtorden.ReadOnly = true;
            this.txtorden.Size = new System.Drawing.Size(100, 20);
            this.txtorden.TabIndex = 1;
            // 
            // txtini
            // 
            this.txtini.Location = new System.Drawing.Point(117, 220);
            this.txtini.Name = "txtini";
            this.txtini.ReadOnly = true;
            this.txtini.Size = new System.Drawing.Size(100, 20);
            this.txtini.TabIndex = 2;
            // 
            // txtfin
            // 
            this.txtfin.Location = new System.Drawing.Point(223, 220);
            this.txtfin.Name = "txtfin";
            this.txtfin.ReadOnly = true;
            this.txtfin.Size = new System.Drawing.Size(100, 20);
            this.txtfin.TabIndex = 3;
            // 
            // txttipo
            // 
            this.txttipo.Location = new System.Drawing.Point(11, 278);
            this.txttipo.Name = "txttipo";
            this.txttipo.ReadOnly = true;
            this.txttipo.Size = new System.Drawing.Size(100, 20);
            this.txttipo.TabIndex = 4;
            // 
            // txtcomision
            // 
            this.txtcomision.Location = new System.Drawing.Point(117, 278);
            this.txtcomision.Name = "txtcomision";
            this.txtcomision.ReadOnly = true;
            this.txtcomision.Size = new System.Drawing.Size(100, 20);
            this.txtcomision.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 200);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Orden";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(117, 200);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Dia inicial";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(223, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Dia Final";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 259);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(28, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Tipo";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(120, 259);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Comision";
            // 
            // btnreporte
            // 
            this.btnreporte.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnreporte.ImageOptions.Image")));
            this.btnreporte.Location = new System.Drawing.Point(338, 260);
            this.btnreporte.Name = "btnreporte";
            this.btnreporte.Size = new System.Drawing.Size(123, 39);
            this.btnreporte.TabIndex = 11;
            this.btnreporte.Text = "Actualizar";
            this.btnreporte.Click += new System.EventHandler(this.Btnreporte_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(338, 210);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(123, 39);
            this.simpleButton1.TabIndex = 12;
            this.simpleButton1.Text = "Limpiar";
            this.simpleButton1.Click += new System.EventHandler(this.SimpleButton1_Click);
            // 
            // Comisiones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(471, 311);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.btnreporte);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtcomision);
            this.Controls.Add(this.txttipo);
            this.Controls.Add(this.txtfin);
            this.Controls.Add(this.txtini);
            this.Controls.Add(this.txtorden);
            this.Controls.Add(this.dgvcomisiones);
            this.Name = "Comisiones";
            this.Text = "Comisiones";
            this.Load += new System.EventHandler(this.Comisiones_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvcomisiones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvcomisiones;
        private System.Windows.Forms.TextBox txtorden;
        private System.Windows.Forms.TextBox txtini;
        private System.Windows.Forms.TextBox txtfin;
        private System.Windows.Forms.TextBox txttipo;
        private System.Windows.Forms.TextBox txtcomision;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private DevExpress.XtraEditors.SimpleButton btnreporte;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}