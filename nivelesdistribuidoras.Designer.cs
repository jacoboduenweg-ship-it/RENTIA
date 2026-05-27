namespace ValesOro
{
    partial class nivelesdistribuidoras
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(nivelesdistribuidoras));
            this.label1 = new System.Windows.Forms.Label();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.cmbdist = new System.Windows.Forms.ComboBox();
            this.cmbniveles = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Distribuidor:";
            this.label1.Click += new System.EventHandler(this.Label1_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(16, 84);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(121, 51);
            this.btnGuardar.TabIndex = 5;
            this.btnGuardar.Text = "Cambiar nivel";
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // cmbdist
            // 
            this.cmbdist.FormattingEnabled = true;
            this.cmbdist.Location = new System.Drawing.Point(78, 10);
            this.cmbdist.Name = "cmbdist";
            this.cmbdist.Size = new System.Drawing.Size(348, 21);
            this.cmbdist.TabIndex = 6;
            this.cmbdist.SelectedIndexChanged += new System.EventHandler(this.Cmbdist_SelectedIndexChanged);
            // 
            // cmbniveles
            // 
            this.cmbniveles.FormattingEnabled = true;
            this.cmbniveles.Location = new System.Drawing.Point(78, 46);
            this.cmbniveles.Name = "cmbniveles";
            this.cmbniveles.Size = new System.Drawing.Size(187, 21);
            this.cmbniveles.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Nivel:";
            // 
            // nivelesdistribuidoras
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(447, 138);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbniveles);
            this.Controls.Add(this.cmbdist);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.label1);
            this.Name = "nivelesdistribuidoras";
            this.Text = "nivelesdistribuidoras";
            this.Load += new System.EventHandler(this.Nivelesdistribuidoras_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private System.Windows.Forms.ComboBox cmbdist;
        private System.Windows.Forms.ComboBox cmbniveles;
        private System.Windows.Forms.Label label2;
    }
}