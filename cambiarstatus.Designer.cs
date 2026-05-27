
namespace ValesOro
{
    partial class cambiarstatus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cambiarstatus));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnCargarDatos = new DevExpress.XtraEditors.SimpleButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtvale = new System.Windows.Forms.TextBox();
            this.rdbactivo = new System.Windows.Forms.RadioButton();
            this.rbdcancelado = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdbelect = new System.Windows.Forms.RadioButton();
            this.rdbfisico = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.btnCargarDatos);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtvale);
            this.groupBox1.Controls.Add(this.rdbactivo);
            this.groupBox1.Controls.Add(this.rbdcancelado);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(146, 296);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = " ";
            // 
            // btnCargarDatos
            // 
            this.btnCargarDatos.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnCargarDatos.ImageOptions.Image")));
            this.btnCargarDatos.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnCargarDatos.Location = new System.Drawing.Point(20, 243);
            this.btnCargarDatos.Name = "btnCargarDatos";
            this.btnCargarDatos.Size = new System.Drawing.Size(117, 35);
            this.btnCargarDatos.TabIndex = 44;
            this.btnCargarDatos.Text = "Cambiar status";
            this.btnCargarDatos.Click += new System.EventHandler(this.btnCargarDatos_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Status";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "NUMERO VALE";
            // 
            // txtvale
            // 
            this.txtvale.Location = new System.Drawing.Point(20, 37);
            this.txtvale.Name = "txtvale";
            this.txtvale.Size = new System.Drawing.Size(100, 20);
            this.txtvale.TabIndex = 1;
            // 
            // rdbactivo
            // 
            this.rdbactivo.AutoSize = true;
            this.rdbactivo.Location = new System.Drawing.Point(20, 91);
            this.rdbactivo.Name = "rdbactivo";
            this.rdbactivo.Size = new System.Drawing.Size(67, 17);
            this.rdbactivo.TabIndex = 1;
            this.rdbactivo.TabStop = true;
            this.rdbactivo.Text = "Activado";
            this.rdbactivo.UseVisualStyleBackColor = true;
            // 
            // rbdcancelado
            // 
            this.rbdcancelado.AutoSize = true;
            this.rbdcancelado.Location = new System.Drawing.Point(20, 114);
            this.rbdcancelado.Name = "rbdcancelado";
            this.rbdcancelado.Size = new System.Drawing.Size(76, 17);
            this.rbdcancelado.TabIndex = 2;
            this.rbdcancelado.TabStop = true;
            this.rbdcancelado.Text = "Cancelado";
            this.rbdcancelado.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdbelect);
            this.groupBox2.Controls.Add(this.rdbfisico);
            this.groupBox2.Location = new System.Drawing.Point(6, 147);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(134, 77);
            this.groupBox2.TabIndex = 45;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Tipo de vale";
            // 
            // rdbelect
            // 
            this.rdbelect.AutoSize = true;
            this.rdbelect.Location = new System.Drawing.Point(14, 31);
            this.rdbelect.Name = "rdbelect";
            this.rdbelect.Size = new System.Drawing.Size(78, 17);
            this.rdbelect.TabIndex = 3;
            this.rdbelect.TabStop = true;
            this.rdbelect.Text = "Electronico";
            this.rdbelect.UseVisualStyleBackColor = true;
            // 
            // rdbfisico
            // 
            this.rdbfisico.AutoSize = true;
            this.rdbfisico.Location = new System.Drawing.Point(14, 54);
            this.rdbfisico.Name = "rdbfisico";
            this.rdbfisico.Size = new System.Drawing.Size(52, 17);
            this.rdbfisico.TabIndex = 4;
            this.rdbfisico.TabStop = true;
            this.rdbfisico.Text = "Fisico";
            this.rdbfisico.UseVisualStyleBackColor = true;
            // 
            // cambiarstatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(174, 320);
            this.Controls.Add(this.groupBox1);
            this.Name = "cambiarstatus";
            this.Text = "cambiarstatus";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private DevExpress.XtraEditors.SimpleButton btnCargarDatos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtvale;
        private System.Windows.Forms.RadioButton rdbactivo;
        private System.Windows.Forms.RadioButton rbdcancelado;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdbelect;
        private System.Windows.Forms.RadioButton rdbfisico;
    }
}