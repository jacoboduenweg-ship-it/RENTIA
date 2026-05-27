namespace ValesOro
{
    partial class RelacionRecibosExpedidos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RelacionRecibosExpedidos));
            this.btnbuscar = new DevExpress.XtraEditors.SimpleButton();
            this.fechainicio = new System.Windows.Forms.DateTimePicker();
            this.fechafin = new System.Windows.Forms.DateTimePicker();
            this.btnreporte = new DevExpress.XtraEditors.SimpleButton();
            this.dgvreal = new System.Windows.Forms.DataGridView();
            this.dgvfalso = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.lblcapital = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblinteres = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblgeneral = new System.Windows.Forms.Label();
            this.lblnumrenglones = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvreal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfalso)).BeginInit();
            this.SuspendLayout();
            // 
            // btnbuscar
            // 
            this.btnbuscar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnbuscar.ImageOptions.Image")));
            this.btnbuscar.Location = new System.Drawing.Point(449, 12);
            this.btnbuscar.Name = "btnbuscar";
            this.btnbuscar.Size = new System.Drawing.Size(92, 45);
            this.btnbuscar.TabIndex = 1;
            this.btnbuscar.Text = "Buscar";
            this.btnbuscar.Click += new System.EventHandler(this.btnbuscar_Click);
            this.btnbuscar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.btnbuscar_KeyPress);
            // 
            // fechainicio
            // 
            this.fechainicio.Location = new System.Drawing.Point(12, 22);
            this.fechainicio.Name = "fechainicio";
            this.fechainicio.Size = new System.Drawing.Size(200, 20);
            this.fechainicio.TabIndex = 2;
            // 
            // fechafin
            // 
            this.fechafin.Location = new System.Drawing.Point(230, 22);
            this.fechafin.Name = "fechafin";
            this.fechafin.Size = new System.Drawing.Size(200, 20);
            this.fechafin.TabIndex = 3;
            // 
            // btnreporte
            // 
            this.btnreporte.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnreporte.ImageOptions.Image")));
            this.btnreporte.Location = new System.Drawing.Point(12, 364);
            this.btnreporte.Name = "btnreporte";
            this.btnreporte.Size = new System.Drawing.Size(129, 45);
            this.btnreporte.TabIndex = 4;
            this.btnreporte.Text = "Generar Reporte";
            this.btnreporte.Click += new System.EventHandler(this.btnreporte_Click);
            // 
            // dgvreal
            // 
            this.dgvreal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvreal.Location = new System.Drawing.Point(76, 63);
            this.dgvreal.Name = "dgvreal";
            this.dgvreal.Size = new System.Drawing.Size(776, 273);
            this.dgvreal.TabIndex = 0;
            // 
            // dgvfalso
            // 
            this.dgvfalso.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvfalso.Location = new System.Drawing.Point(421, 63);
            this.dgvfalso.Name = "dgvfalso";
            this.dgvfalso.Size = new System.Drawing.Size(187, 273);
            this.dgvfalso.TabIndex = 5;
            this.dgvfalso.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(157, 380);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 14);
            this.label1.TabIndex = 6;
            this.label1.Text = "TOTAL INTERES:";
            // 
            // lblcapital
            // 
            this.lblcapital.AutoSize = true;
            this.lblcapital.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcapital.Location = new System.Drawing.Point(480, 380);
            this.lblcapital.Name = "lblcapital";
            this.lblcapital.Size = new System.Drawing.Size(11, 14);
            this.lblcapital.TabIndex = 7;
            this.lblcapital.Tag = " ";
            this.lblcapital.Text = " ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(363, 380);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 14);
            this.label3.TabIndex = 8;
            this.label3.Text = "TOTAL CAPITAL:";
            // 
            // lblinteres
            // 
            this.lblinteres.AutoSize = true;
            this.lblinteres.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblinteres.Location = new System.Drawing.Point(272, 380);
            this.lblinteres.Name = "lblinteres";
            this.lblinteres.Size = new System.Drawing.Size(11, 14);
            this.lblinteres.TabIndex = 9;
            this.lblinteres.Text = " ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(574, 381);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 14);
            this.label5.TabIndex = 10;
            this.label5.Text = "TOTAL GENERAL:";
            // 
            // lblgeneral
            // 
            this.lblgeneral.AutoSize = true;
            this.lblgeneral.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgeneral.Location = new System.Drawing.Point(699, 381);
            this.lblgeneral.Name = "lblgeneral";
            this.lblgeneral.Size = new System.Drawing.Size(11, 14);
            this.lblgeneral.TabIndex = 11;
            this.lblgeneral.Text = " ";
            this.lblgeneral.Click += new System.EventHandler(this.lblgeneral_Click);
            // 
            // lblnumrenglones
            // 
            this.lblnumrenglones.AutoSize = true;
            this.lblnumrenglones.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnumrenglones.Location = new System.Drawing.Point(927, 380);
            this.lblnumrenglones.Name = "lblnumrenglones";
            this.lblnumrenglones.Size = new System.Drawing.Size(11, 14);
            this.lblnumrenglones.TabIndex = 13;
            this.lblnumrenglones.Text = " ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(794, 380);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 14);
            this.label4.TabIndex = 12;
            this.label4.Text = "TOTAL DE RECIBOS";
            // 
            // RelacionRecibosExpedidos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(979, 421);
            this.Controls.Add(this.lblnumrenglones);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblgeneral);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblinteres);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblcapital);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvfalso);
            this.Controls.Add(this.btnreporte);
            this.Controls.Add(this.fechafin);
            this.Controls.Add(this.fechainicio);
            this.Controls.Add(this.btnbuscar);
            this.Controls.Add(this.dgvreal);
            this.Name = "RelacionRecibosExpedidos";
            this.Text = "RelacionRecibosExpedidos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvreal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfalso)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton btnbuscar;
        private System.Windows.Forms.DateTimePicker fechainicio;
        private System.Windows.Forms.DateTimePicker fechafin;
        private DevExpress.XtraEditors.SimpleButton btnreporte;
        private System.Windows.Forms.DataGridView dgvreal;
        private System.Windows.Forms.DataGridView dgvfalso;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblcapital;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblinteres;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblgeneral;
        private System.Windows.Forms.Label lblnumrenglones;
        private System.Windows.Forms.Label label4;
    }
}