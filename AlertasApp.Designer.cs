
namespace ValesOro
{
    partial class AlertasApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlertasApp));
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnguardar = new DevExpress.XtraEditors.SimpleButton();
            this.txtaviso = new System.Windows.Forms.TextBox();
            this.fechavenci = new System.Windows.Forms.DateTimePicker();
            this.txttitulo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnguardarindi = new DevExpress.XtraEditors.SimpleButton();
            this.cmbdist = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtavisoindi = new System.Windows.Forms.TextBox();
            this.fechavenciindi = new System.Windows.Forms.DateTimePicker();
            this.txttituloindi = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvveravisos = new System.Windows.Forms.DataGridView();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.tabControl2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvveravisos)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage1);
            this.tabControl2.Controls.Add(this.tabPage3);
            this.tabControl2.Controls.Add(this.tabPage2);
            this.tabControl2.Location = new System.Drawing.Point(12, 12);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(501, 267);
            this.tabControl2.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnguardar);
            this.tabPage1.Controls.Add(this.txtaviso);
            this.tabPage1.Controls.Add(this.fechavenci);
            this.tabPage1.Controls.Add(this.txttitulo);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(493, 241);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Avisos Generales";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnguardar
            // 
            this.btnguardar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnguardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnguardar.ImageOptions.Image")));
            this.btnguardar.ImageOptions.ImageToTextIndent = 5;
            this.btnguardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnguardar.Location = new System.Drawing.Point(21, 184);
            this.btnguardar.Name = "btnguardar";
            this.btnguardar.Size = new System.Drawing.Size(119, 51);
            this.btnguardar.TabIndex = 60;
            this.btnguardar.Text = "GUARDAR ";
            this.btnguardar.Click += new System.EventHandler(this.btnguardar_Click);
            // 
            // txtaviso
            // 
            this.txtaviso.Location = new System.Drawing.Point(21, 73);
            this.txtaviso.Multiline = true;
            this.txtaviso.Name = "txtaviso";
            this.txtaviso.Size = new System.Drawing.Size(453, 94);
            this.txtaviso.TabIndex = 5;
            // 
            // fechavenci
            // 
            this.fechavenci.Location = new System.Drawing.Point(274, 22);
            this.fechavenci.Name = "fechavenci";
            this.fechavenci.Size = new System.Drawing.Size(200, 20);
            this.fechavenci.TabIndex = 4;
            // 
            // txttitulo
            // 
            this.txttitulo.Location = new System.Drawing.Point(21, 23);
            this.txttitulo.Name = "txttitulo";
            this.txttitulo.Size = new System.Drawing.Size(231, 20);
            this.txttitulo.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(271, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Fecha Vencimiento";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Aviso";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Titulo";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btnguardarindi);
            this.tabPage3.Controls.Add(this.cmbdist);
            this.tabPage3.Controls.Add(this.label7);
            this.tabPage3.Controls.Add(this.txtavisoindi);
            this.tabPage3.Controls.Add(this.fechavenciindi);
            this.tabPage3.Controls.Add(this.txttituloindi);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Controls.Add(this.label6);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(493, 241);
            this.tabPage3.TabIndex = 1;
            this.tabPage3.Text = "Avisos Individuales";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnguardarindi
            // 
            this.btnguardarindi.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnguardarindi.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnguardarindi.ImageOptions.Image")));
            this.btnguardarindi.ImageOptions.ImageToTextIndent = 5;
            this.btnguardarindi.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnguardarindi.Location = new System.Drawing.Point(19, 184);
            this.btnguardarindi.Name = "btnguardarindi";
            this.btnguardarindi.Size = new System.Drawing.Size(119, 51);
            this.btnguardarindi.TabIndex = 61;
            this.btnguardarindi.Text = "GUARDAR ";
            this.btnguardarindi.Click += new System.EventHandler(this.btnguardarindi_Click);
            // 
            // cmbdist
            // 
            this.cmbdist.FormattingEnabled = true;
            this.cmbdist.Location = new System.Drawing.Point(19, 67);
            this.cmbdist.Name = "cmbdist";
            this.cmbdist.Size = new System.Drawing.Size(453, 21);
            this.cmbdist.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(16, 51);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Distribuidor";
            // 
            // txtavisoindi
            // 
            this.txtavisoindi.Location = new System.Drawing.Point(19, 107);
            this.txtavisoindi.Multiline = true;
            this.txtavisoindi.Name = "txtavisoindi";
            this.txtavisoindi.Size = new System.Drawing.Size(453, 65);
            this.txtavisoindi.TabIndex = 11;
            // 
            // fechavenciindi
            // 
            this.fechavenciindi.Location = new System.Drawing.Point(272, 27);
            this.fechavenciindi.Name = "fechavenciindi";
            this.fechavenciindi.Size = new System.Drawing.Size(200, 20);
            this.fechavenciindi.TabIndex = 10;
            // 
            // txttituloindi
            // 
            this.txttituloindi.Location = new System.Drawing.Point(19, 28);
            this.txttituloindi.Name = "txttituloindi";
            this.txttituloindi.Size = new System.Drawing.Size(231, 20);
            this.txttituloindi.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(269, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Fecha Vencimiento";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 91);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Aviso";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(33, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "Titulo";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.simpleButton1);
            this.tabPage2.Controls.Add(this.dgvveravisos);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(493, 241);
            this.tabPage2.TabIndex = 2;
            this.tabPage2.Text = "Avisos generados";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvveravisos
            // 
            this.dgvveravisos.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvveravisos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvveravisos.Location = new System.Drawing.Point(9, 6);
            this.dgvveravisos.Name = "dgvveravisos";
            this.dgvveravisos.Size = new System.Drawing.Size(481, 172);
            this.dgvveravisos.TabIndex = 0;
            // 
            // simpleButton1
            // 
            this.simpleButton1.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.ImageToTextIndent = 5;
            this.simpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton1.Location = new System.Drawing.Point(9, 184);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(144, 51);
            this.simpleButton1.TabIndex = 61;
            this.simpleButton1.Text = "ELIMINAR ALERTA";
            // 
            // AlertasApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(523, 291);
            this.Controls.Add(this.tabControl2);
            this.Name = "AlertasApp";
            this.Text = "AlertasApp";
            this.Load += new System.EventHandler(this.AlertasApp_Load);
            this.tabControl2.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvveravisos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox txtaviso;
        private System.Windows.Forms.DateTimePicker fechavenci;
        private System.Windows.Forms.TextBox txttitulo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.ComboBox cmbdist;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtavisoindi;
        private System.Windows.Forms.DateTimePicker fechavenciindi;
        private System.Windows.Forms.TextBox txttituloindi;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private DevExpress.XtraEditors.SimpleButton btnguardar;
        private DevExpress.XtraEditors.SimpleButton btnguardarindi;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvveravisos;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}