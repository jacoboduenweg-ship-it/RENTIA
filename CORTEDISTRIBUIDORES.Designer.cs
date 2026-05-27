namespace ValesOro
{
    partial class CORTEDISTRIBUIDORES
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
            this.btnconectar = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbano = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbmes = new System.Windows.Forms.ComboBox();
            this.cmbdia = new System.Windows.Forms.ComboBox();
            this.lbcredlim = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbcreddisp = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnbuscar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbdist = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lbltotalpotorgados = new System.Windows.Forms.Label();
            this.dgvpotorgados = new System.Windows.Forms.DataGridView();
            this.label22 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lbltotalppersonales = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.dgvppersonales = new System.Windows.Forms.DataGridView();
            this.label20 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lbltotalpomora = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.dgvpmora = new System.Windows.Forms.DataGridView();
            this.label18 = new System.Windows.Forms.Label();
            this.lbltotalppmora = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.dgvppmora = new System.Windows.Forms.DataGridView();
            this.label26 = new System.Windows.Forms.Label();
            this.txtcomentarios = new System.Windows.Forms.TextBox();
            this.lblnumrenglones = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dgvcomisiones2 = new System.Windows.Forms.DataGridView();
            this.fechapago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.porcentaje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descmora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.potorgados = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ppersonales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label21 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnmipreport = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.dgvpenalizacion = new System.Windows.Forms.DataGridView();
            this.fechapagomora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tipomora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.porcentajemora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.penalizacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clientemora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.personalmora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalmora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvfechas = new System.Windows.Forms.DataGridView();
            this.label24 = new System.Windows.Forms.Label();
            this.lbltotalgeneral = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtporcentaje = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.Chckcomespe = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpotorgados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvppersonales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpmora)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvppmora)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcomisiones2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpenalizacion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfechas)).BeginInit();
            this.SuspendLayout();
            // 
            // btnconectar
            // 
            this.btnconectar.Location = new System.Drawing.Point(715, 12);
            this.btnconectar.Margin = new System.Windows.Forms.Padding(2);
            this.btnconectar.Name = "btnconectar";
            this.btnconectar.Size = new System.Drawing.Size(74, 36);
            this.btnconectar.TabIndex = 69;
            this.btnconectar.Text = "Conectar";
            this.btnconectar.UseVisualStyleBackColor = true;
            this.btnconectar.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 52);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 13);
            this.label7.TabIndex = 68;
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
            this.cmbano.Location = new System.Drawing.Point(87, 49);
            this.cmbano.Name = "cmbano";
            this.cmbano.Size = new System.Drawing.Size(80, 21);
            this.cmbano.TabIndex = 67;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(341, 52);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 13);
            this.label5.TabIndex = 66;
            this.label5.Text = "Dia de Corte";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(173, 52);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 65;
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
            this.cmbmes.Location = new System.Drawing.Point(249, 49);
            this.cmbmes.Name = "cmbmes";
            this.cmbmes.Size = new System.Drawing.Size(80, 21);
            this.cmbmes.TabIndex = 64;
            // 
            // cmbdia
            // 
            this.cmbdia.FormattingEnabled = true;
            this.cmbdia.Items.AddRange(new object[] {
            "15",
            "ULTIMO DIA DEL MES"});
            this.cmbdia.Location = new System.Drawing.Point(413, 49);
            this.cmbdia.Name = "cmbdia";
            this.cmbdia.Size = new System.Drawing.Size(144, 21);
            this.cmbdia.TabIndex = 63;
            // 
            // lbcredlim
            // 
            this.lbcredlim.AutoSize = true;
            this.lbcredlim.Location = new System.Drawing.Point(110, 89);
            this.lbcredlim.Name = "lbcredlim";
            this.lbcredlim.Size = new System.Drawing.Size(13, 13);
            this.lbcredlim.TabIndex = 62;
            this.lbcredlim.Text = "$";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 113);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 13);
            this.label6.TabIndex = 61;
            this.label6.Text = "Credito Disponible";
            // 
            // lbcreddisp
            // 
            this.lbcreddisp.AutoSize = true;
            this.lbcreddisp.Location = new System.Drawing.Point(110, 113);
            this.lbcreddisp.Name = "lbcreddisp";
            this.lbcreddisp.Size = new System.Drawing.Size(13, 13);
            this.lbcreddisp.TabIndex = 60;
            this.lbcreddisp.Text = "$";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 13);
            this.label3.TabIndex = 59;
            this.label3.Text = "Limite de Credito:";
            // 
            // btnbuscar
            // 
            this.btnbuscar.Location = new System.Drawing.Point(625, 12);
            this.btnbuscar.Name = "btnbuscar";
            this.btnbuscar.Size = new System.Drawing.Size(75, 36);
            this.btnbuscar.TabIndex = 58;
            this.btnbuscar.Text = "Buscar";
            this.btnbuscar.UseVisualStyleBackColor = true;
            this.btnbuscar.Click += new System.EventHandler(this.btnbuscar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(252, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 13);
            this.label2.TabIndex = 57;
            this.label2.Text = "Distribuidora";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 56;
            this.label1.Text = "Fecha de corte:";
            // 
            // cmbdist
            // 
            this.cmbdist.FormattingEnabled = true;
            this.cmbdist.Location = new System.Drawing.Point(323, 14);
            this.cmbdist.Name = "cmbdist";
            this.cmbdist.Size = new System.Drawing.Size(284, 21);
            this.cmbdist.TabIndex = 55;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(872, 408);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(15, 16);
            this.label23.TabIndex = 74;
            this.label23.Text = "$";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(572, 408);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(310, 16);
            this.label10.TabIndex = 73;
            this.label10.Text = "TOTAL A PAGAR DE PRESTAMOS OTORGADOS:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(12, 136);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(209, 18);
            this.label9.TabIndex = 72;
            this.label9.Text = "PRESTAMOS OTORGADOS:";
            // 
            // lbltotalpotorgados
            // 
            this.lbltotalpotorgados.AutoSize = true;
            this.lbltotalpotorgados.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalpotorgados.Location = new System.Drawing.Point(888, 408);
            this.lbltotalpotorgados.Name = "lbltotalpotorgados";
            this.lbltotalpotorgados.Size = new System.Drawing.Size(15, 16);
            this.lbltotalpotorgados.TabIndex = 71;
            this.lbltotalpotorgados.Text = "0";
            // 
            // dgvpotorgados
            // 
            this.dgvpotorgados.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvpotorgados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpotorgados.Location = new System.Drawing.Point(12, 157);
            this.dgvpotorgados.MultiSelect = false;
            this.dgvpotorgados.Name = "dgvpotorgados";
            this.dgvpotorgados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvpotorgados.Size = new System.Drawing.Size(889, 248);
            this.dgvpotorgados.TabIndex = 70;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(872, 549);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(15, 16);
            this.label22.TabIndex = 79;
            this.label22.Text = "$";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(572, 549);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(288, 16);
            this.label12.TabIndex = 78;
            this.label12.Text = "TOTAL A PAGAR DE PRESTAMO PERSONAL:";
            // 
            // lbltotalppersonales
            // 
            this.lbltotalppersonales.AutoSize = true;
            this.lbltotalppersonales.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalppersonales.Location = new System.Drawing.Point(888, 549);
            this.lbltotalppersonales.Name = "lbltotalppersonales";
            this.lbltotalppersonales.Size = new System.Drawing.Size(15, 16);
            this.lbltotalppersonales.TabIndex = 77;
            this.lbltotalppersonales.Text = "0";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(12, 429);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(212, 18);
            this.label11.TabIndex = 76;
            this.label11.Text = "PRESTAMOS PERSONALES:";
            // 
            // dgvppersonales
            // 
            this.dgvppersonales.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.dgvppersonales.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvppersonales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvppersonales.Location = new System.Drawing.Point(12, 450);
            this.dgvppersonales.MultiSelect = false;
            this.dgvppersonales.Name = "dgvppersonales";
            this.dgvppersonales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvppersonales.Size = new System.Drawing.Size(889, 96);
            this.dgvppersonales.TabIndex = 75;
            this.dgvppersonales.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvppersonales_CellValueChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(872, 755);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(15, 16);
            this.label20.TabIndex = 84;
            this.label20.Text = "$";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(572, 756);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(207, 16);
            this.label15.TabIndex = 83;
            this.label15.Text = "TOTAL DE ABONOS A COBRAR:";
            // 
            // lbltotalpomora
            // 
            this.lbltotalpomora.AutoSize = true;
            this.lbltotalpomora.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalpomora.Location = new System.Drawing.Point(888, 756);
            this.lbltotalpomora.Name = "lbltotalpomora";
            this.lbltotalpomora.Size = new System.Drawing.Size(15, 16);
            this.lbltotalpomora.TabIndex = 82;
            this.lbltotalpomora.Text = "0";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(9, 578);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(283, 18);
            this.label14.TabIndex = 81;
            this.label14.Text = "PRESTAMOS OTORGADOS EN MORA:";
            // 
            // dgvpmora
            // 
            this.dgvpmora.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvpmora.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpmora.Location = new System.Drawing.Point(9, 599);
            this.dgvpmora.MultiSelect = false;
            this.dgvpmora.Name = "dgvpmora";
            this.dgvpmora.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvpmora.Size = new System.Drawing.Size(892, 154);
            this.dgvpmora.TabIndex = 80;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(872, 903);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(15, 16);
            this.label18.TabIndex = 89;
            this.label18.Text = "$";
            // 
            // lbltotalppmora
            // 
            this.lbltotalppmora.AutoSize = true;
            this.lbltotalppmora.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalppmora.Location = new System.Drawing.Point(888, 904);
            this.lbltotalppmora.Name = "lbltotalppmora";
            this.lbltotalppmora.Size = new System.Drawing.Size(15, 16);
            this.lbltotalppmora.TabIndex = 88;
            this.lbltotalppmora.Text = "0";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(6, 780);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(286, 18);
            this.label19.TabIndex = 87;
            this.label19.Text = "PRESTAMOS PERSONALES EN MORA:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(572, 904);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(197, 16);
            this.label17.TabIndex = 86;
            this.label17.Text = "TOTAL DE ABONOS A PAGAR:";
            // 
            // dgvppmora
            // 
            this.dgvppmora.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.dgvppmora.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvppmora.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvppmora.Location = new System.Drawing.Point(6, 801);
            this.dgvppmora.MultiSelect = false;
            this.dgvppmora.Name = "dgvppmora";
            this.dgvppmora.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvppmora.Size = new System.Drawing.Size(895, 100);
            this.dgvppmora.TabIndex = 85;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(653, 1034);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(107, 16);
            this.label26.TabIndex = 97;
            this.label26.Text = "COMENTARIOS:";
            // 
            // txtcomentarios
            // 
            this.txtcomentarios.Location = new System.Drawing.Point(653, 1053);
            this.txtcomentarios.Margin = new System.Windows.Forms.Padding(2);
            this.txtcomentarios.Multiline = true;
            this.txtcomentarios.Name = "txtcomentarios";
            this.txtcomentarios.Size = new System.Drawing.Size(357, 104);
            this.txtcomentarios.TabIndex = 96;
            // 
            // lblnumrenglones
            // 
            this.lblnumrenglones.AutoSize = true;
            this.lblnumrenglones.Location = new System.Drawing.Point(769, 1007);
            this.lblnumrenglones.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblnumrenglones.Name = "lblnumrenglones";
            this.lblnumrenglones.Size = new System.Drawing.Size(10, 13);
            this.lblnumrenglones.TabIndex = 95;
            this.lblnumrenglones.Text = " ";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(653, 1006);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(116, 16);
            this.label25.TabIndex = 94;
            this.label25.Text = "NUM. DE PAGOS:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 936);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(179, 18);
            this.label8.TabIndex = 92;
            this.label8.Text = "PAGOS AL CORRIENTE:";
            // 
            // dgvcomisiones2
            // 
            this.dgvcomisiones2.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvcomisiones2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvcomisiones2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fechapago,
            this.porcentaje,
            this.descmora,
            this.potorgados,
            this.ppersonales,
            this.total});
            this.dgvcomisiones2.Location = new System.Drawing.Point(6, 957);
            this.dgvcomisiones2.Name = "dgvcomisiones2";
            this.dgvcomisiones2.Size = new System.Drawing.Size(631, 199);
            this.dgvcomisiones2.TabIndex = 91;
            // 
            // fechapago
            // 
            this.fechapago.HeaderText = "FECHA DE PAGO";
            this.fechapago.Name = "fechapago";
            this.fechapago.Width = 250;
            // 
            // porcentaje
            // 
            this.porcentaje.HeaderText = "%";
            this.porcentaje.Name = "porcentaje";
            // 
            // descmora
            // 
            this.descmora.HeaderText = "DESC/MORA";
            this.descmora.Name = "descmora";
            // 
            // potorgados
            // 
            this.potorgados.HeaderText = "CLIENTES";
            this.potorgados.Name = "potorgados";
            // 
            // ppersonales
            // 
            this.ppersonales.HeaderText = "PERSONAL";
            this.ppersonales.Name = "ppersonales";
            // 
            // total
            // 
            this.total.HeaderText = "TOTAL";
            this.total.Name = "total";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(265, 1034);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(0, 16);
            this.label21.TabIndex = 90;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(857, 1199);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(95, 77);
            this.button2.TabIndex = 102;
            this.button2.Text = "Generar Recibos";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(656, 1199);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(94, 77);
            this.button1.TabIndex = 101;
            this.button1.Text = "Aviso de Cobranza";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnmipreport
            // 
            this.btnmipreport.Location = new System.Drawing.Point(756, 1199);
            this.btnmipreport.Name = "btnmipreport";
            this.btnmipreport.Size = new System.Drawing.Size(95, 77);
            this.btnmipreport.TabIndex = 100;
            this.btnmipreport.Text = "Generar Reportes";
            this.btnmipreport.UseVisualStyleBackColor = true;
            this.btnmipreport.Click += new System.EventHandler(this.btnmipreport_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(3, 1178);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(153, 18);
            this.label13.TabIndex = 99;
            this.label13.Text = "PAGOS ATRASADOS";
            // 
            // dgvpenalizacion
            // 
            this.dgvpenalizacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpenalizacion.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fechapagomora,
            this.tipomora,
            this.porcentajemora,
            this.penalizacion,
            this.clientemora,
            this.personalmora,
            this.totalmora});
            this.dgvpenalizacion.Location = new System.Drawing.Point(3, 1199);
            this.dgvpenalizacion.Name = "dgvpenalizacion";
            this.dgvpenalizacion.Size = new System.Drawing.Size(634, 77);
            this.dgvpenalizacion.TabIndex = 98;
            // 
            // fechapagomora
            // 
            this.fechapagomora.HeaderText = "FECHA DE PAGO";
            this.fechapagomora.Name = "fechapagomora";
            // 
            // tipomora
            // 
            this.tipomora.HeaderText = "TIPO";
            this.tipomora.Name = "tipomora";
            // 
            // porcentajemora
            // 
            this.porcentajemora.HeaderText = "%";
            this.porcentajemora.Name = "porcentajemora";
            // 
            // penalizacion
            // 
            this.penalizacion.HeaderText = "TOTAL";
            this.penalizacion.Name = "penalizacion";
            // 
            // clientemora
            // 
            this.clientemora.HeaderText = "CLIENTE";
            this.clientemora.Name = "clientemora";
            // 
            // personalmora
            // 
            this.personalmora.HeaderText = "PERSONAL";
            this.personalmora.Name = "personalmora";
            // 
            // totalmora
            // 
            this.totalmora.HeaderText = "TOTAL MORATORIO";
            this.totalmora.Name = "totalmora";
            // 
            // dgvfechas
            // 
            this.dgvfechas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvfechas.Location = new System.Drawing.Point(347, 1312);
            this.dgvfechas.Name = "dgvfechas";
            this.dgvfechas.Size = new System.Drawing.Size(240, 150);
            this.dgvfechas.TabIndex = 103;
            this.dgvfechas.Visible = false;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(909, 957);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(15, 16);
            this.label24.TabIndex = 106;
            this.label24.Text = "$";
            // 
            // lbltotalgeneral
            // 
            this.lbltotalgeneral.AutoSize = true;
            this.lbltotalgeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalgeneral.Location = new System.Drawing.Point(924, 957);
            this.lbltotalgeneral.Name = "lbltotalgeneral";
            this.lbltotalgeneral.Size = new System.Drawing.Size(15, 16);
            this.lbltotalgeneral.TabIndex = 105;
            this.lbltotalgeneral.Text = "0";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(653, 957);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(262, 16);
            this.label16.TabIndex = 104;
            this.label16.Text = "TOTAL GENERAL DE ABONOS A PAGAR:";
            // 
            // txtporcentaje
            // 
            this.txtporcentaje.Enabled = false;
            this.txtporcentaje.Location = new System.Drawing.Point(690, 66);
            this.txtporcentaje.Name = "txtporcentaje";
            this.txtporcentaje.Size = new System.Drawing.Size(60, 20);
            this.txtporcentaje.TabIndex = 111;
            // 
            // button3
            // 
            this.button3.Enabled = false;
            this.button3.Location = new System.Drawing.Point(756, 53);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(74, 36);
            this.button3.TabIndex = 110;
            this.button3.Text = "Actualizar %";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.Button3_Click);
            // 
            // Chckcomespe
            // 
            this.Chckcomespe.AutoSize = true;
            this.Chckcomespe.Location = new System.Drawing.Point(574, 68);
            this.Chckcomespe.Name = "Chckcomespe";
            this.Chckcomespe.Size = new System.Drawing.Size(110, 17);
            this.Chckcomespe.TabIndex = 112;
            this.Chckcomespe.Text = "Comision especial";
            this.Chckcomespe.UseVisualStyleBackColor = true;
            this.Chckcomespe.CheckedChanged += new System.EventHandler(this.Chckcomespe_CheckedChanged);
            // 
            // CORTEDISTRIBUIDORES
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(979, 606);
            this.Controls.Add(this.Chckcomespe);
            this.Controls.Add(this.txtporcentaje);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.lbltotalgeneral);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.dgvfechas);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnmipreport);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.dgvpenalizacion);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.txtcomentarios);
            this.Controls.Add(this.lblnumrenglones);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dgvcomisiones2);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.lbltotalppmora);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.dgvppmora);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.lbltotalpomora);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.dgvpmora);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.lbltotalppersonales);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.dgvppersonales);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lbltotalpotorgados);
            this.Controls.Add(this.dgvpotorgados);
            this.Controls.Add(this.btnconectar);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmbano);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbmes);
            this.Controls.Add(this.cmbdia);
            this.Controls.Add(this.lbcredlim);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lbcreddisp);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnbuscar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbdist);
            this.Name = "CORTEDISTRIBUIDORES";
            this.Text = "CORTEDISTRIBUIDORES";
            this.Load += new System.EventHandler(this.CORTEDISTRIBUIDORES_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvpotorgados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvppersonales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpmora)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvppmora)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcomisiones2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpenalizacion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfechas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnconectar;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbano;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbmes;
        private System.Windows.Forms.ComboBox cmbdia;
        private System.Windows.Forms.Label lbcredlim;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbcreddisp;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnbuscar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbdist;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbltotalpotorgados;
        private System.Windows.Forms.DataGridView dgvpotorgados;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lbltotalppersonales;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DataGridView dgvppersonales;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lbltotalpomora;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DataGridView dgvpmora;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lbltotalppmora;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.DataGridView dgvppmora;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtcomentarios;
        private System.Windows.Forms.Label lblnumrenglones;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgvcomisiones2;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechapago;
        private System.Windows.Forms.DataGridViewTextBoxColumn porcentaje;
        private System.Windows.Forms.DataGridViewTextBoxColumn descmora;
        private System.Windows.Forms.DataGridViewTextBoxColumn potorgados;
        private System.Windows.Forms.DataGridViewTextBoxColumn ppersonales;
        private System.Windows.Forms.DataGridViewTextBoxColumn total;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnmipreport;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DataGridView dgvpenalizacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn fechapagomora;
        private System.Windows.Forms.DataGridViewTextBoxColumn tipomora;
        private System.Windows.Forms.DataGridViewTextBoxColumn porcentajemora;
        private System.Windows.Forms.DataGridViewTextBoxColumn penalizacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn clientemora;
        private System.Windows.Forms.DataGridViewTextBoxColumn personalmora;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalmora;
        private System.Windows.Forms.DataGridView dgvfechas;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label lbltotalgeneral;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtporcentaje;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.CheckBox Chckcomespe;
    }
}