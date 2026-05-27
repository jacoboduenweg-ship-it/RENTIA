namespace ValesOro
{
    partial class Poliza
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Poliza));
            this.fechaini = new System.Windows.Forms.DateTimePicker();
            this.fechafin = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btngenerarpoliza = new DevExpress.XtraEditors.SimpleButton();
            this.dgvpagaressucursales = new System.Windows.Forms.DataGridView();
            this.dgvsucursales = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.LBCAPITAL = new System.Windows.Forms.Label();
            this.LBINTERES = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpagaressucursales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsucursales)).BeginInit();
            this.SuspendLayout();
            // 
            // fechaini
            // 
            this.fechaini.Location = new System.Drawing.Point(9, 36);
            this.fechaini.Name = "fechaini";
            this.fechaini.Size = new System.Drawing.Size(200, 20);
            this.fechaini.TabIndex = 0;
            // 
            // fechafin
            // 
            this.fechafin.Location = new System.Drawing.Point(9, 100);
            this.fechafin.Name = "fechafin";
            this.fechafin.Size = new System.Drawing.Size(200, 20);
            this.fechafin.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "FECHA INCIAL";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "FECHA FINAL";
            // 
            // btngenerarpoliza
            // 
            this.btngenerarpoliza.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btngenerarpoliza.ImageOptions.Image")));
            this.btngenerarpoliza.Location = new System.Drawing.Point(12, 143);
            this.btngenerarpoliza.Name = "btngenerarpoliza";
            this.btngenerarpoliza.Size = new System.Drawing.Size(197, 47);
            this.btngenerarpoliza.TabIndex = 4;
            this.btngenerarpoliza.Text = "Generar Poliza";
            this.btngenerarpoliza.Click += new System.EventHandler(this.btngenerarpoliza_Click);
            // 
            // dgvpagaressucursales
            // 
            this.dgvpagaressucursales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpagaressucursales.Location = new System.Drawing.Point(90, 33);
            this.dgvpagaressucursales.Name = "dgvpagaressucursales";
            this.dgvpagaressucursales.Size = new System.Drawing.Size(60, 101);
            this.dgvpagaressucursales.TabIndex = 5;
            this.dgvpagaressucursales.Visible = false;
            // 
            // dgvsucursales
            // 
            this.dgvsucursales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvsucursales.Location = new System.Drawing.Point(39, 36);
            this.dgvsucursales.Name = "dgvsucursales";
            this.dgvsucursales.Size = new System.Drawing.Size(49, 101);
            this.dgvsucursales.TabIndex = 6;
            this.dgvsucursales.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 264);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "INTERES";
            // 
            // LBCAPITAL
            // 
            this.LBCAPITAL.AutoSize = true;
            this.LBCAPITAL.Location = new System.Drawing.Point(87, 305);
            this.LBCAPITAL.Name = "LBCAPITAL";
            this.LBCAPITAL.Size = new System.Drawing.Size(35, 13);
            this.LBCAPITAL.TabIndex = 8;
            this.LBCAPITAL.Text = "label4";
            // 
            // LBINTERES
            // 
            this.LBINTERES.AutoSize = true;
            this.LBINTERES.Location = new System.Drawing.Point(87, 264);
            this.LBINTERES.Name = "LBINTERES";
            this.LBINTERES.Size = new System.Drawing.Size(35, 13);
            this.LBINTERES.TabIndex = 9;
            this.LBINTERES.Text = "label5";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 305);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "CAPITAL";
            // 
            // Poliza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(220, 197);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.LBINTERES);
            this.Controls.Add(this.LBCAPITAL);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvsucursales);
            this.Controls.Add(this.dgvpagaressucursales);
            this.Controls.Add(this.btngenerarpoliza);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fechafin);
            this.Controls.Add(this.fechaini);
            this.Name = "Poliza";
            this.Text = "Poliza";
            this.Load += new System.EventHandler(this.Poliza_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvpagaressucursales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsucursales)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker fechaini;
        private System.Windows.Forms.DateTimePicker fechafin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.SimpleButton btngenerarpoliza;
        private System.Windows.Forms.DataGridView dgvpagaressucursales;
        private System.Windows.Forms.DataGridView dgvsucursales;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label LBCAPITAL;
        private System.Windows.Forms.Label LBINTERES;
        private System.Windows.Forms.Label label6;
    }
}