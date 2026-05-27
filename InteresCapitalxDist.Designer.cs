namespace ValesOro
{
    partial class InteresCapitalxDist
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InteresCapitalxDist));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.rdbactivos = new System.Windows.Forms.RadioButton();
            this.rdbmorosas = new System.Windows.Forms.RadioButton();
            this.rdbtodos = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbltotalmonto = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblbtotalcapital = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbltotalinteres = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(10, 45);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(598, 346);
            this.dataGridView1.TabIndex = 0;
            // 
            // simpleButton2
            // 
            this.simpleButton2.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.ImageOptions.ImageToTextIndent = 5;
            this.simpleButton2.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton2.Location = new System.Drawing.Point(483, 397);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(125, 49);
            this.simpleButton2.TabIndex = 62;
            this.simpleButton2.Text = "REPORTE";
            this.simpleButton2.Click += new System.EventHandler(this.SimpleButton2_Click);
            // 
            // rdbactivos
            // 
            this.rdbactivos.AutoSize = true;
            this.rdbactivos.Location = new System.Drawing.Point(6, 0);
            this.rdbactivos.Name = "rdbactivos";
            this.rdbactivos.Size = new System.Drawing.Size(60, 17);
            this.rdbactivos.TabIndex = 63;
            this.rdbactivos.Text = "Activos";
            this.rdbactivos.UseVisualStyleBackColor = true;
            this.rdbactivos.CheckedChanged += new System.EventHandler(this.Rdbactivos_CheckedChanged);
            // 
            // rdbmorosas
            // 
            this.rdbmorosas.AutoSize = true;
            this.rdbmorosas.Location = new System.Drawing.Point(72, 0);
            this.rdbmorosas.Name = "rdbmorosas";
            this.rdbmorosas.Size = new System.Drawing.Size(65, 17);
            this.rdbmorosas.TabIndex = 64;
            this.rdbmorosas.Text = "Morosos";
            this.rdbmorosas.UseVisualStyleBackColor = true;
            this.rdbmorosas.CheckedChanged += new System.EventHandler(this.Rdbmorosas_CheckedChanged);
            // 
            // rdbtodos
            // 
            this.rdbtodos.AutoSize = true;
            this.rdbtodos.Checked = true;
            this.rdbtodos.Location = new System.Drawing.Point(144, 0);
            this.rdbtodos.Name = "rdbtodos";
            this.rdbtodos.Size = new System.Drawing.Size(55, 17);
            this.rdbtodos.TabIndex = 65;
            this.rdbtodos.TabStop = true;
            this.rdbtodos.Text = "Todos";
            this.rdbtodos.UseVisualStyleBackColor = true;
            this.rdbtodos.CheckedChanged += new System.EventHandler(this.Rdbtodos_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbmorosas);
            this.groupBox1.Controls.Add(this.rdbtodos);
            this.groupBox1.Controls.Add(this.rdbactivos);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(220, 20);
            this.groupBox1.TabIndex = 66;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 401);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 67;
            this.label1.Text = "Total Interes:";
            // 
            // lbltotalmonto
            // 
            this.lbltotalmonto.AutoSize = true;
            this.lbltotalmonto.Location = new System.Drawing.Point(90, 437);
            this.lbltotalmonto.Name = "lbltotalmonto";
            this.lbltotalmonto.Size = new System.Drawing.Size(35, 13);
            this.lbltotalmonto.TabIndex = 68;
            this.lbltotalmonto.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 437);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 69;
            this.label3.Text = "Total Monto:";
            // 
            // lblbtotalcapital
            // 
            this.lblbtotalcapital.AutoSize = true;
            this.lblbtotalcapital.Location = new System.Drawing.Point(90, 419);
            this.lblbtotalcapital.Name = "lblbtotalcapital";
            this.lblbtotalcapital.Size = new System.Drawing.Size(35, 13);
            this.lblbtotalcapital.TabIndex = 70;
            this.lblbtotalcapital.Text = "label4";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 419);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 13);
            this.label5.TabIndex = 71;
            this.label5.Text = "Total Capital:";
            // 
            // lbltotalinteres
            // 
            this.lbltotalinteres.AutoSize = true;
            this.lbltotalinteres.Location = new System.Drawing.Point(90, 401);
            this.lbltotalinteres.Name = "lbltotalinteres";
            this.lbltotalinteres.Size = new System.Drawing.Size(35, 13);
            this.lbltotalinteres.TabIndex = 72;
            this.lbltotalinteres.Text = "label6";
            // 
            // InteresCapitalxDist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 458);
            this.Controls.Add(this.lbltotalinteres);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblbtotalcapital);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbltotalmonto);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.dataGridView1);
            this.Name = "InteresCapitalxDist";
            this.Text = "InteresCapitalxDist";
            this.Load += new System.EventHandler(this.InteresCapitalxDist_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.RadioButton rdbactivos;
        private System.Windows.Forms.RadioButton rdbmorosas;
        private System.Windows.Forms.RadioButton rdbtodos;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbltotalmonto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblbtotalcapital;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbltotalinteres;
    }
}