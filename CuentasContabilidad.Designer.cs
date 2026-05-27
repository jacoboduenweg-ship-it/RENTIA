namespace ValesOro
{
    partial class CuentasContabilidad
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CuentasContabilidad));
            this.txtnumpoliza = new System.Windows.Forms.TextBox();
            this.txtdocumento = new System.Windows.Forms.TextBox();
            this.txttipo = new System.Windows.Forms.TextBox();
            this.txtdescripcion = new System.Windows.Forms.TextBox();
            this.txtnumcuento = new System.Windows.Forms.TextBox();
            this.txtmovimiento = new System.Windows.Forms.TextBox();
            this.txtvreferencial = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnaceptar = new DevExpress.XtraEditors.SimpleButton();
            this.dgvcuentas = new System.Windows.Forms.DataGridView();
            this.btnborrar = new DevExpress.XtraEditors.SimpleButton();
            this.btnsalir = new DevExpress.XtraEditors.SimpleButton();
            this.id = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcuentas)).BeginInit();
            this.SuspendLayout();
            // 
            // txtnumpoliza
            // 
            this.txtnumpoliza.Location = new System.Drawing.Point(35, 25);
            this.txtnumpoliza.Name = "txtnumpoliza";
            this.txtnumpoliza.Size = new System.Drawing.Size(73, 20);
            this.txtnumpoliza.TabIndex = 0;
            // 
            // txtdocumento
            // 
            this.txtdocumento.Location = new System.Drawing.Point(459, 75);
            this.txtdocumento.Name = "txtdocumento";
            this.txtdocumento.Size = new System.Drawing.Size(100, 20);
            this.txtdocumento.TabIndex = 1;
            // 
            // txttipo
            // 
            this.txttipo.Location = new System.Drawing.Point(353, 75);
            this.txttipo.Name = "txttipo";
            this.txttipo.Size = new System.Drawing.Size(100, 20);
            this.txttipo.TabIndex = 2;
            // 
            // txtdescripcion
            // 
            this.txtdescripcion.Location = new System.Drawing.Point(247, 75);
            this.txtdescripcion.Name = "txtdescripcion";
            this.txtdescripcion.Size = new System.Drawing.Size(100, 20);
            this.txtdescripcion.TabIndex = 3;
            // 
            // txtnumcuento
            // 
            this.txtnumcuento.Location = new System.Drawing.Point(141, 75);
            this.txtnumcuento.Name = "txtnumcuento";
            this.txtnumcuento.Size = new System.Drawing.Size(100, 20);
            this.txtnumcuento.TabIndex = 4;
            // 
            // txtmovimiento
            // 
            this.txtmovimiento.Location = new System.Drawing.Point(35, 75);
            this.txtmovimiento.Name = "txtmovimiento";
            this.txtmovimiento.Size = new System.Drawing.Size(100, 20);
            this.txtmovimiento.TabIndex = 5;
            // 
            // txtvreferencial
            // 
            this.txtvreferencial.Location = new System.Drawing.Point(160, 25);
            this.txtvreferencial.Name = "txtvreferencial";
            this.txtvreferencial.Size = new System.Drawing.Size(73, 20);
            this.txtvreferencial.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "NUMERO POLIZA";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(456, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "DOCUMENTO";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(350, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "TIPO";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(244, 59);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "DESCRIPCION";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(138, 59);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "NUM. CUENTA";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(32, 59);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "MOVIMIENTO";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(157, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "VALOR REFERENCIAL";
            // 
            // btnaceptar
            // 
            this.btnaceptar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnaceptar.ImageOptions.Image")));
            this.btnaceptar.Location = new System.Drawing.Point(468, 9);
            this.btnaceptar.Name = "btnaceptar";
            this.btnaceptar.Size = new System.Drawing.Size(91, 36);
            this.btnaceptar.TabIndex = 14;
            this.btnaceptar.Text = "Aceptar";
            this.btnaceptar.Click += new System.EventHandler(this.btnaceptar_Click);
            // 
            // dgvcuentas
            // 
            this.dgvcuentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvcuentas.Location = new System.Drawing.Point(35, 126);
            this.dgvcuentas.Name = "dgvcuentas";
            this.dgvcuentas.ReadOnly = true;
            this.dgvcuentas.Size = new System.Drawing.Size(623, 200);
            this.dgvcuentas.TabIndex = 15;
            this.dgvcuentas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvcuentas_CellContentClick);
            // 
            // btnborrar
            // 
            this.btnborrar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnborrar.ImageOptions.Image")));
            this.btnborrar.Location = new System.Drawing.Point(470, 342);
            this.btnborrar.Name = "btnborrar";
            this.btnborrar.Size = new System.Drawing.Size(91, 36);
            this.btnborrar.TabIndex = 16;
            this.btnborrar.Text = "Borrar";
            this.btnborrar.Click += new System.EventHandler(this.btnborrar_Click);
            // 
            // btnsalir
            // 
            this.btnsalir.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnsalir.ImageOptions.Image")));
            this.btnsalir.Location = new System.Drawing.Point(567, 342);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Size = new System.Drawing.Size(91, 36);
            this.btnsalir.TabIndex = 17;
            this.btnsalir.Text = "Salir";
            this.btnsalir.Click += new System.EventHandler(this.btnsalir_Click);
            // 
            // id
            // 
            this.id.AutoSize = true;
            this.id.Location = new System.Drawing.Point(311, 25);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(10, 13);
            this.id.TabIndex = 18;
            this.id.Text = " ";
            this.id.Visible = false;
            // 
            // CuentasContabilidad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(695, 395);
            this.Controls.Add(this.id);
            this.Controls.Add(this.btnsalir);
            this.Controls.Add(this.btnborrar);
            this.Controls.Add(this.dgvcuentas);
            this.Controls.Add(this.btnaceptar);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtvreferencial);
            this.Controls.Add(this.txtmovimiento);
            this.Controls.Add(this.txtnumcuento);
            this.Controls.Add(this.txtdescripcion);
            this.Controls.Add(this.txttipo);
            this.Controls.Add(this.txtdocumento);
            this.Controls.Add(this.txtnumpoliza);
            this.Name = "CuentasContabilidad";
            this.Text = "CuentasContabilidad";
            this.Load += new System.EventHandler(this.CuentasContabilidad_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvcuentas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtnumpoliza;
        private System.Windows.Forms.TextBox txtdocumento;
        private System.Windows.Forms.TextBox txttipo;
        private System.Windows.Forms.TextBox txtdescripcion;
        private System.Windows.Forms.TextBox txtnumcuento;
        private System.Windows.Forms.TextBox txtmovimiento;
        private System.Windows.Forms.TextBox txtvreferencial;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private DevExpress.XtraEditors.SimpleButton btnaceptar;
        private System.Windows.Forms.DataGridView dgvcuentas;
        private DevExpress.XtraEditors.SimpleButton btnborrar;
        private DevExpress.XtraEditors.SimpleButton btnsalir;
        private System.Windows.Forms.Label id;
    }
}