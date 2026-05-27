namespace ValesOro
{
    partial class Subirbonos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Subirbonos));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtmonto = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFolioFinal = new DevExpress.XtraEditors.TextEdit();
            this.chkUnFolio = new DevExpress.XtraEditors.CheckEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.txtFolioInicial = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtfolio = new System.Windows.Forms.TextBox();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbcliente = new System.Windows.Forms.ComboBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.txtbono2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbcliente2 = new System.Windows.Forms.ComboBox();
            this.btnreasignar = new DevExpress.XtraEditors.SimpleButton();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioFinal.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUnFolio.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioInicial.Properties)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(13, 8);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(392, 163);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPage1.Controls.Add(this.txtmonto);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.txtFolioFinal);
            this.tabPage1.Controls.Add(this.chkUnFolio);
            this.tabPage1.Controls.Add(this.labelControl3);
            this.tabPage1.Controls.Add(this.btnGuardar);
            this.tabPage1.Controls.Add(this.txtFolioInicial);
            this.tabPage1.Controls.Add(this.labelControl2);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(384, 137);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Dar de alta";
            // 
            // txtmonto
            // 
            this.txtmonto.Location = new System.Drawing.Point(6, 51);
            this.txtmonto.Name = "txtmonto";
            this.txtmonto.Size = new System.Drawing.Size(133, 20);
            this.txtmonto.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 13);
            this.label3.TabIndex = 18;
            this.label3.Text = "Monto del bono:";
            // 
            // txtFolioFinal
            // 
            this.txtFolioFinal.Location = new System.Drawing.Point(247, 6);
            this.txtFolioFinal.Name = "txtFolioFinal";
            this.txtFolioFinal.Properties.Mask.EditMask = "n0";
            this.txtFolioFinal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtFolioFinal.Size = new System.Drawing.Size(100, 20);
            this.txtFolioFinal.TabIndex = 12;
            // 
            // chkUnFolio
            // 
            this.chkUnFolio.Location = new System.Drawing.Point(272, 55);
            this.chkUnFolio.Name = "chkUnFolio";
            this.chkUnFolio.Properties.Caption = "Un solo folio";
            this.chkUnFolio.Size = new System.Drawing.Size(106, 19);
            this.chkUnFolio.TabIndex = 14;
            this.chkUnFolio.CheckedChanged += new System.EventHandler(this.ChkUnFolio_CheckedChanged);
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(190, 9);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(51, 13);
            this.labelControl3.TabIndex = 11;
            this.labelControl3.Text = "Folio Final:";
            // 
            // btnGuardar
            // 
            this.btnGuardar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(272, 80);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(106, 51);
            this.btnGuardar.TabIndex = 13;
            this.btnGuardar.Text = "Dar de alta";
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // txtFolioInicial
            // 
            this.txtFolioInicial.Location = new System.Drawing.Point(68, 6);
            this.txtFolioInicial.Name = "txtFolioInicial";
            this.txtFolioInicial.Properties.Mask.EditMask = "n0";
            this.txtFolioInicial.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtFolioInicial.Size = new System.Drawing.Size(100, 20);
            this.txtFolioInicial.TabIndex = 10;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(6, 6);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(56, 13);
            this.labelControl2.TabIndex = 9;
            this.labelControl2.Text = "Folio Inicial:";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPage2.Controls.Add(this.txtfolio);
            this.tabPage2.Controls.Add(this.simpleButton2);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.cmbcliente);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(384, 137);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Asignar";
            // 
            // txtfolio
            // 
            this.txtfolio.Location = new System.Drawing.Point(9, 67);
            this.txtfolio.Name = "txtfolio";
            this.txtfolio.Size = new System.Drawing.Size(133, 20);
            this.txtfolio.TabIndex = 15;
            // 
            // simpleButton2
            // 
            this.simpleButton2.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton2.Location = new System.Drawing.Point(282, 77);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(96, 51);
            this.simpleButton2.TabIndex = 14;
            this.simpleButton2.Text = "Asignar";
            this.simpleButton2.Click += new System.EventHandler(this.SimpleButton2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Folio del bono:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Cliente";
            // 
            // cmbcliente
            // 
            this.cmbcliente.FormattingEnabled = true;
            this.cmbcliente.Location = new System.Drawing.Point(9, 27);
            this.cmbcliente.Name = "cmbcliente";
            this.cmbcliente.Size = new System.Drawing.Size(369, 21);
            this.cmbcliente.TabIndex = 0;
            this.cmbcliente.TextChanged += new System.EventHandler(this.Cmbcliente_TextChanged);
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPage3.Controls.Add(this.btnreasignar);
            this.tabPage3.Controls.Add(this.txtbono2);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Controls.Add(this.cmbcliente2);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(384, 137);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Re-asignar bono";
            // 
            // txtbono2
            // 
            this.txtbono2.Location = new System.Drawing.Point(9, 66);
            this.txtbono2.Name = "txtbono2";
            this.txtbono2.Size = new System.Drawing.Size(133, 20);
            this.txtbono2.TabIndex = 19;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 50);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 18;
            this.label4.Text = "Folio del bono:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "Cliente Nuevo:";
            // 
            // cmbcliente2
            // 
            this.cmbcliente2.FormattingEnabled = true;
            this.cmbcliente2.Location = new System.Drawing.Point(9, 26);
            this.cmbcliente2.Name = "cmbcliente2";
            this.cmbcliente2.Size = new System.Drawing.Size(369, 21);
            this.cmbcliente2.TabIndex = 16;
            // 
            // btnreasignar
            // 
            this.btnreasignar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnreasignar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.btnreasignar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnreasignar.Location = new System.Drawing.Point(270, 80);
            this.btnreasignar.Name = "btnreasignar";
            this.btnreasignar.Size = new System.Drawing.Size(108, 51);
            this.btnreasignar.TabIndex = 20;
            this.btnreasignar.Text = "Re-asignar";
            this.btnreasignar.Click += new System.EventHandler(this.Btnreasignar_Click);
            // 
            // Subirbonos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(417, 175);
            this.Controls.Add(this.tabControl1);
            this.Name = "Subirbonos";
            this.Text = "Subirbonos";
            this.Load += new System.EventHandler(this.Subirbonos_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioFinal.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUnFolio.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioInicial.Properties)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private DevExpress.XtraEditors.TextEdit txtFolioFinal;
        private DevExpress.XtraEditors.CheckEdit chkUnFolio;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private DevExpress.XtraEditors.TextEdit txtFolioInicial;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private System.Windows.Forms.TextBox txtfolio;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbcliente;
        private System.Windows.Forms.TextBox txtmonto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabPage tabPage3;
        private DevExpress.XtraEditors.SimpleButton btnreasignar;
        private System.Windows.Forms.TextBox txtbono2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbcliente2;
    }
}