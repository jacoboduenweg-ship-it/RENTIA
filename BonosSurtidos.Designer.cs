namespace ValesOro
{
    partial class BonosSurtidos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BonosSurtidos));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.fecha1 = new System.Windows.Forms.DateTimePicker();
            this.fecha2 = new System.Windows.Forms.DateTimePicker();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbasignados = new System.Windows.Forms.RadioButton();
            this.rdbcanjeados = new System.Windows.Forms.RadioButton();
            this.rdbalta = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.lbltotal = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblnumbonos = new System.Windows.Forms.Label();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(15, 119);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(763, 306);
            this.dataGridView1.TabIndex = 0;
            // 
            // fecha1
            // 
            this.fecha1.Location = new System.Drawing.Point(12, 33);
            this.fecha1.Name = "fecha1";
            this.fecha1.Size = new System.Drawing.Size(200, 20);
            this.fecha1.TabIndex = 1;
            // 
            // fecha2
            // 
            this.fecha2.Location = new System.Drawing.Point(231, 33);
            this.fecha2.Name = "fecha2";
            this.fecha2.Size = new System.Drawing.Size(200, 20);
            this.fecha2.TabIndex = 2;
            // 
            // btnGuardar
            // 
            this.btnGuardar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(672, 34);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(106, 51);
            this.btnGuardar.TabIndex = 14;
            this.btnGuardar.Text = "Buscar";
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 15;
            this.label1.Text = "Fecha Inicial";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(228, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 16;
            this.label2.Text = "Fecha Final";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbasignados);
            this.groupBox1.Controls.Add(this.rdbcanjeados);
            this.groupBox1.Controls.Add(this.rdbalta);
            this.groupBox1.Location = new System.Drawing.Point(437, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(132, 84);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = " ";
            // 
            // rdbasignados
            // 
            this.rdbasignados.AutoSize = true;
            this.rdbasignados.Location = new System.Drawing.Point(7, 39);
            this.rdbasignados.Name = "rdbasignados";
            this.rdbasignados.Size = new System.Drawing.Size(106, 17);
            this.rdbasignados.TabIndex = 2;
            this.rdbasignados.TabStop = true;
            this.rdbasignados.Text = "Bonos asignados";
            this.rdbasignados.UseVisualStyleBackColor = true;
            // 
            // rdbcanjeados
            // 
            this.rdbcanjeados.AutoSize = true;
            this.rdbcanjeados.Location = new System.Drawing.Point(7, 62);
            this.rdbcanjeados.Name = "rdbcanjeados";
            this.rdbcanjeados.Size = new System.Drawing.Size(107, 17);
            this.rdbcanjeados.TabIndex = 1;
            this.rdbcanjeados.TabStop = true;
            this.rdbcanjeados.Text = "Bonos canjeados";
            this.rdbcanjeados.UseVisualStyleBackColor = true;
            // 
            // rdbalta
            // 
            this.rdbalta.AutoSize = true;
            this.rdbalta.Location = new System.Drawing.Point(7, 16);
            this.rdbalta.Name = "rdbalta";
            this.rdbalta.Size = new System.Drawing.Size(117, 17);
            this.rdbalta.TabIndex = 0;
            this.rdbalta.TabStop = true;
            this.rdbalta.Text = "Bonos dado de alta";
            this.rdbalta.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(454, 450);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 18;
            this.label3.Text = "Num. bonos:";
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Location = new System.Drawing.Point(526, 488);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(35, 13);
            this.lbltotal.TabIndex = 19;
            this.lbltotal.Text = "label4";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(452, 488);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 13);
            this.label5.TabIndex = 20;
            this.label5.Text = "Total bonos:";
            // 
            // lblnumbonos
            // 
            this.lblnumbonos.AutoSize = true;
            this.lblnumbonos.Location = new System.Drawing.Point(526, 450);
            this.lblnumbonos.Name = "lblnumbonos";
            this.lblnumbonos.Size = new System.Drawing.Size(35, 13);
            this.lblnumbonos.TabIndex = 21;
            this.lblnumbonos.Text = "label6";
            // 
            // simpleButton1
            // 
            this.simpleButton1.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton1.Location = new System.Drawing.Point(672, 450);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(106, 51);
            this.simpleButton1.TabIndex = 22;
            this.simpleButton1.Text = "Imprimir";
            this.simpleButton1.Click += new System.EventHandler(this.SimpleButton1_Click);
            // 
            // BonosSurtidos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(795, 521);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.lblnumbonos);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.fecha2);
            this.Controls.Add(this.fecha1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "BonosSurtidos";
            this.Text = "BonosSurtidos";
            this.Load += new System.EventHandler(this.BonosSurtidos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DateTimePicker fecha1;
        private System.Windows.Forms.DateTimePicker fecha2;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdbasignados;
        private System.Windows.Forms.RadioButton rdbcanjeados;
        private System.Windows.Forms.RadioButton rdbalta;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblnumbonos;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}