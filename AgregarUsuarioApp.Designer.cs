
namespace ValesOro
{
    partial class AgregarUsuarioApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AgregarUsuarioApp));
            this.cmbdist = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblnombreusu = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblcontra = new System.Windows.Forms.Label();
            this.btnAsignar = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            // 
            // cmbdist
            // 
            this.cmbdist.FormattingEnabled = true;
            this.cmbdist.Location = new System.Drawing.Point(12, 31);
            this.cmbdist.Name = "cmbdist";
            this.cmbdist.Size = new System.Drawing.Size(344, 21);
            this.cmbdist.TabIndex = 0;
            this.cmbdist.SelectedIndexChanged += new System.EventHandler(this.cmbdist_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Distribuidores";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nombre de usuario:";
            // 
            // lblnombreusu
            // 
            this.lblnombreusu.AutoSize = true;
            this.lblnombreusu.Location = new System.Drawing.Point(112, 77);
            this.lblnombreusu.Name = "lblnombreusu";
            this.lblnombreusu.Size = new System.Drawing.Size(10, 13);
            this.lblnombreusu.TabIndex = 3;
            this.lblnombreusu.Text = " ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 103);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Contraseña:";
            // 
            // lblcontra
            // 
            this.lblcontra.AutoSize = true;
            this.lblcontra.Location = new System.Drawing.Point(112, 103);
            this.lblcontra.Name = "lblcontra";
            this.lblcontra.Size = new System.Drawing.Size(10, 13);
            this.lblcontra.TabIndex = 5;
            this.lblcontra.Text = " ";
            // 
            // btnAsignar
            // 
            this.btnAsignar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAsignar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAsignar.ImageOptions.Image")));
            this.btnAsignar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnAsignar.Location = new System.Drawing.Point(214, 65);
            this.btnAsignar.Name = "btnAsignar";
            this.btnAsignar.Size = new System.Drawing.Size(142, 51);
            this.btnAsignar.TabIndex = 15;
            this.btnAsignar.Text = "Generar Usuario";
            this.btnAsignar.Click += new System.EventHandler(this.btnAsignar_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButton1.Enabled = false;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton1.Location = new System.Drawing.Point(12, 132);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(154, 51);
            this.simpleButton1.TabIndex = 16;
            this.simpleButton1.Text = "Reiniciar Contraseña";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // AgregarUsuarioApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 195);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.btnAsignar);
            this.Controls.Add(this.lblcontra);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblnombreusu);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbdist);
            this.Name = "AgregarUsuarioApp";
            this.Text = "AgregarUsuarioApp";
            this.Load += new System.EventHandler(this.AgregarUsuarioApp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbdist;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblnombreusu;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblcontra;
        private DevExpress.XtraEditors.SimpleButton btnAsignar;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}