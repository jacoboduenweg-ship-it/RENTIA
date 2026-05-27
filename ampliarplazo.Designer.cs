namespace ValesOro
{
    partial class ampliarplazo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ampliarplazo));
            this.btnampliar = new DevExpress.XtraEditors.SimpleButton();
            this.txtpagare = new System.Windows.Forms.TextBox();
            this.dgvpagares = new System.Windows.Forms.DataGridView();
            this.btnbuscar = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbsucursales = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvampliacion = new System.Windows.Forms.DataGridView();
            this.fechanueva = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pagonuevo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nuevoplazo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pagosagregar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpagares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvampliacion)).BeginInit();
            this.SuspendLayout();
            // 
            // btnampliar
            // 
            this.btnampliar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnampliar.ImageOptions.Image")));
            this.btnampliar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnampliar.Location = new System.Drawing.Point(635, 534);
            this.btnampliar.Name = "btnampliar";
            this.btnampliar.Size = new System.Drawing.Size(133, 51);
            this.btnampliar.TabIndex = 48;
            this.btnampliar.Text = "Ampliar Plazo";
            this.btnampliar.Click += new System.EventHandler(this.Btnampliar_Click);
            // 
            // txtpagare
            // 
            this.txtpagare.Location = new System.Drawing.Point(32, 27);
            this.txtpagare.Name = "txtpagare";
            this.txtpagare.Size = new System.Drawing.Size(100, 20);
            this.txtpagare.TabIndex = 49;
            // 
            // dgvpagares
            // 
            this.dgvpagares.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpagares.Location = new System.Drawing.Point(12, 87);
            this.dgvpagares.Name = "dgvpagares";
            this.dgvpagares.Size = new System.Drawing.Size(756, 175);
            this.dgvpagares.TabIndex = 50;
            // 
            // btnbuscar
            // 
            this.btnbuscar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnbuscar.ImageOptions.Image")));
            this.btnbuscar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnbuscar.Location = new System.Drawing.Point(318, 12);
            this.btnbuscar.Name = "btnbuscar";
            this.btnbuscar.Size = new System.Drawing.Size(96, 51);
            this.btnbuscar.TabIndex = 51;
            this.btnbuscar.Text = "Buscar";
            this.btnbuscar.Click += new System.EventHandler(this.Btnbuscar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 52;
            this.label1.Text = "Num. Pagare";
            // 
            // cmbsucursales
            // 
            this.cmbsucursales.FormattingEnabled = true;
            this.cmbsucursales.Location = new System.Drawing.Point(139, 27);
            this.cmbsucursales.Name = "cmbsucursales";
            this.cmbsucursales.Size = new System.Drawing.Size(163, 21);
            this.cmbsucursales.TabIndex = 53;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(139, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 54;
            this.label2.Text = "Sucursal";
            // 
            // dgvampliacion
            // 
            this.dgvampliacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvampliacion.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fechanueva,
            this.pagonuevo,
            this.nuevoplazo,
            this.pagosagregar});
            this.dgvampliacion.Location = new System.Drawing.Point(15, 343);
            this.dgvampliacion.Name = "dgvampliacion";
            this.dgvampliacion.Size = new System.Drawing.Size(756, 175);
            this.dgvampliacion.TabIndex = 55;
            // 
            // fechanueva
            // 
            this.fechanueva.HeaderText = "FECHA NUEVA";
            this.fechanueva.Name = "fechanueva";
            this.fechanueva.ReadOnly = true;
            this.fechanueva.Width = 150;
            // 
            // pagonuevo
            // 
            this.pagonuevo.HeaderText = "NUEVO PAGO";
            this.pagonuevo.Name = "pagonuevo";
            this.pagonuevo.ReadOnly = true;
            this.pagonuevo.Width = 150;
            // 
            // nuevoplazo
            // 
            this.nuevoplazo.HeaderText = "PLAZO NUEVO";
            this.nuevoplazo.Name = "nuevoplazo";
            this.nuevoplazo.ReadOnly = true;
            this.nuevoplazo.Width = 150;
            // 
            // pagosagregar
            // 
            this.pagosagregar.HeaderText = "PAGOS QUE SE AGREGARAN";
            this.pagosagregar.Name = "pagosagregar";
            this.pagosagregar.ReadOnly = true;
            this.pagosagregar.Width = 150;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(29, 327);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 13);
            this.label3.TabIndex = 56;
            this.label3.Text = "Ampliacion";
            // 
            // ampliarplazo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(783, 597);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvampliacion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbsucursales);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnbuscar);
            this.Controls.Add(this.dgvpagares);
            this.Controls.Add(this.txtpagare);
            this.Controls.Add(this.btnampliar);
            this.Name = "ampliarplazo";
            this.Text = "ampliarplazo";
            this.Load += new System.EventHandler(this.Ampliarplazo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvpagares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvampliacion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnampliar;
        private System.Windows.Forms.TextBox txtpagare;
        private System.Windows.Forms.DataGridView dgvpagares;
        private DevExpress.XtraEditors.SimpleButton btnbuscar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbsucursales;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvampliacion;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechanueva;
        private System.Windows.Forms.DataGridViewTextBoxColumn pagonuevo;
        private System.Windows.Forms.DataGridViewTextBoxColumn nuevoplazo;
        private System.Windows.Forms.DataGridViewTextBoxColumn pagosagregar;
    }
}