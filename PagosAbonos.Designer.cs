namespace ValesOro
{
    partial class PagosAbonos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PagosAbonos));
            this.dgvpagosabonos = new System.Windows.Forms.DataGridView();
            this.fechaini = new System.Windows.Forms.DateTimePicker();
            this.fechafin = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblinteres = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblcapital = new System.Windows.Forms.Label();
            this.lblpagos = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lbltotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpagosabonos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvpagosabonos
            // 
            this.dgvpagosabonos.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvpagosabonos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpagosabonos.Location = new System.Drawing.Point(10, 81);
            this.dgvpagosabonos.Name = "dgvpagosabonos";
            this.dgvpagosabonos.Size = new System.Drawing.Size(739, 200);
            this.dgvpagosabonos.TabIndex = 0;
            // 
            // fechaini
            // 
            this.fechaini.Location = new System.Drawing.Point(10, 44);
            this.fechaini.Name = "fechaini";
            this.fechaini.Size = new System.Drawing.Size(192, 20);
            this.fechaini.TabIndex = 1;
            // 
            // fechafin
            // 
            this.fechafin.Location = new System.Drawing.Point(238, 44);
            this.fechafin.Name = "fechafin";
            this.fechafin.Size = new System.Drawing.Size(192, 20);
            this.fechafin.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Fecha Inicial";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(235, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Fecha Final";
            // 
            // btnGuardar
            // 
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(445, 23);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(96, 42);
            this.btnGuardar.TabIndex = 13;
            this.btnGuardar.Text = "Buscar";
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton1.Location = new System.Drawing.Point(653, 311);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(96, 42);
            this.simpleButton1.TabIndex = 14;
            this.simpleButton1.Text = "Reporte";
            this.simpleButton1.Click += new System.EventHandler(this.SimpleButton1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 295);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "Pagos:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(354, 295);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 16;
            this.label4.Text = "Total:";
            // 
            // lblinteres
            // 
            this.lblinteres.AutoSize = true;
            this.lblinteres.Location = new System.Drawing.Point(262, 295);
            this.lblinteres.Name = "lblinteres";
            this.lblinteres.Size = new System.Drawing.Size(13, 13);
            this.lblinteres.TabIndex = 17;
            this.lblinteres.Text = "0";
            this.lblinteres.Click += new System.EventHandler(this.Lblinteres_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(213, 295);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 13);
            this.label6.TabIndex = 18;
            this.label6.Text = "Interes:";
            // 
            // lblcapital
            // 
            this.lblcapital.AutoSize = true;
            this.lblcapital.Location = new System.Drawing.Point(147, 295);
            this.lblcapital.Name = "lblcapital";
            this.lblcapital.Size = new System.Drawing.Size(13, 13);
            this.lblcapital.TabIndex = 19;
            this.lblcapital.Text = "0";
            // 
            // lblpagos
            // 
            this.lblpagos.AutoSize = true;
            this.lblpagos.Location = new System.Drawing.Point(53, 295);
            this.lblpagos.Name = "lblpagos";
            this.lblpagos.Size = new System.Drawing.Size(13, 13);
            this.lblpagos.TabIndex = 20;
            this.lblpagos.Text = "0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(106, 295);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(42, 13);
            this.label9.TabIndex = 21;
            this.label9.Text = "Capital:";
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Location = new System.Drawing.Point(395, 295);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(13, 13);
            this.lbltotal.TabIndex = 23;
            this.lbltotal.Text = "0";
            // 
            // PagosAbonos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(761, 365);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lblpagos);
            this.Controls.Add(this.lblcapital);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblinteres);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fechafin);
            this.Controls.Add(this.fechaini);
            this.Controls.Add(this.dgvpagosabonos);
            this.Name = "PagosAbonos";
            this.Text = " ";
            ((System.ComponentModel.ISupportInitialize)(this.dgvpagosabonos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvpagosabonos;
        private System.Windows.Forms.DateTimePicker fechaini;
        private System.Windows.Forms.DateTimePicker fechafin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblinteres;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblcapital;
        private System.Windows.Forms.Label lblpagos;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbltotal;
    }
}