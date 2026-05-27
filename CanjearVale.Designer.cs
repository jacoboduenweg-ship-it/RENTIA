namespace ValesOro
{
    partial class CanjearVale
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CanjearVale));
            DevExpress.XtraGrid.GridFormatRule gridFormatRule1 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleValue formatConditionRuleValue1 = new DevExpress.XtraEditors.FormatConditionRuleValue();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule2 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleExpression formatConditionRuleExpression1 = new DevExpress.XtraEditors.FormatConditionRuleExpression();
            this.gcolStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.memoDatosCliente = new DevExpress.XtraEditors.MemoEdit();
            this.lkeClientes = new DevExpress.XtraEditors.LookUpEdit();
            this.wClientesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsDatos = new ValesOro.dsDatos();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.btnBuscar = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl10 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.picTrasera = new DevExpress.XtraEditors.PictureEdit();
            this.picFrontal = new DevExpress.XtraEditors.PictureEdit();
            this.picFotografia = new DevExpress.XtraEditors.PictureEdit();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.lblavisoo = new System.Windows.Forms.Label();
            this.txtclientevirtual = new DevExpress.XtraEditors.TextEdit();
            this.labelControl17 = new DevExpress.XtraEditors.LabelControl();
            this.chkdigital = new System.Windows.Forms.CheckBox();
            this.txtbonoenable = new DevExpress.XtraEditors.TextEdit();
            this.labelControl16 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl11 = new DevExpress.XtraEditors.LabelControl();
            this.memoComentario = new DevExpress.XtraEditors.MemoEdit();
            this.labelControl12 = new DevExpress.XtraEditors.LabelControl();
            this.picFirma = new DevExpress.XtraEditors.PictureEdit();
            this.lkeMontoVale = new DevExpress.XtraEditors.LookUpEdit();
            this.tipovalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtSaldoFinal = new DevExpress.XtraEditors.TextEdit();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.txtInteresMensual = new DevExpress.XtraEditors.TextEdit();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.txtInteresQuincenal = new DevExpress.XtraEditors.TextEdit();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.lkeTipoPrestamo = new DevExpress.XtraEditors.LookUpEdit();
            this.tiposprestamoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.txtDistribuidor = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.txtNumVale = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.dateFechaPagare = new DevExpress.XtraEditors.DateEdit();
            this.btnagregarbono = new DevExpress.XtraEditors.SimpleButton();
            this.w_ClientesTableAdapter = new ValesOro.dsDatosTableAdapters.w_ClientesTableAdapter();
            this.tiposprestamoTableAdapter = new ValesOro.dsDatosTableAdapters.tiposprestamoTableAdapter();
            this.tipovalesTableAdapter = new ValesOro.dsDatosTableAdapters.tipovalesTableAdapter();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.tabPeriodosPagos = new DevExpress.XtraBars.Navigation.TabPane();
            this.tabPeriodosPago = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this.gcPeriods = new DevExpress.XtraGrid.GridControl();
            this.gvPeriods = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcNumPago = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcFechaPago = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcCantidadPagar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcSaldo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tabHistorialPagares = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this.gcHistorialPagares = new DevExpress.XtraGrid.GridControl();
            this.gvHistorialPagares = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcolIdPagare = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolNumPagare = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolIdSucursal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolDescSucursal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPlazo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPrestamo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolFecha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolVencimiento = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolNumDistribuidor = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolDistribuidor = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tabNavigationPage1 = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this.txtalerta = new System.Windows.Forms.TextBox();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            this.groupControl3 = new DevExpress.XtraEditors.GroupControl();
            this.chkreimpvirtual = new System.Windows.Forms.CheckBox();
            this.labelControl13 = new DevExpress.XtraEditors.LabelControl();
            this.txtnumpagare = new DevExpress.XtraEditors.TextEdit();
            this.btnReimprimirRecibos = new DevExpress.XtraEditors.SimpleButton();
            this.btnsaldos = new DevExpress.XtraEditors.SimpleButton();
            this.btncanpagare = new DevExpress.XtraEditors.SimpleButton();
            this.groupControl4 = new DevExpress.XtraEditors.GroupControl();
            this.chkcancelarvirtual = new System.Windows.Forms.CheckBox();
            this.labelControl14 = new DevExpress.XtraEditors.LabelControl();
            this.txtcancelar = new DevExpress.XtraEditors.TextEdit();
            this.groupControl5 = new DevExpress.XtraEditors.GroupControl();
            this.txtbono = new DevExpress.XtraEditors.TextEdit();
            this.labelControl15 = new DevExpress.XtraEditors.LabelControl();
            this.dgvdirecciones = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.memoDatosCliente.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkeClientes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wClientesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTrasera.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrontal.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFotografia.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtclientevirtual.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtbonoenable.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoComentario.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFirma.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkeMontoVale.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipovalesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSaldoFinal.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInteresMensual.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInteresQuincenal.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkeTipoPrestamo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tiposprestamoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDistribuidor.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNumVale.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaPagare.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaPagare.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabPeriodosPagos)).BeginInit();
            this.tabPeriodosPagos.SuspendLayout();
            this.tabPeriodosPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcPeriods)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPeriods)).BeginInit();
            this.tabHistorialPagares.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcHistorialPagares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvHistorialPagares)).BeginInit();
            this.tabNavigationPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl3)).BeginInit();
            this.groupControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtnumpagare.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl4)).BeginInit();
            this.groupControl4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtcancelar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl5)).BeginInit();
            this.groupControl5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtbono.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdirecciones)).BeginInit();
            this.SuspendLayout();
            // 
            // gcolStatus
            // 
            this.gcolStatus.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolStatus.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolStatus.Caption = "STATUS";
            this.gcolStatus.FieldName = "status";
            this.gcolStatus.Name = "gcolStatus";
            this.gcolStatus.OptionsColumn.ReadOnly = true;
            this.gcolStatus.Visible = true;
            this.gcolStatus.VisibleIndex = 5;
            this.gcolStatus.Width = 50;
            // 
            // memoDatosCliente
            // 
            this.memoDatosCliente.Location = new System.Drawing.Point(5, 68);
            this.memoDatosCliente.Name = "memoDatosCliente";
            this.memoDatosCliente.Properties.ReadOnly = true;
            this.memoDatosCliente.Size = new System.Drawing.Size(331, 151);
            this.memoDatosCliente.TabIndex = 1;
            // 
            // lkeClientes
            // 
            this.lkeClientes.Location = new System.Drawing.Point(5, 38);
            this.lkeClientes.Name = "lkeClientes";
            this.lkeClientes.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkeClientes.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("idcliente", "ID", 30, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("fotonombre", "fotonombre", 66, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("nombre", "Nombre", 200, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.Ascending, DevExpress.Utils.DefaultBoolean.Default)});
            this.lkeClientes.Properties.DataSource = this.wClientesBindingSource;
            this.lkeClientes.Properties.DisplayMember = "nombre";
            this.lkeClientes.Properties.NullText = "- Seleccione un cliente";
            this.lkeClientes.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.lkeClientes.Properties.ValueMember = "idcliente";
            this.lkeClientes.Size = new System.Drawing.Size(331, 20);
            this.lkeClientes.TabIndex = 0;
            // 
            // wClientesBindingSource
            // 
            this.wClientesBindingSource.DataMember = "w_Clientes";
            this.wClientesBindingSource.DataSource = this.dsDatos;
            // 
            // dsDatos
            // 
            this.dsDatos.DataSetName = "dsDatos";
            this.dsDatos.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.btnBuscar);
            this.groupControl1.Controls.Add(this.labelControl10);
            this.groupControl1.Controls.Add(this.labelControl9);
            this.groupControl1.Controls.Add(this.labelControl8);
            this.groupControl1.Controls.Add(this.picTrasera);
            this.groupControl1.Controls.Add(this.picFrontal);
            this.groupControl1.Controls.Add(this.picFotografia);
            this.groupControl1.Controls.Add(this.lkeClientes);
            this.groupControl1.Controls.Add(this.memoDatosCliente);
            this.groupControl1.Location = new System.Drawing.Point(12, 12);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(959, 224);
            this.groupControl1.TabIndex = 2;
            this.groupControl1.Text = "Datos del Cliente";
            this.groupControl1.Paint += new System.Windows.Forms.PaintEventHandler(this.groupControl1_Paint);
            // 
            // btnBuscar
            // 
            this.btnBuscar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscar.ImageOptions.Image")));
            this.btnBuscar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnBuscar.Location = new System.Drawing.Point(342, 23);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(71, 35);
            this.btnBuscar.TabIndex = 38;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // labelControl10
            // 
            this.labelControl10.Location = new System.Drawing.Point(840, 50);
            this.labelControl10.Name = "labelControl10";
            this.labelControl10.Size = new System.Drawing.Size(114, 13);
            this.labelControl10.TabIndex = 7;
            this.labelControl10.Text = "Identificación (trasera):";
            // 
            // labelControl9
            // 
            this.labelControl9.Location = new System.Drawing.Point(637, 50);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(111, 13);
            this.labelControl9.TabIndex = 6;
            this.labelControl9.Text = "Identificación (frontal):";
            // 
            // labelControl8
            // 
            this.labelControl8.Location = new System.Drawing.Point(516, 50);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(26, 13);
            this.labelControl8.TabIndex = 5;
            this.labelControl8.Text = "Foto:";
            // 
            // picTrasera
            // 
            this.picTrasera.Cursor = System.Windows.Forms.Cursors.Default;
            this.picTrasera.Location = new System.Drawing.Point(754, 69);
            this.picTrasera.Name = "picTrasera";
            this.picTrasera.Properties.NullText = "SIN IMAGEN";
            this.picTrasera.Properties.ShowMenu = false;
            this.picTrasera.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            this.picTrasera.Size = new System.Drawing.Size(200, 150);
            this.picTrasera.TabIndex = 4;
            // 
            // picFrontal
            // 
            this.picFrontal.Cursor = System.Windows.Forms.Cursors.Default;
            this.picFrontal.Location = new System.Drawing.Point(548, 69);
            this.picFrontal.Name = "picFrontal";
            this.picFrontal.Properties.NullText = "SIN IMAGEN";
            this.picFrontal.Properties.ShowMenu = false;
            this.picFrontal.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            this.picFrontal.Size = new System.Drawing.Size(200, 150);
            this.picFrontal.TabIndex = 3;
            // 
            // picFotografia
            // 
            this.picFotografia.Cursor = System.Windows.Forms.Cursors.Default;
            this.picFotografia.Location = new System.Drawing.Point(342, 69);
            this.picFotografia.Name = "picFotografia";
            this.picFotografia.Properties.NullText = "SIN IMAGEN";
            this.picFotografia.Properties.ShowMenu = false;
            this.picFotografia.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            this.picFotografia.Size = new System.Drawing.Size(200, 150);
            this.picFotografia.TabIndex = 2;
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this.lblavisoo);
            this.groupControl2.Controls.Add(this.txtclientevirtual);
            this.groupControl2.Controls.Add(this.labelControl17);
            this.groupControl2.Controls.Add(this.chkdigital);
            this.groupControl2.Controls.Add(this.txtbonoenable);
            this.groupControl2.Controls.Add(this.labelControl16);
            this.groupControl2.Controls.Add(this.labelControl11);
            this.groupControl2.Controls.Add(this.memoComentario);
            this.groupControl2.Controls.Add(this.labelControl12);
            this.groupControl2.Controls.Add(this.picFirma);
            this.groupControl2.Controls.Add(this.lkeMontoVale);
            this.groupControl2.Controls.Add(this.txtSaldoFinal);
            this.groupControl2.Controls.Add(this.labelControl7);
            this.groupControl2.Controls.Add(this.txtInteresMensual);
            this.groupControl2.Controls.Add(this.labelControl6);
            this.groupControl2.Controls.Add(this.txtInteresQuincenal);
            this.groupControl2.Controls.Add(this.labelControl5);
            this.groupControl2.Controls.Add(this.lkeTipoPrestamo);
            this.groupControl2.Controls.Add(this.labelControl4);
            this.groupControl2.Controls.Add(this.labelControl3);
            this.groupControl2.Controls.Add(this.txtDistribuidor);
            this.groupControl2.Controls.Add(this.labelControl2);
            this.groupControl2.Controls.Add(this.txtNumVale);
            this.groupControl2.Controls.Add(this.labelControl1);
            this.groupControl2.Controls.Add(this.dateFechaPagare);
            this.groupControl2.Location = new System.Drawing.Point(12, 242);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(856, 206);
            this.groupControl2.TabIndex = 3;
            this.groupControl2.Text = "Datos del Vale";
            // 
            // lblavisoo
            // 
            this.lblavisoo.AutoSize = true;
            this.lblavisoo.Location = new System.Drawing.Point(125, 24);
            this.lblavisoo.Name = "lblavisoo";
            this.lblavisoo.Size = new System.Drawing.Size(496, 13);
            this.lblavisoo.TabIndex = 28;
            this.lblavisoo.Text = "TELCLEA EL CLIENTE EN EL CUADRO DE BUSQUEDA, SINO SE ENCUENTRA, FAVOR DE REGISTRA" +
    "RLO";
            this.lblavisoo.Visible = false;
            // 
            // txtclientevirtual
            // 
            this.txtclientevirtual.Enabled = false;
            this.txtclientevirtual.Location = new System.Drawing.Point(327, 49);
            this.txtclientevirtual.Name = "txtclientevirtual";
            this.txtclientevirtual.Properties.Mask.EditMask = "d";
            this.txtclientevirtual.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtclientevirtual.Size = new System.Drawing.Size(341, 20);
            this.txtclientevirtual.TabIndex = 27;
            // 
            // labelControl17
            // 
            this.labelControl17.Location = new System.Drawing.Point(246, 49);
            this.labelControl17.Name = "labelControl17";
            this.labelControl17.Size = new System.Drawing.Size(75, 13);
            this.labelControl17.TabIndex = 26;
            this.labelControl17.Text = "Nombre cliente:";
            // 
            // chkdigital
            // 
            this.chkdigital.AutoSize = true;
            this.chkdigital.Location = new System.Drawing.Point(18, 23);
            this.chkdigital.Name = "chkdigital";
            this.chkdigital.Size = new System.Drawing.Size(101, 17);
            this.chkdigital.TabIndex = 25;
            this.chkdigital.Text = "Vale electronico";
            this.chkdigital.UseVisualStyleBackColor = true;
            this.chkdigital.CheckedChanged += new System.EventHandler(this.chkdigital_CheckedChanged);
            // 
            // txtbonoenable
            // 
            this.txtbonoenable.Location = new System.Drawing.Point(98, 180);
            this.txtbonoenable.Name = "txtbonoenable";
            this.txtbonoenable.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtbonoenable.Properties.Appearance.Options.UseFont = true;
            this.txtbonoenable.Properties.Appearance.Options.UseTextOptions = true;
            this.txtbonoenable.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.txtbonoenable.Properties.Mask.EditMask = "c";
            this.txtbonoenable.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtbonoenable.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.txtbonoenable.Properties.ReadOnly = true;
            this.txtbonoenable.Size = new System.Drawing.Size(140, 20);
            this.txtbonoenable.TabIndex = 23;
            // 
            // labelControl16
            // 
            this.labelControl16.Location = new System.Drawing.Point(5, 183);
            this.labelControl16.Name = "labelControl16";
            this.labelControl16.Size = new System.Drawing.Size(78, 13);
            this.labelControl16.TabIndex = 22;
            this.labelControl16.Text = "Monto del bono:";
            // 
            // labelControl11
            // 
            this.labelControl11.Location = new System.Drawing.Point(244, 183);
            this.labelControl11.Name = "labelControl11";
            this.labelControl11.Size = new System.Drawing.Size(33, 13);
            this.labelControl11.TabIndex = 20;
            this.labelControl11.Text = "Fecha:";
            // 
            // memoComentario
            // 
            this.memoComentario.Location = new System.Drawing.Point(327, 128);
            this.memoComentario.Name = "memoComentario";
            this.memoComentario.Properties.ReadOnly = true;
            this.memoComentario.Size = new System.Drawing.Size(341, 46);
            this.memoComentario.TabIndex = 19;
            // 
            // labelControl12
            // 
            this.labelControl12.Location = new System.Drawing.Point(244, 131);
            this.labelControl12.Name = "labelControl12";
            this.labelControl12.Size = new System.Drawing.Size(64, 13);
            this.labelControl12.TabIndex = 18;
            this.labelControl12.Text = "Observación:";
            // 
            // picFirma
            // 
            this.picFirma.Cursor = System.Windows.Forms.Cursors.Default;
            this.picFirma.Location = new System.Drawing.Point(674, 23);
            this.picFirma.Name = "picFirma";
            this.picFirma.Properties.NullText = "SIN IMAGEN";
            this.picFirma.Properties.ShowMenu = false;
            this.picFirma.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            this.picFirma.Size = new System.Drawing.Size(175, 130);
            this.picFirma.TabIndex = 15;
            // 
            // lkeMontoVale
            // 
            this.lkeMontoVale.Location = new System.Drawing.Point(98, 76);
            this.lkeMontoVale.Name = "lkeMontoVale";
            this.lkeMontoVale.Properties.AutoSearchColumnIndex = 1;
            this.lkeMontoVale.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkeMontoVale.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("idtipovale", "ID"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("monto", "MONTO", 200, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lkeMontoVale.Properties.DataSource = this.tipovalesBindingSource;
            this.lkeMontoVale.Properties.DisplayFormat.FormatString = "c";
            this.lkeMontoVale.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.lkeMontoVale.Properties.DisplayMember = "monto";
            this.lkeMontoVale.Properties.EditFormat.FormatString = "c";
            this.lkeMontoVale.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.lkeMontoVale.Properties.KeyMember = "idtipovale";
            this.lkeMontoVale.Properties.NullText = "- Seleccione monto";
            this.lkeMontoVale.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            this.lkeMontoVale.Properties.ValueMember = "monto";
            this.lkeMontoVale.Size = new System.Drawing.Size(140, 20);
            this.lkeMontoVale.TabIndex = 8;
            this.lkeMontoVale.EditValueChanged += new System.EventHandler(this.lkeMontoVale_EditValueChanged);
            // 
            // tipovalesBindingSource
            // 
            this.tipovalesBindingSource.DataMember = "tipovales";
            this.tipovalesBindingSource.DataSource = this.dsDatos;
            // 
            // txtSaldoFinal
            // 
            this.txtSaldoFinal.Location = new System.Drawing.Point(98, 154);
            this.txtSaldoFinal.Name = "txtSaldoFinal";
            this.txtSaldoFinal.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtSaldoFinal.Properties.Appearance.Options.UseFont = true;
            this.txtSaldoFinal.Properties.Appearance.Options.UseTextOptions = true;
            this.txtSaldoFinal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.txtSaldoFinal.Properties.Mask.EditMask = "c";
            this.txtSaldoFinal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtSaldoFinal.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.txtSaldoFinal.Properties.ReadOnly = true;
            this.txtSaldoFinal.Size = new System.Drawing.Size(140, 20);
            this.txtSaldoFinal.TabIndex = 14;
            // 
            // labelControl7
            // 
            this.labelControl7.Location = new System.Drawing.Point(5, 157);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(53, 13);
            this.labelControl7.TabIndex = 13;
            this.labelControl7.Text = "Saldo final:";
            // 
            // txtInteresMensual
            // 
            this.txtInteresMensual.Location = new System.Drawing.Point(98, 128);
            this.txtInteresMensual.Name = "txtInteresMensual";
            this.txtInteresMensual.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtInteresMensual.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.txtInteresMensual.Properties.Appearance.Options.UseFont = true;
            this.txtInteresMensual.Properties.Appearance.Options.UseForeColor = true;
            this.txtInteresMensual.Properties.Appearance.Options.UseTextOptions = true;
            this.txtInteresMensual.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.txtInteresMensual.Properties.Mask.EditMask = "f";
            this.txtInteresMensual.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtInteresMensual.Properties.ReadOnly = true;
            this.txtInteresMensual.Size = new System.Drawing.Size(140, 20);
            this.txtInteresMensual.TabIndex = 12;
            // 
            // labelControl6
            // 
            this.labelControl6.Location = new System.Drawing.Point(5, 131);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(81, 13);
            this.labelControl6.TabIndex = 11;
            this.labelControl6.Text = "Interés mensual:";
            // 
            // txtInteresQuincenal
            // 
            this.txtInteresQuincenal.Location = new System.Drawing.Point(98, 102);
            this.txtInteresQuincenal.Name = "txtInteresQuincenal";
            this.txtInteresQuincenal.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.txtInteresQuincenal.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.txtInteresQuincenal.Properties.Appearance.Options.UseFont = true;
            this.txtInteresQuincenal.Properties.Appearance.Options.UseForeColor = true;
            this.txtInteresQuincenal.Properties.Appearance.Options.UseTextOptions = true;
            this.txtInteresQuincenal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.txtInteresQuincenal.Properties.Mask.EditMask = "f";
            this.txtInteresQuincenal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtInteresQuincenal.Properties.ReadOnly = true;
            this.txtInteresQuincenal.Size = new System.Drawing.Size(140, 20);
            this.txtInteresQuincenal.TabIndex = 10;
            // 
            // labelControl5
            // 
            this.labelControl5.Location = new System.Drawing.Point(5, 105);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(87, 13);
            this.labelControl5.TabIndex = 9;
            this.labelControl5.Text = "Interés quincenal:";
            // 
            // lkeTipoPrestamo
            // 
            this.lkeTipoPrestamo.Location = new System.Drawing.Point(327, 102);
            this.lkeTipoPrestamo.Name = "lkeTipoPrestamo";
            this.lkeTipoPrestamo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkeTipoPrestamo.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("idtipoprestamo", "ID"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("descripcion", "PERIODO", 200, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lkeTipoPrestamo.Properties.DataSource = this.tiposprestamoBindingSource;
            this.lkeTipoPrestamo.Properties.DisplayMember = "descripcion";
            this.lkeTipoPrestamo.Properties.NullText = "- Seleccione el periodo";
            this.lkeTipoPrestamo.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            this.lkeTipoPrestamo.Properties.ValueMember = "idtipoprestamo";
            this.lkeTipoPrestamo.Size = new System.Drawing.Size(341, 20);
            this.lkeTipoPrestamo.TabIndex = 9;
            this.lkeTipoPrestamo.EditValueChanged += new System.EventHandler(this.lkeTipoPrestamo_EditValueChanged);
            this.lkeTipoPrestamo.Leave += new System.EventHandler(this.LkeTipoPrestamo_Leave);
            // 
            // tiposprestamoBindingSource
            // 
            this.tiposprestamoBindingSource.DataMember = "tiposprestamo";
            this.tiposprestamoBindingSource.DataSource = this.dsDatos;
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(244, 105);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(40, 13);
            this.labelControl4.TabIndex = 7;
            this.labelControl4.Text = "Periodo:";
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(5, 79);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(74, 13);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Monto del vale:";
            // 
            // txtDistribuidor
            // 
            this.txtDistribuidor.Location = new System.Drawing.Point(327, 76);
            this.txtDistribuidor.Name = "txtDistribuidor";
            this.txtDistribuidor.Properties.ReadOnly = true;
            this.txtDistribuidor.Size = new System.Drawing.Size(341, 20);
            this.txtDistribuidor.TabIndex = 3;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(244, 79);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(58, 13);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Distribuidor:";
            // 
            // txtNumVale
            // 
            this.txtNumVale.Location = new System.Drawing.Point(98, 46);
            this.txtNumVale.Name = "txtNumVale";
            this.txtNumVale.Properties.Mask.EditMask = "d";
            this.txtNumVale.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtNumVale.Size = new System.Drawing.Size(140, 20);
            this.txtNumVale.TabIndex = 1;
            this.txtNumVale.EditValueChanged += new System.EventHandler(this.txtNumVale_EditValueChanged);
            this.txtNumVale.Leave += new System.EventHandler(this.txtNumVale_Leave);
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(7, 49);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(79, 13);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Número de vale:";
            // 
            // dateFechaPagare
            // 
            this.dateFechaPagare.EditValue = null;
            this.dateFechaPagare.Enabled = false;
            this.dateFechaPagare.Location = new System.Drawing.Point(327, 181);
            this.dateFechaPagare.Name = "dateFechaPagare";
            this.dateFechaPagare.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.dateFechaPagare.Properties.Appearance.Options.UseFont = true;
            this.dateFechaPagare.Properties.Appearance.Options.UseTextOptions = true;
            this.dateFechaPagare.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.dateFechaPagare.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFechaPagare.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFechaPagare.Properties.DisplayFormat.FormatString = "";
            this.dateFechaPagare.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateFechaPagare.Properties.EditFormat.FormatString = "";
            this.dateFechaPagare.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dateFechaPagare.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.dateFechaPagare.Size = new System.Drawing.Size(187, 20);
            this.dateFechaPagare.TabIndex = 21;
            this.dateFechaPagare.EditValueChanged += new System.EventHandler(this.dateFechaPagare_EditValueChanged);
            // 
            // btnagregarbono
            // 
            this.btnagregarbono.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnagregarbono.ImageOptions.Image")));
            this.btnagregarbono.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnagregarbono.Location = new System.Drawing.Point(16, 63);
            this.btnagregarbono.Name = "btnagregarbono";
            this.btnagregarbono.Size = new System.Drawing.Size(105, 39);
            this.btnagregarbono.TabIndex = 63;
            this.btnagregarbono.Text = "Agregar";
            this.btnagregarbono.Click += new System.EventHandler(this.Btnagregarbono_Click);
            // 
            // w_ClientesTableAdapter
            // 
            this.w_ClientesTableAdapter.ClearBeforeFill = true;
            // 
            // tiposprestamoTableAdapter
            // 
            this.tiposprestamoTableAdapter.ClearBeforeFill = true;
            // 
            // tipovalesTableAdapter
            // 
            this.tipovalesTableAdapter.ClearBeforeFill = true;
            // 
            // btnGuardar
            // 
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(876, 296);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(96, 51);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // tabPeriodosPagos
            // 
            this.tabPeriodosPagos.Controls.Add(this.tabPeriodosPago);
            this.tabPeriodosPagos.Controls.Add(this.tabHistorialPagares);
            this.tabPeriodosPagos.Controls.Add(this.tabNavigationPage1);
            this.tabPeriodosPagos.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPeriodosPagos.Location = new System.Drawing.Point(12, 475);
            this.tabPeriodosPagos.Name = "tabPeriodosPagos";
            this.tabPeriodosPagos.PageProperties.ShowMode = DevExpress.XtraBars.Navigation.ItemShowMode.ImageAndText;
            this.tabPeriodosPagos.Pages.AddRange(new DevExpress.XtraBars.Navigation.NavigationPageBase[] {
            this.tabPeriodosPago,
            this.tabHistorialPagares,
            this.tabNavigationPage1});
            this.tabPeriodosPagos.RegularSize = new System.Drawing.Size(855, 272);
            this.tabPeriodosPagos.SelectedPage = this.tabPeriodosPago;
            this.tabPeriodosPagos.Size = new System.Drawing.Size(855, 272);
            this.tabPeriodosPagos.TabIndex = 10;
            // 
            // tabPeriodosPago
            // 
            this.tabPeriodosPago.Caption = "Periodos de Pago";
            this.tabPeriodosPago.Controls.Add(this.gcPeriods);
            this.tabPeriodosPago.Name = "tabPeriodosPago";
            this.tabPeriodosPago.PageText = "";
            this.tabPeriodosPago.Size = new System.Drawing.Size(837, 227);
            // 
            // gcPeriods
            // 
            this.gcPeriods.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcPeriods.Location = new System.Drawing.Point(0, 0);
            this.gcPeriods.MainView = this.gvPeriods;
            this.gcPeriods.Name = "gcPeriods";
            this.gcPeriods.Size = new System.Drawing.Size(837, 227);
            this.gcPeriods.TabIndex = 0;
            this.gcPeriods.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvPeriods});
            // 
            // gvPeriods
            // 
            this.gvPeriods.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcNumPago,
            this.gcFechaPago,
            this.gcCantidadPagar,
            this.gcSaldo});
            this.gvPeriods.GridControl = this.gcPeriods;
            this.gvPeriods.Name = "gvPeriods";
            this.gvPeriods.OptionsBehavior.Editable = false;
            this.gvPeriods.OptionsView.ShowFooter = true;
            this.gvPeriods.OptionsView.ShowGroupPanel = false;
            // 
            // gcNumPago
            // 
            this.gcNumPago.AppearanceCell.Options.UseTextOptions = true;
            this.gcNumPago.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcNumPago.AppearanceHeader.Options.UseTextOptions = true;
            this.gcNumPago.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcNumPago.Caption = "NÚMERO DE PAGO";
            this.gcNumPago.FieldName = "NUM_PAGO";
            this.gcNumPago.Name = "gcNumPago";
            this.gcNumPago.Visible = true;
            this.gcNumPago.VisibleIndex = 0;
            this.gcNumPago.Width = 115;
            // 
            // gcFechaPago
            // 
            this.gcFechaPago.AppearanceCell.Options.UseTextOptions = true;
            this.gcFechaPago.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcFechaPago.AppearanceHeader.Options.UseTextOptions = true;
            this.gcFechaPago.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcFechaPago.Caption = "FECHA DE PAGO";
            this.gcFechaPago.DisplayFormat.FormatString = "d";
            this.gcFechaPago.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gcFechaPago.FieldName = "FECHA_PAGO";
            this.gcFechaPago.Name = "gcFechaPago";
            this.gcFechaPago.Visible = true;
            this.gcFechaPago.VisibleIndex = 1;
            this.gcFechaPago.Width = 246;
            // 
            // gcCantidadPagar
            // 
            this.gcCantidadPagar.AppearanceCell.Options.UseTextOptions = true;
            this.gcCantidadPagar.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcCantidadPagar.AppearanceHeader.Options.UseTextOptions = true;
            this.gcCantidadPagar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcCantidadPagar.Caption = "CANTIDAD A PAGAR";
            this.gcCantidadPagar.DisplayFormat.FormatString = "c";
            this.gcCantidadPagar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcCantidadPagar.FieldName = "CANTIDAD";
            this.gcCantidadPagar.Name = "gcCantidadPagar";
            this.gcCantidadPagar.Visible = true;
            this.gcCantidadPagar.VisibleIndex = 2;
            this.gcCantidadPagar.Width = 226;
            // 
            // gcSaldo
            // 
            this.gcSaldo.AppearanceCell.Options.UseTextOptions = true;
            this.gcSaldo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcSaldo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcSaldo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcSaldo.Caption = "SALDO PRÉSTAMO";
            this.gcSaldo.DisplayFormat.FormatString = "c";
            this.gcSaldo.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcSaldo.FieldName = "SALDO";
            this.gcSaldo.Name = "gcSaldo";
            this.gcSaldo.Visible = true;
            this.gcSaldo.VisibleIndex = 3;
            this.gcSaldo.Width = 232;
            // 
            // tabHistorialPagares
            // 
            this.tabHistorialPagares.Caption = "Historial de Pagarés";
            this.tabHistorialPagares.Controls.Add(this.gcHistorialPagares);
            this.tabHistorialPagares.Name = "tabHistorialPagares";
            this.tabHistorialPagares.Size = new System.Drawing.Size(837, 226);
            // 
            // gcHistorialPagares
            // 
            this.gcHistorialPagares.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcHistorialPagares.Location = new System.Drawing.Point(0, 0);
            this.gcHistorialPagares.MainView = this.gvHistorialPagares;
            this.gcHistorialPagares.Name = "gcHistorialPagares";
            this.gcHistorialPagares.Size = new System.Drawing.Size(837, 226);
            this.gcHistorialPagares.TabIndex = 0;
            this.gcHistorialPagares.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvHistorialPagares});
            // 
            // gvHistorialPagares
            // 
            this.gvHistorialPagares.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcolIdPagare,
            this.gcolNumPagare,
            this.gcolIdSucursal,
            this.gcolDescSucursal,
            this.gcolPlazo,
            this.gcolPrestamo,
            this.gcolTotal,
            this.gcolStatus,
            this.gcolFecha,
            this.gcolVencimiento,
            this.gcolNumDistribuidor,
            this.gcolDistribuidor});
            gridFormatRule1.ApplyToRow = true;
            gridFormatRule1.Column = this.gcolStatus;
            gridFormatRule1.Name = "FormatC";
            formatConditionRuleValue1.Condition = DevExpress.XtraEditors.FormatCondition.Equal;
            formatConditionRuleValue1.PredefinedName = "Red Fill, Red Text";
            formatConditionRuleValue1.Value1 = "\'C\'";
            gridFormatRule1.Rule = formatConditionRuleValue1;
            gridFormatRule2.Column = this.gcolStatus;
            gridFormatRule2.Name = "FormatD";
            formatConditionRuleExpression1.Expression = "ToStr([status]) = \'D\'";
            formatConditionRuleExpression1.PredefinedName = "Green Fill, Green Text";
            gridFormatRule2.Rule = formatConditionRuleExpression1;
            this.gvHistorialPagares.FormatRules.Add(gridFormatRule1);
            this.gvHistorialPagares.FormatRules.Add(gridFormatRule2);
            this.gvHistorialPagares.GridControl = this.gcHistorialPagares;
            this.gvHistorialPagares.Name = "gvHistorialPagares";
            this.gvHistorialPagares.OptionsView.ShowFooter = true;
            this.gvHistorialPagares.OptionsView.ShowGroupPanel = false;
            // 
            // gcolIdPagare
            // 
            this.gcolIdPagare.Caption = "ID PAGARÉ";
            this.gcolIdPagare.FieldName = "idpagare";
            this.gcolIdPagare.Name = "gcolIdPagare";
            this.gcolIdPagare.OptionsColumn.ReadOnly = true;
            // 
            // gcolNumPagare
            // 
            this.gcolNumPagare.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolNumPagare.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolNumPagare.Caption = "PAGARÉ";
            this.gcolNumPagare.FieldName = "pagare_num";
            this.gcolNumPagare.Name = "gcolNumPagare";
            this.gcolNumPagare.OptionsColumn.ReadOnly = true;
            this.gcolNumPagare.Visible = true;
            this.gcolNumPagare.VisibleIndex = 0;
            this.gcolNumPagare.Width = 60;
            // 
            // gcolIdSucursal
            // 
            this.gcolIdSucursal.Caption = "ID SUCURSAL";
            this.gcolIdSucursal.FieldName = "idsucursal";
            this.gcolIdSucursal.Name = "gcolIdSucursal";
            this.gcolIdSucursal.OptionsColumn.ReadOnly = true;
            // 
            // gcolDescSucursal
            // 
            this.gcolDescSucursal.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolDescSucursal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolDescSucursal.Caption = "SUCURSAL";
            this.gcolDescSucursal.FieldName = "descripcionsucursal";
            this.gcolDescSucursal.Name = "gcolDescSucursal";
            this.gcolDescSucursal.OptionsColumn.ReadOnly = true;
            this.gcolDescSucursal.Visible = true;
            this.gcolDescSucursal.VisibleIndex = 1;
            this.gcolDescSucursal.Width = 112;
            // 
            // gcolPlazo
            // 
            this.gcolPlazo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPlazo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPlazo.Caption = "PLAZO";
            this.gcolPlazo.FieldName = "plazo";
            this.gcolPlazo.Name = "gcolPlazo";
            this.gcolPlazo.OptionsColumn.ReadOnly = true;
            this.gcolPlazo.Visible = true;
            this.gcolPlazo.VisibleIndex = 2;
            this.gcolPlazo.Width = 71;
            // 
            // gcolPrestamo
            // 
            this.gcolPrestamo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPrestamo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPrestamo.Caption = "PRÉSTAMO";
            this.gcolPrestamo.DisplayFormat.FormatString = "c";
            this.gcolPrestamo.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolPrestamo.FieldName = "prestamo";
            this.gcolPrestamo.Name = "gcolPrestamo";
            this.gcolPrestamo.OptionsColumn.ReadOnly = true;
            this.gcolPrestamo.Visible = true;
            this.gcolPrestamo.VisibleIndex = 3;
            this.gcolPrestamo.Width = 91;
            // 
            // gcolTotal
            // 
            this.gcolTotal.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolTotal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTotal.Caption = "TOTAL A PAGAR";
            this.gcolTotal.DisplayFormat.FormatString = "c";
            this.gcolTotal.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolTotal.FieldName = "total";
            this.gcolTotal.Name = "gcolTotal";
            this.gcolTotal.OptionsColumn.ReadOnly = true;
            this.gcolTotal.Visible = true;
            this.gcolTotal.VisibleIndex = 4;
            this.gcolTotal.Width = 91;
            // 
            // gcolFecha
            // 
            this.gcolFecha.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolFecha.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolFecha.Caption = "FECHA";
            this.gcolFecha.DisplayFormat.FormatString = "d";
            this.gcolFecha.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gcolFecha.FieldName = "fecha";
            this.gcolFecha.Name = "gcolFecha";
            this.gcolFecha.OptionsColumn.ReadOnly = true;
            this.gcolFecha.Visible = true;
            this.gcolFecha.VisibleIndex = 6;
            this.gcolFecha.Width = 71;
            // 
            // gcolVencimiento
            // 
            this.gcolVencimiento.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolVencimiento.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolVencimiento.Caption = "VENCIMIENTO";
            this.gcolVencimiento.DisplayFormat.FormatString = "d";
            this.gcolVencimiento.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gcolVencimiento.FieldName = "vencimiento";
            this.gcolVencimiento.Name = "gcolVencimiento";
            this.gcolVencimiento.OptionsColumn.ReadOnly = true;
            this.gcolVencimiento.Visible = true;
            this.gcolVencimiento.VisibleIndex = 7;
            this.gcolVencimiento.Width = 79;
            // 
            // gcolNumDistribuidor
            // 
            this.gcolNumDistribuidor.Caption = "NUM DISTRIBUIDOR";
            this.gcolNumDistribuidor.FieldName = "numdistribuidor";
            this.gcolNumDistribuidor.Name = "gcolNumDistribuidor";
            this.gcolNumDistribuidor.OptionsColumn.ReadOnly = true;
            // 
            // gcolDistribuidor
            // 
            this.gcolDistribuidor.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolDistribuidor.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolDistribuidor.Caption = "DISTRIBUIDOR";
            this.gcolDistribuidor.FieldName = "nombre";
            this.gcolDistribuidor.Name = "gcolDistribuidor";
            this.gcolDistribuidor.OptionsColumn.ReadOnly = true;
            this.gcolDistribuidor.Visible = true;
            this.gcolDistribuidor.VisibleIndex = 8;
            this.gcolDistribuidor.Width = 194;
            // 
            // tabNavigationPage1
            // 
            this.tabNavigationPage1.Appearance.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.tabNavigationPage1.Appearance.Options.UseBackColor = true;
            this.tabNavigationPage1.Caption = "Alertas";
            this.tabNavigationPage1.Controls.Add(this.txtalerta);
            this.tabNavigationPage1.Name = "tabNavigationPage1";
            this.tabNavigationPage1.Size = new System.Drawing.Size(837, 226);
            // 
            // txtalerta
            // 
            this.txtalerta.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtalerta.Location = new System.Drawing.Point(0, 0);
            this.txtalerta.Multiline = true;
            this.txtalerta.Name = "txtalerta";
            this.txtalerta.ReadOnly = true;
            this.txtalerta.Size = new System.Drawing.Size(834, 223);
            this.txtalerta.TabIndex = 0;
            // 
            // groupControl3
            // 
            this.groupControl3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl3.Controls.Add(this.chkreimpvirtual);
            this.groupControl3.Controls.Add(this.labelControl13);
            this.groupControl3.Controls.Add(this.txtnumpagare);
            this.groupControl3.Controls.Add(this.btnReimprimirRecibos);
            this.groupControl3.Location = new System.Drawing.Point(879, 615);
            this.groupControl3.Name = "groupControl3";
            this.groupControl3.Size = new System.Drawing.Size(140, 132);
            this.groupControl3.TabIndex = 46;
            this.groupControl3.Text = "Reimpresión de Pagares";
            // 
            // chkreimpvirtual
            // 
            this.chkreimpvirtual.AutoSize = true;
            this.chkreimpvirtual.Location = new System.Drawing.Point(13, 22);
            this.chkreimpvirtual.Name = "chkreimpvirtual";
            this.chkreimpvirtual.Size = new System.Drawing.Size(101, 17);
            this.chkreimpvirtual.TabIndex = 62;
            this.chkreimpvirtual.Text = "Vale electronico";
            this.chkreimpvirtual.UseVisualStyleBackColor = true;
            // 
            // labelControl13
            // 
            this.labelControl13.Location = new System.Drawing.Point(16, 40);
            this.labelControl13.Name = "labelControl13";
            this.labelControl13.Size = new System.Drawing.Size(44, 13);
            this.labelControl13.TabIndex = 61;
            this.labelControl13.Text = "Num Vale";
            // 
            // txtnumpagare
            // 
            this.txtnumpagare.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtnumpagare.Location = new System.Drawing.Point(15, 59);
            this.txtnumpagare.Name = "txtnumpagare";
            this.txtnumpagare.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtnumpagare.Size = new System.Drawing.Size(107, 20);
            this.txtnumpagare.TabIndex = 46;
            // 
            // btnReimprimirRecibos
            // 
            this.btnReimprimirRecibos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReimprimirRecibos.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnReimprimirRecibos.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnReimprimirRecibos.ImageOptions.Image")));
            this.btnReimprimirRecibos.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnReimprimirRecibos.Location = new System.Drawing.Point(15, 85);
            this.btnReimprimirRecibos.Name = "btnReimprimirRecibos";
            this.btnReimprimirRecibos.Size = new System.Drawing.Size(107, 42);
            this.btnReimprimirRecibos.TabIndex = 58;
            this.btnReimprimirRecibos.Text = "Reimprimir";
            this.btnReimprimirRecibos.Click += new System.EventHandler(this.btnReimprimirRecibos_Click);
            // 
            // btnsaldos
            // 
            this.btnsaldos.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnsaldos.ImageOptions.Image")));
            this.btnsaldos.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnsaldos.Location = new System.Drawing.Point(876, 242);
            this.btnsaldos.Name = "btnsaldos";
            this.btnsaldos.Size = new System.Drawing.Size(96, 51);
            this.btnsaldos.TabIndex = 47;
            this.btnsaldos.Text = "Saldo Dist.";
            this.btnsaldos.Click += new System.EventHandler(this.btnsaldos_Click);
            // 
            // btncanpagare
            // 
            this.btncanpagare.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btncanpagare.ImageOptions.Image")));
            this.btncanpagare.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btncanpagare.Location = new System.Drawing.Point(16, 85);
            this.btncanpagare.Name = "btncanpagare";
            this.btncanpagare.Size = new System.Drawing.Size(106, 42);
            this.btncanpagare.TabIndex = 48;
            this.btncanpagare.Text = "Cancelar";
            this.btncanpagare.Click += new System.EventHandler(this.btncanpagare_Click);
            // 
            // groupControl4
            // 
            this.groupControl4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl4.Controls.Add(this.chkcancelarvirtual);
            this.groupControl4.Controls.Add(this.labelControl14);
            this.groupControl4.Controls.Add(this.btncanpagare);
            this.groupControl4.Controls.Add(this.txtcancelar);
            this.groupControl4.Location = new System.Drawing.Point(876, 475);
            this.groupControl4.Name = "groupControl4";
            this.groupControl4.Size = new System.Drawing.Size(140, 134);
            this.groupControl4.TabIndex = 62;
            this.groupControl4.Text = "Cancelar Pagare";
            // 
            // chkcancelarvirtual
            // 
            this.chkcancelarvirtual.AutoSize = true;
            this.chkcancelarvirtual.Location = new System.Drawing.Point(16, 20);
            this.chkcancelarvirtual.Name = "chkcancelarvirtual";
            this.chkcancelarvirtual.Size = new System.Drawing.Size(101, 17);
            this.chkcancelarvirtual.TabIndex = 29;
            this.chkcancelarvirtual.Text = "Vale electronico";
            this.chkcancelarvirtual.UseVisualStyleBackColor = true;
            this.chkcancelarvirtual.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // labelControl14
            // 
            this.labelControl14.Location = new System.Drawing.Point(19, 40);
            this.labelControl14.Name = "labelControl14";
            this.labelControl14.Size = new System.Drawing.Size(48, 13);
            this.labelControl14.TabIndex = 61;
            this.labelControl14.Text = "Num. Vale";
            // 
            // txtcancelar
            // 
            this.txtcancelar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtcancelar.Location = new System.Drawing.Point(16, 59);
            this.txtcancelar.Name = "txtcancelar";
            this.txtcancelar.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtcancelar.Size = new System.Drawing.Size(107, 20);
            this.txtcancelar.TabIndex = 46;
            // 
            // groupControl5
            // 
            this.groupControl5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl5.Controls.Add(this.txtbono);
            this.groupControl5.Controls.Add(this.labelControl15);
            this.groupControl5.Controls.Add(this.btnagregarbono);
            this.groupControl5.Location = new System.Drawing.Point(876, 351);
            this.groupControl5.Name = "groupControl5";
            this.groupControl5.Size = new System.Drawing.Size(140, 113);
            this.groupControl5.TabIndex = 63;
            this.groupControl5.Text = "Agregar Bono";
            // 
            // txtbono
            // 
            this.txtbono.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtbono.EditValue = "";
            this.txtbono.Location = new System.Drawing.Point(16, 37);
            this.txtbono.Name = "txtbono";
            this.txtbono.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtbono.Size = new System.Drawing.Size(107, 20);
            this.txtbono.TabIndex = 62;
            // 
            // labelControl15
            // 
            this.labelControl15.Location = new System.Drawing.Point(16, 23);
            this.labelControl15.Name = "labelControl15";
            this.labelControl15.Size = new System.Drawing.Size(49, 13);
            this.labelControl15.TabIndex = 61;
            this.labelControl15.Text = "Folio bono";
            // 
            // dgvdirecciones
            // 
            this.dgvdirecciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvdirecciones.Location = new System.Drawing.Point(977, 213);
            this.dgvdirecciones.Name = "dgvdirecciones";
            this.dgvdirecciones.Size = new System.Drawing.Size(42, 18);
            this.dgvdirecciones.TabIndex = 39;
            this.dgvdirecciones.Visible = false;
            // 
            // CanjearVale
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1028, 749);
            this.Controls.Add(this.dgvdirecciones);
            this.Controls.Add(this.groupControl5);
            this.Controls.Add(this.groupControl4);
            this.Controls.Add(this.btnsaldos);
            this.Controls.Add(this.groupControl3);
            this.Controls.Add(this.tabPeriodosPagos);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.groupControl2);
            this.Controls.Add(this.groupControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CanjearVale";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nuevo Pagaré";
            this.Load += new System.EventHandler(this.Pagares_Load);
            ((System.ComponentModel.ISupportInitialize)(this.memoDatosCliente.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkeClientes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wClientesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.groupControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTrasera.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrontal.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFotografia.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            this.groupControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtclientevirtual.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtbonoenable.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoComentario.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFirma.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkeMontoVale.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipovalesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSaldoFinal.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInteresMensual.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtInteresQuincenal.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkeTipoPrestamo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tiposprestamoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDistribuidor.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNumVale.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaPagare.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaPagare.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabPeriodosPagos)).EndInit();
            this.tabPeriodosPagos.ResumeLayout(false);
            this.tabPeriodosPago.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcPeriods)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPeriods)).EndInit();
            this.tabHistorialPagares.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcHistorialPagares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvHistorialPagares)).EndInit();
            this.tabNavigationPage1.ResumeLayout(false);
            this.tabNavigationPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl3)).EndInit();
            this.groupControl3.ResumeLayout(false);
            this.groupControl3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtnumpagare.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl4)).EndInit();
            this.groupControl4.ResumeLayout(false);
            this.groupControl4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtcancelar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl5)).EndInit();
            this.groupControl5.ResumeLayout(false);
            this.groupControl5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtbono.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdirecciones)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.MemoEdit memoDatosCliente;
        private DevExpress.XtraEditors.LookUpEdit lkeClientes;
        private dsDatos dsDatos;
        private System.Windows.Forms.BindingSource wClientesBindingSource;
        private dsDatosTableAdapters.w_ClientesTableAdapter w_ClientesTableAdapter;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private DevExpress.XtraEditors.TextEdit txtNumVale;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit txtDistribuidor;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LookUpEdit lkeTipoPrestamo;
        private System.Windows.Forms.BindingSource tiposprestamoBindingSource;
        private dsDatosTableAdapters.tiposprestamoTableAdapter tiposprestamoTableAdapter;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.TextEdit txtSaldoFinal;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.TextEdit txtInteresMensual;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.TextEdit txtInteresQuincenal;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LookUpEdit lkeMontoVale;
        private System.Windows.Forms.BindingSource tipovalesBindingSource;
        private dsDatosTableAdapters.tipovalesTableAdapter tipovalesTableAdapter;
        private DevExpress.XtraEditors.PictureEdit picTrasera;
        private DevExpress.XtraEditors.PictureEdit picFrontal;
        private DevExpress.XtraEditors.PictureEdit picFotografia;
        private DevExpress.XtraEditors.PictureEdit picFirma;
        private DevExpress.XtraEditors.LabelControl labelControl10;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.LabelControl labelControl12;
        private DevExpress.XtraEditors.MemoEdit memoComentario;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private DevExpress.XtraBars.Navigation.TabPane tabPeriodosPagos;
        private DevExpress.XtraBars.Navigation.TabNavigationPage tabPeriodosPago;
        private DevExpress.XtraBars.Navigation.TabNavigationPage tabHistorialPagares;
        private DevExpress.XtraGrid.GridControl gcPeriods;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPeriods;
        private DevExpress.XtraGrid.GridControl gcHistorialPagares;
        private DevExpress.XtraGrid.Views.Grid.GridView gvHistorialPagares;
        private DevExpress.XtraGrid.Columns.GridColumn gcNumPago;
        private DevExpress.XtraGrid.Columns.GridColumn gcFechaPago;
        private DevExpress.XtraGrid.Columns.GridColumn gcCantidadPagar;
        private DevExpress.XtraGrid.Columns.GridColumn gcSaldo;
        private DevExpress.XtraGrid.Columns.GridColumn gcolIdPagare;
        private DevExpress.XtraGrid.Columns.GridColumn gcolNumPagare;
        private DevExpress.XtraGrid.Columns.GridColumn gcolIdSucursal;
        private DevExpress.XtraGrid.Columns.GridColumn gcolDescSucursal;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPlazo;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPrestamo;
        private DevExpress.XtraGrid.Columns.GridColumn gcolTotal;
        private DevExpress.XtraGrid.Columns.GridColumn gcolStatus;
        private DevExpress.XtraGrid.Columns.GridColumn gcolFecha;
        private DevExpress.XtraGrid.Columns.GridColumn gcolVencimiento;
        private DevExpress.XtraGrid.Columns.GridColumn gcolNumDistribuidor;
        private DevExpress.XtraGrid.Columns.GridColumn gcolDistribuidor;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private DevExpress.XtraEditors.SimpleButton btnBuscar;
        private DevExpress.XtraEditors.LabelControl labelControl11;
        private DevExpress.XtraEditors.DateEdit dateFechaPagare;
        private DevExpress.XtraEditors.GroupControl groupControl3;
        private DevExpress.XtraEditors.LabelControl labelControl13;
        private DevExpress.XtraEditors.SimpleButton btnReimprimirRecibos;
        public DevExpress.XtraEditors.TextEdit txtnumpagare;
        private DevExpress.XtraEditors.SimpleButton btnsaldos;
        private DevExpress.XtraEditors.SimpleButton btncanpagare;
        private DevExpress.XtraEditors.GroupControl groupControl4;
        private DevExpress.XtraEditors.LabelControl labelControl14;
        public DevExpress.XtraEditors.TextEdit txtcancelar;
        private DevExpress.XtraBars.Navigation.TabNavigationPage tabNavigationPage1;
        private System.Windows.Forms.TextBox txtalerta;
        private DevExpress.XtraEditors.SimpleButton btnagregarbono;
        private DevExpress.XtraEditors.GroupControl groupControl5;
        private DevExpress.XtraEditors.LabelControl labelControl15;
        public DevExpress.XtraEditors.TextEdit txtbono;
        private DevExpress.XtraEditors.TextEdit txtbonoenable;
        private DevExpress.XtraEditors.LabelControl labelControl16;
        private System.Windows.Forms.DataGridView dgvdirecciones;
        private System.Windows.Forms.CheckBox chkdigital;
        private System.Windows.Forms.Label lblavisoo;
        private DevExpress.XtraEditors.TextEdit txtclientevirtual;
        private DevExpress.XtraEditors.LabelControl labelControl17;
        private System.Windows.Forms.CheckBox chkcancelarvirtual;
        private System.Windows.Forms.CheckBox chkreimpvirtual;
    }
}