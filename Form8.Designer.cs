namespace ValesOro
{
    partial class Form8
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtquincenas = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbdist = new System.Windows.Forms.RadioButton();
            this.rdbcliente = new System.Windows.Forms.RadioButton();
            this.txtdireccion = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnbuscarcliente = new System.Windows.Forms.Button();
            this.txtmonto = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbaviso = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbdist = new System.Windows.Forms.ComboBox();
            this.cmbcliente = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(35, 218);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "NUMERO DE QUINCENAS";
            // 
            // txtquincenas
            // 
            this.txtquincenas.Location = new System.Drawing.Point(31, 234);
            this.txtquincenas.Margin = new System.Windows.Forms.Padding(2);
            this.txtquincenas.Name = "txtquincenas";
            this.txtquincenas.Size = new System.Drawing.Size(146, 20);
            this.txtquincenas.TabIndex = 7;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbdist);
            this.groupBox1.Controls.Add(this.rdbcliente);
            this.groupBox1.Location = new System.Drawing.Point(349, 32);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(96, 62);
            this.groupBox1.TabIndex = 34;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Carta para:";
            // 
            // rdbdist
            // 
            this.rdbdist.AutoSize = true;
            this.rdbdist.Location = new System.Drawing.Point(4, 40);
            this.rdbdist.Margin = new System.Windows.Forms.Padding(2);
            this.rdbdist.Name = "rdbdist";
            this.rdbdist.Size = new System.Drawing.Size(77, 17);
            this.rdbdist.TabIndex = 2;
            this.rdbdist.TabStop = true;
            this.rdbdist.Text = "Distribuidor";
            this.rdbdist.UseVisualStyleBackColor = true;
            // 
            // rdbcliente
            // 
            this.rdbcliente.AutoSize = true;
            this.rdbcliente.Location = new System.Drawing.Point(4, 18);
            this.rdbcliente.Margin = new System.Windows.Forms.Padding(2);
            this.rdbcliente.Name = "rdbcliente";
            this.rdbcliente.Size = new System.Drawing.Size(57, 17);
            this.rdbcliente.TabIndex = 1;
            this.rdbcliente.TabStop = true;
            this.rdbcliente.Text = "Cliente";
            this.rdbcliente.UseVisualStyleBackColor = true;
            // 
            // txtdireccion
            // 
            this.txtdireccion.Location = new System.Drawing.Point(31, 177);
            this.txtdireccion.Margin = new System.Windows.Forms.Padding(2);
            this.txtdireccion.Name = "txtdireccion";
            this.txtdireccion.Size = new System.Drawing.Size(292, 20);
            this.txtdireccion.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(148, 161);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 13);
            this.label6.TabIndex = 33;
            this.label6.Text = "DIRECCION";
            // 
            // btnbuscarcliente
            // 
            this.btnbuscarcliente.Location = new System.Drawing.Point(51, 342);
            this.btnbuscarcliente.Margin = new System.Windows.Forms.Padding(2);
            this.btnbuscarcliente.Name = "btnbuscarcliente";
            this.btnbuscarcliente.Size = new System.Drawing.Size(116, 37);
            this.btnbuscarcliente.TabIndex = 10;
            this.btnbuscarcliente.Text = "Buscar ";
            this.btnbuscarcliente.UseVisualStyleBackColor = true;
            this.btnbuscarcliente.Click += new System.EventHandler(this.btnbuscarcliente_Click);
            // 
            // txtmonto
            // 
            this.txtmonto.Location = new System.Drawing.Point(180, 234);
            this.txtmonto.Margin = new System.Windows.Forms.Padding(2);
            this.txtmonto.Name = "txtmonto";
            this.txtmonto.Size = new System.Drawing.Size(143, 20);
            this.txtmonto.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(202, 218);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 13);
            this.label5.TabIndex = 31;
            this.label5.Text = "MONTO A PAGAR";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(133, 277);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 13);
            this.label4.TabIndex = 28;
            this.label4.Text = "TIPO DE AVISO";
            // 
            // cmbaviso
            // 
            this.cmbaviso.FormattingEnabled = true;
            this.cmbaviso.Items.AddRange(new object[] {
            "1er Aviso",
            "2do Aviso"});
            this.cmbaviso.Location = new System.Drawing.Point(31, 293);
            this.cmbaviso.Margin = new System.Windows.Forms.Padding(2);
            this.cmbaviso.Name = "cmbaviso";
            this.cmbaviso.Size = new System.Drawing.Size(292, 21);
            this.cmbaviso.TabIndex = 9;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(192, 342);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(110, 37);
            this.button1.TabIndex = 32;
            this.button1.Text = "GENERAR AVISO";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(148, 104);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 25;
            this.label3.Text = "CLIENTE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(136, 42);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 13);
            this.label2.TabIndex = 23;
            this.label2.Text = "DISTRIBUIDOR";
            // 
            // cmbdist
            // 
            this.cmbdist.FormattingEnabled = true;
            this.cmbdist.Location = new System.Drawing.Point(31, 58);
            this.cmbdist.Margin = new System.Windows.Forms.Padding(2);
            this.cmbdist.Name = "cmbdist";
            this.cmbdist.Size = new System.Drawing.Size(292, 21);
            this.cmbdist.TabIndex = 1;
            // 
            // cmbcliente
            // 
            this.cmbcliente.FormattingEnabled = true;
            this.cmbcliente.Location = new System.Drawing.Point(31, 119);
            this.cmbcliente.Margin = new System.Windows.Forms.Padding(2);
            this.cmbcliente.Name = "cmbcliente";
            this.cmbcliente.Size = new System.Drawing.Size(292, 21);
            this.cmbcliente.TabIndex = 37;
            // 
            // Form8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(476, 410);
            this.Controls.Add(this.cmbcliente);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtquincenas);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtdireccion);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnbuscarcliente);
            this.Controls.Add(this.txtmonto);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbaviso);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbdist);
            this.Name = "Form8";
            this.Text = "Form8";
            this.Load += new System.EventHandler(this.Form8_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtquincenas;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdbdist;
        private System.Windows.Forms.RadioButton rdbcliente;
        private System.Windows.Forms.TextBox txtdireccion;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnbuscarcliente;
        private System.Windows.Forms.TextBox txtmonto;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbaviso;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbdist;
        private System.Windows.Forms.ComboBox cmbcliente;
    }
}