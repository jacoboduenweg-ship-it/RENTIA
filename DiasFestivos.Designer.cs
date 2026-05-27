namespace ValesOro
{
    partial class DiasFestivos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DiasFestivos));
            this.btnagregar = new DevExpress.XtraEditors.SimpleButton();
            this.txtdescripcion = new System.Windows.Forms.TextBox();
            this.chkstatus = new System.Windows.Forms.CheckBox();
            this.fecha = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gcfechas = new System.Windows.Forms.DataGridView();
            this.Actualizar = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.gcfechas)).BeginInit();
            this.SuspendLayout();
            // 
            // btnagregar
            // 
            this.btnagregar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnagregar.ImageOptions.Image")));
            this.btnagregar.Location = new System.Drawing.Point(478, 18);
            this.btnagregar.Name = "btnagregar";
            this.btnagregar.Size = new System.Drawing.Size(106, 41);
            this.btnagregar.TabIndex = 1;
            this.btnagregar.Text = "Agregar Dia";
            this.btnagregar.Click += new System.EventHandler(this.btnagregar_Click);
            // 
            // txtdescripcion
            // 
            this.txtdescripcion.Location = new System.Drawing.Point(217, 29);
            this.txtdescripcion.Multiline = true;
            this.txtdescripcion.Name = "txtdescripcion";
            this.txtdescripcion.Size = new System.Drawing.Size(181, 20);
            this.txtdescripcion.TabIndex = 3;
            this.txtdescripcion.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // chkstatus
            // 
            this.chkstatus.AutoSize = true;
            this.chkstatus.Location = new System.Drawing.Point(416, 34);
            this.chkstatus.Name = "chkstatus";
            this.chkstatus.Size = new System.Drawing.Size(56, 17);
            this.chkstatus.TabIndex = 4;
            this.chkstatus.Text = "Status";
            this.chkstatus.UseVisualStyleBackColor = true;
            // 
            // fecha
            // 
            this.fecha.Location = new System.Drawing.Point(11, 29);
            this.fecha.Name = "fecha";
            this.fecha.Size = new System.Drawing.Size(200, 20);
            this.fecha.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "FECHA";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(214, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "DESCRIPCION";
            // 
            // gcfechas
            // 
            this.gcfechas.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gcfechas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gcfechas.Location = new System.Drawing.Point(11, 75);
            this.gcfechas.Name = "gcfechas";
            this.gcfechas.Size = new System.Drawing.Size(573, 212);
            this.gcfechas.TabIndex = 8;
            // 
            // Actualizar
            // 
            this.Actualizar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.Actualizar.Location = new System.Drawing.Point(478, 294);
            this.Actualizar.Name = "Actualizar";
            this.Actualizar.Size = new System.Drawing.Size(106, 41);
            this.Actualizar.TabIndex = 9;
            this.Actualizar.Text = "Actualizar";
            this.Actualizar.Click += new System.EventHandler(this.Actualizar_Click);
            // 
            // DiasFestivos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(605, 347);
            this.Controls.Add(this.Actualizar);
            this.Controls.Add(this.gcfechas);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fecha);
            this.Controls.Add(this.chkstatus);
            this.Controls.Add(this.txtdescripcion);
            this.Controls.Add(this.btnagregar);
            this.Name = "DiasFestivos";
            this.Text = "DiasFestivos";
            this.Load += new System.EventHandler(this.DiasFestivos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gcfechas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton btnagregar;
        private System.Windows.Forms.TextBox txtdescripcion;
        private System.Windows.Forms.CheckBox chkstatus;
        private System.Windows.Forms.DateTimePicker fecha;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gcfechas;
        private DevExpress.XtraEditors.SimpleButton Actualizar;
    }
}