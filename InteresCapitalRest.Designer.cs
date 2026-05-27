namespace ValesOro
{
    partial class InteresCapitalRest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InteresCapitalRest));
            this.dgvpagares = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.dgvinfo = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblprestamo = new System.Windows.Forms.Label();
            this.lblpagar = new System.Windows.Forms.Label();
            this.lblcappagado = new System.Windows.Forms.Label();
            this.lblcaprest = new System.Windows.Forms.Label();
            this.lblintpagado = new System.Windows.Forms.Label();
            this.lblintrest = new System.Windows.Forms.Label();
            this.lblinteres = new System.Windows.Forms.Label();
            this.lblcomision = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpagares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvinfo)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvpagares
            // 
            this.dgvpagares.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpagares.Location = new System.Drawing.Point(12, 45);
            this.dgvpagares.Name = "dgvpagares";
            this.dgvpagares.Size = new System.Drawing.Size(764, 285);
            this.dgvpagares.TabIndex = 0;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(12, 12);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(277, 21);
            this.comboBox1.TabIndex = 1;
            // 
            // simpleButton1
            // 
            this.simpleButton1.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.ImageToTextIndent = 5;
            this.simpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton1.Location = new System.Drawing.Point(304, 4);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(109, 35);
            this.simpleButton1.TabIndex = 60;
            this.simpleButton1.Text = "BUSCAR";
            this.simpleButton1.Click += new System.EventHandler(this.SimpleButton1_Click);
            // 
            // simpleButton2
            // 
            this.simpleButton2.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.ImageOptions.ImageToTextIndent = 5;
            this.simpleButton2.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton2.Location = new System.Drawing.Point(651, 344);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(125, 49);
            this.simpleButton2.TabIndex = 61;
            this.simpleButton2.Text = "REPORTE";
            this.simpleButton2.Click += new System.EventHandler(this.SimpleButton2_Click);
            // 
            // dgvinfo
            // 
            this.dgvinfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvinfo.Location = new System.Drawing.Point(627, 45);
            this.dgvinfo.Name = "dgvinfo";
            this.dgvinfo.Size = new System.Drawing.Size(149, 142);
            this.dgvinfo.TabIndex = 62;
            this.dgvinfo.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(242, 362);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 63;
            this.label1.Text = "Total interes:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(242, 425);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 13);
            this.label2.TabIndex = 64;
            this.label2.Text = "Total interes restante:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(242, 392);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 13);
            this.label3.TabIndex = 65;
            this.label3.Text = "Total interes pagado";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(35, 456);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 13);
            this.label4.TabIndex = 66;
            this.label4.Text = "Total capital restante:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(35, 425);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 13);
            this.label5.TabIndex = 67;
            this.label5.Text = "Total capital pagado: ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(35, 392);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 13);
            this.label6.TabIndex = 68;
            this.label6.Text = "Total a pagar:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(35, 362);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 13);
            this.label7.TabIndex = 69;
            this.label7.Text = "Total prestamos:";
            // 
            // lblprestamo
            // 
            this.lblprestamo.AutoSize = true;
            this.lblprestamo.Location = new System.Drawing.Point(145, 362);
            this.lblprestamo.Name = "lblprestamo";
            this.lblprestamo.Size = new System.Drawing.Size(10, 13);
            this.lblprestamo.TabIndex = 76;
            this.lblprestamo.Text = " ";
            // 
            // lblpagar
            // 
            this.lblpagar.AutoSize = true;
            this.lblpagar.Location = new System.Drawing.Point(145, 392);
            this.lblpagar.Name = "lblpagar";
            this.lblpagar.Size = new System.Drawing.Size(10, 13);
            this.lblpagar.TabIndex = 75;
            this.lblpagar.Text = " ";
            // 
            // lblcappagado
            // 
            this.lblcappagado.AutoSize = true;
            this.lblcappagado.Location = new System.Drawing.Point(145, 425);
            this.lblcappagado.Name = "lblcappagado";
            this.lblcappagado.Size = new System.Drawing.Size(10, 13);
            this.lblcappagado.TabIndex = 74;
            this.lblcappagado.Text = " ";
            // 
            // lblcaprest
            // 
            this.lblcaprest.AutoSize = true;
            this.lblcaprest.Location = new System.Drawing.Point(145, 456);
            this.lblcaprest.Name = "lblcaprest";
            this.lblcaprest.Size = new System.Drawing.Size(10, 13);
            this.lblcaprest.TabIndex = 73;
            this.lblcaprest.Text = " ";
            // 
            // lblintpagado
            // 
            this.lblintpagado.AutoSize = true;
            this.lblintpagado.Location = new System.Drawing.Point(352, 392);
            this.lblintpagado.Name = "lblintpagado";
            this.lblintpagado.Size = new System.Drawing.Size(10, 13);
            this.lblintpagado.TabIndex = 72;
            this.lblintpagado.Text = " ";
            // 
            // lblintrest
            // 
            this.lblintrest.AutoSize = true;
            this.lblintrest.Location = new System.Drawing.Point(352, 425);
            this.lblintrest.Name = "lblintrest";
            this.lblintrest.Size = new System.Drawing.Size(10, 13);
            this.lblintrest.TabIndex = 71;
            this.lblintrest.Text = " ";
            // 
            // lblinteres
            // 
            this.lblinteres.AutoSize = true;
            this.lblinteres.Location = new System.Drawing.Point(352, 362);
            this.lblinteres.Name = "lblinteres";
            this.lblinteres.Size = new System.Drawing.Size(10, 13);
            this.lblinteres.TabIndex = 70;
            this.lblinteres.Text = " ";
            // 
            // lblcomision
            // 
            this.lblcomision.AutoSize = true;
            this.lblcomision.Location = new System.Drawing.Point(352, 456);
            this.lblcomision.Name = "lblcomision";
            this.lblcomision.Size = new System.Drawing.Size(10, 13);
            this.lblcomision.TabIndex = 78;
            this.lblcomision.Text = " ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(242, 456);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 13);
            this.label9.TabIndex = 77;
            this.label9.Text = "Total comision:";
            // 
            // InteresCapitalRest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(791, 478);
            this.Controls.Add(this.lblcomision);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lblprestamo);
            this.Controls.Add(this.lblpagar);
            this.Controls.Add(this.lblcappagado);
            this.Controls.Add(this.lblcaprest);
            this.Controls.Add(this.lblintpagado);
            this.Controls.Add(this.lblintrest);
            this.Controls.Add(this.lblinteres);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvinfo);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.dgvpagares);
            this.Name = "InteresCapitalRest";
            this.Text = " ";
            this.Load += new System.EventHandler(this.InteresCapitalRest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvpagares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvinfo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvpagares;
        private System.Windows.Forms.ComboBox comboBox1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.DataGridView dgvinfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblprestamo;
        private System.Windows.Forms.Label lblpagar;
        private System.Windows.Forms.Label lblcappagado;
        private System.Windows.Forms.Label lblcaprest;
        private System.Windows.Forms.Label lblintpagado;
        private System.Windows.Forms.Label lblintrest;
        private System.Windows.Forms.Label lblinteres;
        private System.Windows.Forms.Label lblcomision;
        private System.Windows.Forms.Label label9;
    }
}