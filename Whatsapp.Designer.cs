namespace ValesOro
{
    partial class Whatsapp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Whatsapp));
            this.txtpara = new System.Windows.Forms.TextBox();
            this.btnenviar = new DevExpress.XtraEditors.SimpleButton();
            this.txtmensaje = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtpara
            // 
            this.txtpara.Location = new System.Drawing.Point(14, 30);
            this.txtpara.Name = "txtpara";
            this.txtpara.Size = new System.Drawing.Size(188, 20);
            this.txtpara.TabIndex = 0;
            // 
            // btnenviar
            // 
            this.btnenviar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnenviar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnenviar.ImageOptions.Image")));
            this.btnenviar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnenviar.Location = new System.Drawing.Point(43, 157);
            this.btnenviar.Name = "btnenviar";
            this.btnenviar.Size = new System.Drawing.Size(126, 51);
            this.btnenviar.TabIndex = 4;
            this.btnenviar.Text = "Enviar";
            this.btnenviar.Click += new System.EventHandler(this.Btnenviar_Click);
            // 
            // txtmensaje
            // 
            this.txtmensaje.Location = new System.Drawing.Point(14, 79);
            this.txtmensaje.Multiline = true;
            this.txtmensaje.Name = "txtmensaje";
            this.txtmensaje.Size = new System.Drawing.Size(188, 72);
            this.txtmensaje.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Mensaje:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Para:";
            // 
            // Whatsapp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(214, 216);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtmensaje);
            this.Controls.Add(this.btnenviar);
            this.Controls.Add(this.txtpara);
            this.Name = "Whatsapp";
            this.Text = "Whatsapp";
            this.Load += new System.EventHandler(this.Whatsapp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtpara;
        private DevExpress.XtraEditors.SimpleButton btnenviar;
        private System.Windows.Forms.TextBox txtmensaje;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}