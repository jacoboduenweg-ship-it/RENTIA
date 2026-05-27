namespace ValesOro
{
    partial class PRUEBAAAA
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
            this.dgvfestivos = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.cmbdias = new System.Windows.Forms.ComboBox();
            this.cmbano = new System.Windows.Forms.ComboBox();
            this.cmbmes = new System.Windows.Forms.ComboBox();
            this.dgvdias = new System.Windows.Forms.DataGridView();
            this.dgvcomisiones = new System.Windows.Forms.DataGridView();
            this.fecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfestivos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcomisiones)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvfestivos
            // 
            this.dgvfestivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvfestivos.Location = new System.Drawing.Point(12, 250);
            this.dgvfestivos.Name = "dgvfestivos";
            this.dgvfestivos.Size = new System.Drawing.Size(240, 150);
            this.dgvfestivos.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(539, 102);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // cmbdias
            // 
            this.cmbdias.FormattingEnabled = true;
            this.cmbdias.Items.AddRange(new object[] {
            "15",
            "ULTIMO DEL MES"});
            this.cmbdias.Location = new System.Drawing.Point(539, 75);
            this.cmbdias.Name = "cmbdias";
            this.cmbdias.Size = new System.Drawing.Size(121, 21);
            this.cmbdias.TabIndex = 2;
            // 
            // cmbano
            // 
            this.cmbano.FormattingEnabled = true;
            this.cmbano.Items.AddRange(new object[] {
            "2021"});
            this.cmbano.Location = new System.Drawing.Point(539, 21);
            this.cmbano.Name = "cmbano";
            this.cmbano.Size = new System.Drawing.Size(121, 21);
            this.cmbano.TabIndex = 3;
            // 
            // cmbmes
            // 
            this.cmbmes.FormattingEnabled = true;
            this.cmbmes.Items.AddRange(new object[] {
            "ENERO",
            "FEBRERO",
            "MARZO",
            "ABRIL",
            "MAYO",
            "JUNIO",
            "JULIO",
            "AGOSTO",
            "SEPTIEMBRE",
            "OCTUBRE",
            "NOVIEMBRE",
            "DICIEMBRE"});
            this.cmbmes.Location = new System.Drawing.Point(539, 48);
            this.cmbmes.Name = "cmbmes";
            this.cmbmes.Size = new System.Drawing.Size(121, 21);
            this.cmbmes.TabIndex = 5;
            // 
            // dgvdias
            // 
            this.dgvdias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvdias.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fecha});
            this.dgvdias.Location = new System.Drawing.Point(12, 21);
            this.dgvdias.Name = "dgvdias";
            this.dgvdias.Size = new System.Drawing.Size(521, 208);
            this.dgvdias.TabIndex = 6;
            // 
            // dgvcomisiones
            // 
            this.dgvcomisiones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvcomisiones.Location = new System.Drawing.Point(293, 250);
            this.dgvcomisiones.Name = "dgvcomisiones";
            this.dgvcomisiones.Size = new System.Drawing.Size(240, 150);
            this.dgvcomisiones.TabIndex = 7;
            // 
            // fecha
            // 
            this.fecha.HeaderText = "fecha";
            this.fecha.Name = "fecha";
            this.fecha.ReadOnly = true;
            // 
            // PRUEBAAAA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(675, 424);
            this.Controls.Add(this.dgvcomisiones);
            this.Controls.Add(this.dgvdias);
            this.Controls.Add(this.cmbmes);
            this.Controls.Add(this.cmbano);
            this.Controls.Add(this.cmbdias);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dgvfestivos);
            this.Name = "PRUEBAAAA";
            this.Text = "PRUEBAAAA";
            ((System.ComponentModel.ISupportInitialize)(this.dgvfestivos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcomisiones)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvfestivos;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmbdias;
        private System.Windows.Forms.ComboBox cmbano;
        private System.Windows.Forms.ComboBox cmbmes;
        private System.Windows.Forms.DataGridView dgvdias;
        private System.Windows.Forms.DataGridView dgvcomisiones;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha;
    }
}