
namespace ValesOro
{
    partial class AsignarValeApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AsignarValeApp));
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.prgAsignacionVales = new DevExpress.XtraEditors.ProgressBarControl();
            this.txtFolioFinal = new DevExpress.XtraEditors.TextEdit();
            this.chkUnFolio = new DevExpress.XtraEditors.CheckEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.txtFolioInicial = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.cmbdist = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.prgAsignacionVales.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioFinal.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUnFolio.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioInicial.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // simpleButton1
            // 
            this.simpleButton1.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton1.Location = new System.Drawing.Point(347, 64);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(115, 51);
            this.simpleButton1.TabIndex = 18;
            this.simpleButton1.Text = "Dar de Baja";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // prgAsignacionVales
            // 
            this.prgAsignacionVales.Location = new System.Drawing.Point(15, 127);
            this.prgAsignacionVales.Name = "prgAsignacionVales";
            this.prgAsignacionVales.Properties.ShowTitle = true;
            this.prgAsignacionVales.Properties.Step = 1;
            this.prgAsignacionVales.Size = new System.Drawing.Size(447, 18);
            this.prgAsignacionVales.TabIndex = 17;
            // 
            // txtFolioFinal
            // 
            this.txtFolioFinal.Location = new System.Drawing.Point(362, 38);
            this.txtFolioFinal.Name = "txtFolioFinal";
            this.txtFolioFinal.Properties.Mask.EditMask = "n0";
            this.txtFolioFinal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtFolioFinal.Size = new System.Drawing.Size(100, 20);
            this.txtFolioFinal.TabIndex = 14;
            // 
            // chkUnFolio
            // 
            this.chkUnFolio.Location = new System.Drawing.Point(15, 80);
            this.chkUnFolio.Name = "chkUnFolio";
            this.chkUnFolio.Properties.Caption = "Un solo folio";
            this.chkUnFolio.Size = new System.Drawing.Size(129, 19);
            this.chkUnFolio.TabIndex = 16;
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(255, 42);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(96, 13);
            this.labelControl3.TabIndex = 13;
            this.labelControl3.Text = "Folio Final VIRTUAL:";
            // 
            // btnGuardar
            // 
            this.btnGuardar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(245, 64);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(96, 51);
            this.btnGuardar.TabIndex = 15;
            this.btnGuardar.Text = "Asignar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // txtFolioInicial
            // 
            this.txtFolioInicial.Location = new System.Drawing.Point(129, 39);
            this.txtFolioInicial.Name = "txtFolioInicial";
            this.txtFolioInicial.Properties.Mask.EditMask = "n0";
            this.txtFolioInicial.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtFolioInicial.Size = new System.Drawing.Size(100, 20);
            this.txtFolioInicial.TabIndex = 11;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(15, 15);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(72, 13);
            this.labelControl1.TabIndex = 12;
            this.labelControl1.Text = "Distribuidor(a):";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(15, 41);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(101, 13);
            this.labelControl2.TabIndex = 10;
            this.labelControl2.Text = "Folio Inicial VIRTUAL:";
            // 
            // cmbdist
            // 
            this.cmbdist.FormattingEnabled = true;
            this.cmbdist.Location = new System.Drawing.Point(93, 12);
            this.cmbdist.Name = "cmbdist";
            this.cmbdist.Size = new System.Drawing.Size(368, 21);
            this.cmbdist.TabIndex = 19;
            // 
            // AsignarValeApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(473, 157);
            this.Controls.Add(this.cmbdist);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.prgAsignacionVales);
            this.Controls.Add(this.txtFolioFinal);
            this.Controls.Add(this.chkUnFolio);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtFolioInicial);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.labelControl2);
            this.Name = "AsignarValeApp";
            this.Text = "AsignarValeApp";
            this.Load += new System.EventHandler(this.AsignarValeApp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.prgAsignacionVales.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioFinal.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUnFolio.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioInicial.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.ProgressBarControl prgAsignacionVales;
        private DevExpress.XtraEditors.TextEdit txtFolioFinal;
        private DevExpress.XtraEditors.CheckEdit chkUnFolio;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private DevExpress.XtraEditors.TextEdit txtFolioInicial;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private System.Windows.Forms.ComboBox cmbdist;
    }
}