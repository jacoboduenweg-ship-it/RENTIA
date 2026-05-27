namespace ValesOro
{
    partial class InteresCapRest2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InteresCapRest2));
            this.lbltotalinteres = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblbtotalcapital = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbltotalmonto = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbmorosas = new System.Windows.Forms.RadioButton();
            this.rdbactivos = new System.Windows.Forms.RadioButton();
            this.rdbtodos = new System.Windows.Forms.RadioButton();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.distribuidor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.apagar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.interes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.capital = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prestado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.capitalrest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Interestotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.interesrest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.lblprestado = new System.Windows.Forms.Label();
            this.comisiones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            this.SuspendLayout();
            // 
            // lbltotalinteres
            // 
            this.lbltotalinteres.AutoSize = true;
            this.lbltotalinteres.Location = new System.Drawing.Point(102, 397);
            this.lbltotalinteres.Name = "lbltotalinteres";
            this.lbltotalinteres.Size = new System.Drawing.Size(35, 13);
            this.lbltotalinteres.TabIndex = 81;
            this.lbltotalinteres.Text = "label6";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(17, 415);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 13);
            this.label5.TabIndex = 80;
            this.label5.Text = "Total Capital:";
            // 
            // lblbtotalcapital
            // 
            this.lblbtotalcapital.AutoSize = true;
            this.lblbtotalcapital.Location = new System.Drawing.Point(102, 415);
            this.lblbtotalcapital.Name = "lblbtotalcapital";
            this.lblbtotalcapital.Size = new System.Drawing.Size(35, 13);
            this.lblbtotalcapital.TabIndex = 79;
            this.lblbtotalcapital.Text = "label4";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 433);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 78;
            this.label3.Text = "Total Monto:";
            // 
            // lbltotalmonto
            // 
            this.lbltotalmonto.AutoSize = true;
            this.lbltotalmonto.Location = new System.Drawing.Point(102, 433);
            this.lbltotalmonto.Name = "lbltotalmonto";
            this.lbltotalmonto.Size = new System.Drawing.Size(35, 13);
            this.lbltotalmonto.TabIndex = 77;
            this.lbltotalmonto.Text = "label2";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 397);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 76;
            this.label1.Text = "Total Interes:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbmorosas);
            this.groupBox1.Controls.Add(this.rdbactivos);
            this.groupBox1.Controls.Add(this.rdbtodos);
            this.groupBox1.Location = new System.Drawing.Point(14, -2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(220, 44);
            this.groupBox1.TabIndex = 75;
            this.groupBox1.TabStop = false;
            // 
            // rdbmorosas
            // 
            this.rdbmorosas.AutoSize = true;
            this.rdbmorosas.Location = new System.Drawing.Point(78, 14);
            this.rdbmorosas.Name = "rdbmorosas";
            this.rdbmorosas.Size = new System.Drawing.Size(65, 17);
            this.rdbmorosas.TabIndex = 64;
            this.rdbmorosas.Text = "Morosos";
            this.rdbmorosas.UseVisualStyleBackColor = true;
            this.rdbmorosas.CheckedChanged += new System.EventHandler(this.Rdbmorosas_CheckedChanged);
            // 
            // rdbactivos
            // 
            this.rdbactivos.AutoSize = true;
            this.rdbactivos.Location = new System.Drawing.Point(12, 14);
            this.rdbactivos.Name = "rdbactivos";
            this.rdbactivos.Size = new System.Drawing.Size(60, 17);
            this.rdbactivos.TabIndex = 63;
            this.rdbactivos.Text = "Activos";
            this.rdbactivos.UseVisualStyleBackColor = true;
            this.rdbactivos.CheckedChanged += new System.EventHandler(this.Rdbactivos_CheckedChanged);
            // 
            // rdbtodos
            // 
            this.rdbtodos.AutoSize = true;
            this.rdbtodos.Checked = true;
            this.rdbtodos.Location = new System.Drawing.Point(150, 14);
            this.rdbtodos.Name = "rdbtodos";
            this.rdbtodos.Size = new System.Drawing.Size(55, 17);
            this.rdbtodos.TabIndex = 65;
            this.rdbtodos.TabStop = true;
            this.rdbtodos.Text = "Todos";
            this.rdbtodos.UseVisualStyleBackColor = true;
            this.rdbtodos.CheckedChanged += new System.EventHandler(this.Rdbtodos_CheckedChanged);
            // 
            // simpleButton2
            // 
            this.simpleButton2.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.ImageOptions.ImageToTextIndent = 5;
            this.simpleButton2.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton2.Location = new System.Drawing.Point(833, 400);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(125, 49);
            this.simpleButton2.TabIndex = 74;
            this.simpleButton2.Text = "REPORTE";
            this.simpleButton2.Click += new System.EventHandler(this.SimpleButton2_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.distribuidor,
            this.apagar,
            this.interes,
            this.capital,
            this.prestado,
            this.capitalrest,
            this.Interestotal,
            this.interesrest,
            this.comisiones});
            this.dataGridView1.Location = new System.Drawing.Point(12, 48);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(946, 346);
            this.dataGridView1.TabIndex = 73;
            // 
            // distribuidor
            // 
            this.distribuidor.HeaderText = "DISTRIBUIDORES";
            this.distribuidor.Name = "distribuidor";
            this.distribuidor.ReadOnly = true;
            // 
            // apagar
            // 
            this.apagar.HeaderText = "CAPITAL PRESTADO";
            this.apagar.Name = "apagar";
            this.apagar.ReadOnly = true;
            // 
            // interes
            // 
            this.interes.HeaderText = "TOTAL A PAGAR";
            this.interes.Name = "interes";
            this.interes.ReadOnly = true;
            // 
            // capital
            // 
            this.capital.HeaderText = "CAPITAL PAGADO";
            this.capital.Name = "capital";
            this.capital.ReadOnly = true;
            // 
            // prestado
            // 
            this.prestado.HeaderText = "SALDO INSOLUTO";
            this.prestado.Name = "prestado";
            this.prestado.ReadOnly = true;
            // 
            // capitalrest
            // 
            this.capitalrest.HeaderText = "INTERES TOTAL";
            this.capitalrest.Name = "capitalrest";
            this.capitalrest.ReadOnly = true;
            // 
            // Interestotal
            // 
            this.Interestotal.HeaderText = "INTERES PAGADO";
            this.Interestotal.Name = "Interestotal";
            this.Interestotal.ReadOnly = true;
            // 
            // interesrest
            // 
            this.interesrest.HeaderText = "INTERES RESTANTE";
            this.interesrest.Name = "interesrest";
            this.interesrest.ReadOnly = true;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(417, 202);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(115, 140);
            this.dataGridView2.TabIndex = 82;
            this.dataGridView2.Visible = false;
            // 
            // dataGridView3
            // 
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Location = new System.Drawing.Point(254, 202);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.Size = new System.Drawing.Size(115, 140);
            this.dataGridView3.TabIndex = 83;
            this.dataGridView3.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 452);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 13);
            this.label2.TabIndex = 85;
            this.label2.Text = "Total Prestado:";
            // 
            // lblprestado
            // 
            this.lblprestado.AutoSize = true;
            this.lblprestado.Location = new System.Drawing.Point(102, 452);
            this.lblprestado.Name = "lblprestado";
            this.lblprestado.Size = new System.Drawing.Size(35, 13);
            this.lblprestado.TabIndex = 84;
            this.lblprestado.Text = "label2";
            // 
            // comisiones
            // 
            this.comisiones.HeaderText = "COMISION";
            this.comisiones.Name = "comisiones";
            this.comisiones.ReadOnly = true;
            // 
            // InteresCapRest2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(974, 485);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblprestado);
            this.Controls.Add(this.dataGridView3);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.lbltotalinteres);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblbtotalcapital);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbltotalmonto);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.dataGridView1);
            this.Name = "InteresCapRest2";
            this.Text = "InteresCapRest2";
            this.Load += new System.EventHandler(this.InteresCapRest2_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltotalinteres;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblbtotalcapital;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbltotalmonto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdbmorosas;
        private System.Windows.Forms.RadioButton rdbtodos;
        private System.Windows.Forms.RadioButton rdbactivos;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblprestado;
        private System.Windows.Forms.DataGridViewTextBoxColumn distribuidor;
        private System.Windows.Forms.DataGridViewTextBoxColumn apagar;
        private System.Windows.Forms.DataGridViewTextBoxColumn interes;
        private System.Windows.Forms.DataGridViewTextBoxColumn capital;
        private System.Windows.Forms.DataGridViewTextBoxColumn prestado;
        private System.Windows.Forms.DataGridViewTextBoxColumn capitalrest;
        private System.Windows.Forms.DataGridViewTextBoxColumn Interestotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn interesrest;
        private System.Windows.Forms.DataGridViewTextBoxColumn comisiones;
    }
}