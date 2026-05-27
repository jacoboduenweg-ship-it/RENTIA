namespace ValesOro
{
    partial class ValesDelDiaSucursales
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ValesDelDiaSucursales));
            this.label5 = new System.Windows.Forms.Label();
            this.lbltotalgeneral = new System.Windows.Forms.Label();
            this.fechafin = new System.Windows.Forms.DateTimePicker();
            this.lblconteopagares = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbltotalprestamo = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbltotalvales = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnreporte = new DevExpress.XtraEditors.SimpleButton();
            this.btnbuscar = new DevExpress.XtraEditors.SimpleButton();
            this.dgvsucpopular = new System.Windows.Forms.DataGridView();
            this.fechaini = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsucpopular)).BeginInit();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(452, 308);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 13);
            this.label5.TabIndex = 26;
            this.label5.Text = "TOTAL GENERAL:";
            this.label5.Visible = false;
            // 
            // lbltotalgeneral
            // 
            this.lbltotalgeneral.AutoSize = true;
            this.lbltotalgeneral.Location = new System.Drawing.Point(557, 308);
            this.lbltotalgeneral.Name = "lbltotalgeneral";
            this.lbltotalgeneral.Size = new System.Drawing.Size(10, 13);
            this.lbltotalgeneral.TabIndex = 25;
            this.lbltotalgeneral.Text = " ";
            this.lbltotalgeneral.Visible = false;
            // 
            // fechafin
            // 
            this.fechafin.Location = new System.Drawing.Point(230, 20);
            this.fechafin.Name = "fechafin";
            this.fechafin.Size = new System.Drawing.Size(200, 20);
            this.fechafin.TabIndex = 15;
            // 
            // lblconteopagares
            // 
            this.lblconteopagares.AutoSize = true;
            this.lblconteopagares.Location = new System.Drawing.Point(76, 284);
            this.lblconteopagares.Name = "lblconteopagares";
            this.lblconteopagares.Size = new System.Drawing.Size(10, 13);
            this.lblconteopagares.TabIndex = 24;
            this.lblconteopagares.Text = " ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 284);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 23;
            this.label3.Text = "Pagare(s):";
            // 
            // lbltotalprestamo
            // 
            this.lbltotalprestamo.AutoSize = true;
            this.lbltotalprestamo.Location = new System.Drawing.Point(320, 284);
            this.lbltotalprestamo.Name = "lbltotalprestamo";
            this.lbltotalprestamo.Size = new System.Drawing.Size(10, 13);
            this.lbltotalprestamo.TabIndex = 22;
            this.lbltotalprestamo.Text = " ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(452, 284);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 13);
            this.label4.TabIndex = 21;
            this.label4.Text = "TOTAL VALES:";
            // 
            // lbltotalvales
            // 
            this.lbltotalvales.AutoSize = true;
            this.lbltotalvales.Location = new System.Drawing.Point(537, 284);
            this.lbltotalvales.Name = "lbltotalvales";
            this.lbltotalvales.Size = new System.Drawing.Size(10, 13);
            this.lbltotalvales.TabIndex = 20;
            this.lbltotalvales.Text = " ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(215, 284);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 13);
            this.label2.TabIndex = 19;
            this.label2.Text = "TOTAL PRESTAMO:";
            // 
            // btnreporte
            // 
            this.btnreporte.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnreporte.ImageOptions.Image")));
            this.btnreporte.Location = new System.Drawing.Point(645, 295);
            this.btnreporte.Name = "btnreporte";
            this.btnreporte.Size = new System.Drawing.Size(123, 39);
            this.btnreporte.TabIndex = 18;
            this.btnreporte.Text = "REPORTE";
            this.btnreporte.Click += new System.EventHandler(this.Btnreporte_Click);
            // 
            // btnbuscar
            // 
            this.btnbuscar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnbuscar.ImageOptions.Image")));
            this.btnbuscar.Location = new System.Drawing.Point(441, 13);
            this.btnbuscar.Name = "btnbuscar";
            this.btnbuscar.Size = new System.Drawing.Size(93, 39);
            this.btnbuscar.TabIndex = 17;
            this.btnbuscar.Text = "BUSCAR";
            this.btnbuscar.Click += new System.EventHandler(this.Btnbuscar_Click);
            // 
            // dgvsucpopular
            // 
            this.dgvsucpopular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvsucpopular.Location = new System.Drawing.Point(24, 80);
            this.dgvsucpopular.Name = "dgvsucpopular";
            this.dgvsucpopular.Size = new System.Drawing.Size(744, 191);
            this.dgvsucpopular.TabIndex = 16;
            // 
            // fechaini
            // 
            this.fechaini.Location = new System.Drawing.Point(24, 20);
            this.fechaini.Name = "fechaini";
            this.fechaini.Size = new System.Drawing.Size(200, 20);
            this.fechaini.TabIndex = 14;
            // 
            // ValesDelDiaSucursales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 351);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lbltotalgeneral);
            this.Controls.Add(this.fechafin);
            this.Controls.Add(this.lblconteopagares);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbltotalprestamo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbltotalvales);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnreporte);
            this.Controls.Add(this.btnbuscar);
            this.Controls.Add(this.dgvsucpopular);
            this.Controls.Add(this.fechaini);
            this.Name = "ValesDelDiaSucursales";
            this.Text = "ValesDelDiaSucursales";
            ((System.ComponentModel.ISupportInitialize)(this.dgvsucpopular)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbltotalgeneral;
        private System.Windows.Forms.DateTimePicker fechafin;
        private System.Windows.Forms.Label lblconteopagares;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbltotalprestamo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbltotalvales;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.SimpleButton btnreporte;
        private DevExpress.XtraEditors.SimpleButton btnbuscar;
        private System.Windows.Forms.DataGridView dgvsucpopular;
        private System.Windows.Forms.DateTimePicker fechaini;
    }
}