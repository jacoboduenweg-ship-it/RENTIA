
namespace ValesOro
{
    partial class LiberarListadosApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LiberarListadosApp));
            this.dgvlistados = new System.Windows.Forms.DataGridView();
            this.activar = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnCancelar = new DevExpress.XtraEditors.SimpleButton();
            this.btnfechas = new DevExpress.XtraEditors.SimpleButton();
            this.dgvdias = new System.Windows.Forms.DataGridView();
            this.dias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orden = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbano = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbmes = new System.Windows.Forms.ComboBox();
            this.cmbdia = new System.Windows.Forms.ComboBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Listados = new System.Windows.Forms.TabPage();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbdia2 = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbano2 = new System.Windows.Forms.ComboBox();
            this.cmbmes2 = new System.Windows.Forms.ComboBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvfechas = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvlistados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdias)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.Listados.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfechas)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvlistados
            // 
            this.dgvlistados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvlistados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.activar});
            this.dgvlistados.Location = new System.Drawing.Point(7, 6);
            this.dgvlistados.Name = "dgvlistados";
            this.dgvlistados.Size = new System.Drawing.Size(570, 398);
            this.dgvlistados.TabIndex = 0;
            // 
            // activar
            // 
            this.activar.HeaderText = "Liberar listado";
            this.activar.Name = "activar";
            // 
            // btnCancelar
            // 
            this.btnCancelar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelar.ImageOptions.Image")));
            this.btnCancelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnCancelar.Location = new System.Drawing.Point(593, 87);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(148, 51);
            this.btnCancelar.TabIndex = 15;
            this.btnCancelar.Text = "Liberar Listados";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnfechas
            // 
            this.btnfechas.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnfechas.ImageOptions.Image")));
            this.btnfechas.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnfechas.Location = new System.Drawing.Point(294, 109);
            this.btnfechas.Name = "btnfechas";
            this.btnfechas.Size = new System.Drawing.Size(148, 51);
            this.btnfechas.TabIndex = 18;
            this.btnfechas.Text = "actualizar dias";
            this.btnfechas.Click += new System.EventHandler(this.btnfechas_Click);
            // 
            // dgvdias
            // 
            this.dgvdias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvdias.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dias,
            this.orden});
            this.dgvdias.Location = new System.Drawing.Point(6, 12);
            this.dgvdias.Name = "dgvdias";
            this.dgvdias.Size = new System.Drawing.Size(265, 300);
            this.dgvdias.TabIndex = 19;
            // 
            // dias
            // 
            this.dias.HeaderText = "Dias";
            this.dias.Name = "dias";
            this.dias.Width = 140;
            // 
            // orden
            // 
            this.orden.HeaderText = "Orden";
            this.orden.Name = "orden";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(287, 12);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 13);
            this.label7.TabIndex = 74;
            this.label7.Text = "Año de Corte";
            // 
            // cmbano
            // 
            this.cmbano.FormattingEnabled = true;
            this.cmbano.Items.AddRange(new object[] {
            "2015",
            "2016",
            "2017",
            "2018",
            "2019",
            "2020",
            "2021",
            "2022",
            "2023",
            "2024",
            "2025",
            "2026",
            "2027",
            "2028",
            "2029",
            "2030"});
            this.cmbano.Location = new System.Drawing.Point(362, 9);
            this.cmbano.Name = "cmbano";
            this.cmbano.Size = new System.Drawing.Size(80, 21);
            this.cmbano.TabIndex = 73;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(286, 66);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 13);
            this.label5.TabIndex = 72;
            this.label5.Text = "Dia de Corte";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(286, 39);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 71;
            this.label4.Text = "Mes de Corte";
            // 
            // cmbmes
            // 
            this.cmbmes.FormattingEnabled = true;
            this.cmbmes.Items.AddRange(new object[] {
            "Enero",
            "Febrero",
            "Marzo",
            "Abril",
            "Mayo",
            "Junio",
            "Julio",
            "Agosto",
            "Septiembre",
            "Octubre",
            "Noviembre",
            "Diciembre"});
            this.cmbmes.Location = new System.Drawing.Point(362, 36);
            this.cmbmes.Name = "cmbmes";
            this.cmbmes.Size = new System.Drawing.Size(80, 21);
            this.cmbmes.TabIndex = 70;
            // 
            // cmbdia
            // 
            this.cmbdia.FormattingEnabled = true;
            this.cmbdia.Items.AddRange(new object[] {
            "15",
            "ULTIMO DIA DEL MES"});
            this.cmbdia.Location = new System.Drawing.Point(362, 63);
            this.cmbdia.Name = "cmbdia";
            this.cmbdia.Size = new System.Drawing.Size(144, 21);
            this.cmbdia.TabIndex = 69;
            this.cmbdia.SelectedIndexChanged += new System.EventHandler(this.cmbdia_SelectedIndexChanged);
            this.cmbdia.Leave += new System.EventHandler(this.cmbdia_Leave);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.Listados);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 11);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(827, 436);
            this.tabControl1.TabIndex = 76;
            // 
            // Listados
            // 
            this.Listados.Controls.Add(this.simpleButton1);
            this.Listados.Controls.Add(this.label1);
            this.Listados.Controls.Add(this.label2);
            this.Listados.Controls.Add(this.cmbdia2);
            this.Listados.Controls.Add(this.label3);
            this.Listados.Controls.Add(this.cmbano2);
            this.Listados.Controls.Add(this.cmbmes2);
            this.Listados.Controls.Add(this.dgvlistados);
            this.Listados.Controls.Add(this.btnCancelar);
            this.Listados.Location = new System.Drawing.Point(4, 22);
            this.Listados.Name = "Listados";
            this.Listados.Padding = new System.Windows.Forms.Padding(3);
            this.Listados.Size = new System.Drawing.Size(819, 410);
            this.Listados.TabIndex = 0;
            this.Listados.Text = "Listados";
            this.Listados.UseVisualStyleBackColor = true;
            // 
            // simpleButton1
            // 
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton1.Location = new System.Drawing.Point(593, 332);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(148, 51);
            this.simpleButton1.TabIndex = 81;
            this.simpleButton1.Text = "Marcar todo";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(586, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 80;
            this.label1.Text = "Año de Corte";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(585, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 78;
            this.label2.Text = "Dia de Corte";
            // 
            // cmbdia2
            // 
            this.cmbdia2.FormattingEnabled = true;
            this.cmbdia2.Items.AddRange(new object[] {
            "15",
            "ULTIMO DIA DEL MES"});
            this.cmbdia2.Location = new System.Drawing.Point(661, 60);
            this.cmbdia2.Name = "cmbdia2";
            this.cmbdia2.Size = new System.Drawing.Size(144, 21);
            this.cmbdia2.TabIndex = 75;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(585, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 13);
            this.label3.TabIndex = 77;
            this.label3.Text = "Mes de Corte";
            // 
            // cmbano2
            // 
            this.cmbano2.FormattingEnabled = true;
            this.cmbano2.Items.AddRange(new object[] {
            "2015",
            "2016",
            "2017",
            "2018",
            "2019",
            "2020",
            "2021",
            "2022",
            "2023",
            "2024",
            "2025",
            "2026",
            "2027",
            "2028",
            "2029",
            "2030"});
            this.cmbano2.Location = new System.Drawing.Point(661, 6);
            this.cmbano2.Name = "cmbano2";
            this.cmbano2.Size = new System.Drawing.Size(80, 21);
            this.cmbano2.TabIndex = 79;
            // 
            // cmbmes2
            // 
            this.cmbmes2.FormattingEnabled = true;
            this.cmbmes2.Items.AddRange(new object[] {
            "Enero",
            "Febrero",
            "Marzo",
            "Abril",
            "Mayo",
            "Junio",
            "Julio",
            "Agosto",
            "Septiembre",
            "Octubre",
            "Noviembre",
            "Diciembre"});
            this.cmbmes2.Location = new System.Drawing.Point(661, 33);
            this.cmbmes2.Name = "cmbmes2";
            this.cmbmes2.Size = new System.Drawing.Size(80, 21);
            this.cmbmes2.TabIndex = 76;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvfechas);
            this.tabPage2.Controls.Add(this.dgvdias);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.btnfechas);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.cmbdia);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.cmbano);
            this.tabPage2.Controls.Add(this.cmbmes);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(819, 410);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Comisiones";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvfechas
            // 
            this.dgvfechas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvfechas.Location = new System.Drawing.Point(560, 39);
            this.dgvfechas.Name = "dgvfechas";
            this.dgvfechas.Size = new System.Drawing.Size(231, 300);
            this.dgvfechas.TabIndex = 76;
            this.dgvfechas.Visible = false;
            // 
            // LiberarListadosApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(852, 459);
            this.Controls.Add(this.tabControl1);
            this.Name = "LiberarListadosApp";
            this.Text = "LiberarListadosApp";
            this.Load += new System.EventHandler(this.LiberarListadosApp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvlistados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdias)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.Listados.ResumeLayout(false);
            this.Listados.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfechas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvlistados;
        private DevExpress.XtraEditors.SimpleButton btnCancelar;
        private System.Windows.Forms.DataGridViewCheckBoxColumn activar;
        private DevExpress.XtraEditors.SimpleButton btnfechas;
        private System.Windows.Forms.DataGridView dgvdias;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbano;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbmes;
        private System.Windows.Forms.ComboBox cmbdia;
        private System.Windows.Forms.DataGridViewTextBoxColumn dias;
        private System.Windows.Forms.DataGridViewTextBoxColumn orden;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage Listados;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbdia2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbano2;
        private System.Windows.Forms.ComboBox cmbmes2;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvfechas;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}