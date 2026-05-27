namespace ValesOro
{
    partial class RecibosPagos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RecibosPagos));
            DevExpress.XtraGrid.GridFormatRule gridFormatRule1 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleExpression formatConditionRuleExpression1 = new DevExpress.XtraEditors.FormatConditionRuleExpression();
            this.gcolTipo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnCargarDatos = new DevExpress.XtraEditors.SimpleButton();
            this.lueDistribuidora = new DevExpress.XtraEditors.LookUpEdit();
            this.vlistadistribuidoresBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsDatos = new ValesOro.dsDatos();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.dateFechaCorte = new DevExpress.XtraEditors.DateEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.gcPrestamosClientes = new DevExpress.XtraGrid.GridControl();
            this.gvPrestamosClientes = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcolPagare = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolVale = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolSucursal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolMontoVale = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolCliente = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolQuincenas = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolNumPagos = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolFechaPago = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolDescMora = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolDias = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolAdeudo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPagoMinimo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolTotalAPagar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gpcMontos = new DevExpress.XtraEditors.GroupControl();
            this.dateFechaPago = new DevExpress.XtraEditors.DateEdit();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.btnImprimir = new DevExpress.XtraEditors.SimpleButton();
            this.lblDiferencia = new DevExpress.XtraEditors.LabelControl();
            this.spinFaltante = new DevExpress.XtraEditors.SpinEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.spinPagado = new DevExpress.XtraEditors.SpinEdit();
            this.v_listadistribuidoresTableAdapter = new ValesOro.dsDatosTableAdapters.v_listadistribuidoresTableAdapter();
            this.splashScreenManager1 = new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(global::ValesOro.WaitForm1), true, true);
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.txtNumRecibo = new DevExpress.XtraEditors.TextEdit();
            this.btnReimprimirRecibos = new DevExpress.XtraEditors.SimpleButton();
            this.identificacionesTableAdapter1 = new ValesOro.dsDatosTableAdapters.identificacionesTableAdapter();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbporcentaje = new System.Windows.Forms.RadioButton();
            this.rdbcantidad = new System.Windows.Forms.RadioButton();
            this.txtporcentaje = new System.Windows.Forms.TextBox();
            this.txtcantidad = new System.Windows.Forms.TextBox();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.groupControl3 = new DevExpress.XtraEditors.GroupControl();
            this.label1 = new System.Windows.Forms.Label();
            this.txtrecibo = new System.Windows.Forms.TextBox();
            this.simpleButton3 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.lueDistribuidora.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vlistadistribuidoresBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPrestamosClientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPrestamosClientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gpcMontos)).BeginInit();
            this.gpcMontos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaPago.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaPago.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinFaltante.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinPagado.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtNumRecibo.Properties)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl3)).BeginInit();
            this.groupControl3.SuspendLayout();
            this.SuspendLayout();
            // 
            // gcolTipo
            // 
            this.gcolTipo.AppearanceCell.Options.UseTextOptions = true;
            this.gcolTipo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTipo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolTipo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTipo.Caption = "DESC/MORA";
            this.gcolTipo.FieldName = "tipo";
            this.gcolTipo.Name = "gcolTipo";
            this.gcolTipo.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolTipo.Visible = true;
            this.gcolTipo.VisibleIndex = 9;
            this.gcolTipo.Width = 81;
            // 
            // btnCargarDatos
            // 
            this.btnCargarDatos.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnCargarDatos.ImageOptions.Image")));
            this.btnCargarDatos.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnCargarDatos.Location = new System.Drawing.Point(584, 19);
            this.btnCargarDatos.Name = "btnCargarDatos";
            this.btnCargarDatos.Size = new System.Drawing.Size(108, 35);
            this.btnCargarDatos.TabIndex = 43;
            this.btnCargarDatos.Text = "Cargar Datos";
            this.btnCargarDatos.Click += new System.EventHandler(this.btnCargarDatos_Click);
            // 
            // lueDistribuidora
            // 
            this.lueDistribuidora.Location = new System.Drawing.Point(299, 27);
            this.lueDistribuidora.Name = "lueDistribuidora";
            this.lueDistribuidora.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueDistribuidora.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("idcliente", "idcliente", 62, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("numdistribuidor", "numdistribuidor", 30, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("nombre", "nombre", 100, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lueDistribuidora.Properties.DataSource = this.vlistadistribuidoresBindingSource;
            this.lueDistribuidora.Properties.DisplayMember = "nombre";
            this.lueDistribuidora.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.lueDistribuidora.Properties.ValueMember = "numdistribuidor";
            this.lueDistribuidora.Size = new System.Drawing.Size(279, 20);
            this.lueDistribuidora.TabIndex = 42;
            this.lueDistribuidora.EditValueChanged += new System.EventHandler(this.lueDistribuidora_EditValueChanged);
            // 
            // vlistadistribuidoresBindingSource
            // 
            this.vlistadistribuidoresBindingSource.DataMember = "v_listadistribuidores";
            this.vlistadistribuidoresBindingSource.DataSource = this.dsDatos;
            // 
            // dsDatos
            // 
            this.dsDatos.DataSetName = "dsDatos";
            this.dsDatos.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(229, 30);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(64, 13);
            this.labelControl2.TabIndex = 41;
            this.labelControl2.Text = "Distribuidora:";
            // 
            // dateFechaCorte
            // 
            this.dateFechaCorte.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.dateFechaCorte.EditValue = null;
            this.dateFechaCorte.Location = new System.Drawing.Point(96, 27);
            this.dateFechaCorte.Name = "dateFechaCorte";
            this.dateFechaCorte.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFechaCorte.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFechaCorte.Size = new System.Drawing.Size(127, 20);
            this.dateFechaCorte.TabIndex = 40;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(12, 30);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(78, 13);
            this.labelControl1.TabIndex = 39;
            this.labelControl1.Text = "Fecha de Corte:";
            // 
            // gcPrestamosClientes
            // 
            this.gcPrestamosClientes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gcPrestamosClientes.Location = new System.Drawing.Point(12, 63);
            this.gcPrestamosClientes.MainView = this.gvPrestamosClientes;
            this.gcPrestamosClientes.Name = "gcPrestamosClientes";
            this.gcPrestamosClientes.Size = new System.Drawing.Size(1003, 317);
            this.gcPrestamosClientes.TabIndex = 38;
            this.gcPrestamosClientes.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvPrestamosClientes});
            this.gcPrestamosClientes.Click += new System.EventHandler(this.lueDistribuidora_EditValueChanged);
            // 
            // gvPrestamosClientes
            // 
            this.gvPrestamosClientes.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcolPagare,
            this.gcolVale,
            this.gcolSucursal,
            this.gcolMontoVale,
            this.gcolCliente,
            this.gcolQuincenas,
            this.gcolNumPagos,
            this.gcolFechaPago,
            this.gcolTipo,
            this.gcolDescMora,
            this.gcolDias,
            this.gcolAdeudo,
            this.gcolPagoMinimo,
            this.gcolTotalAPagar,
            this.gridColumn1});
            gridFormatRule1.ApplyToRow = true;
            gridFormatRule1.Column = this.gcolTipo;
            gridFormatRule1.ColumnApplyTo = this.gcolTipo;
            gridFormatRule1.Name = "Format0";
            formatConditionRuleExpression1.Expression = "ToStr([tipo]) Like \'%MORA%\'";
            formatConditionRuleExpression1.PredefinedName = "Red Fill";
            gridFormatRule1.Rule = formatConditionRuleExpression1;
            this.gvPrestamosClientes.FormatRules.Add(gridFormatRule1);
            this.gvPrestamosClientes.GridControl = this.gcPrestamosClientes;
            this.gvPrestamosClientes.Name = "gvPrestamosClientes";
            this.gvPrestamosClientes.OptionsBehavior.Editable = false;
            this.gvPrestamosClientes.OptionsBehavior.EditingMode = DevExpress.XtraGrid.Views.Grid.GridEditingMode.EditForm;
            this.gvPrestamosClientes.OptionsEditForm.PopupEditFormWidth = 400;
            this.gvPrestamosClientes.OptionsEditForm.ShowOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
            this.gvPrestamosClientes.OptionsSelection.MultiSelect = true;
            this.gvPrestamosClientes.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.gvPrestamosClientes.OptionsView.ShowFooter = true;
            this.gvPrestamosClientes.OptionsView.ShowGroupPanel = false;
            this.gvPrestamosClientes.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gvPrestamosClientes_RowCellClick);
            this.gvPrestamosClientes.EditFormShowing += new DevExpress.XtraGrid.Views.Grid.EditFormShowingEventHandler(this.GvPrestamosClientes_EditFormShowing);
            this.gvPrestamosClientes.CustomSummaryCalculate += new DevExpress.Data.CustomSummaryEventHandler(this.gvPrestamosClientes_CustomSummaryCalculate);
            this.gvPrestamosClientes.SelectionChanged += new DevExpress.Data.SelectionChangedEventHandler(this.gvPrestamosClientes_SelectionChanged);
            this.gvPrestamosClientes.MouseDown += new System.Windows.Forms.MouseEventHandler(this.gvPrestamosClientes_MouseDown);
            this.gvPrestamosClientes.DoubleClick += new System.EventHandler(this.gvPrestamosClientes_DoubleClick);
            // 
            // gcolPagare
            // 
            this.gcolPagare.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPagare.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagare.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPagare.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagare.Caption = "PAGARÉ";
            this.gcolPagare.FieldName = "pagare";
            this.gcolPagare.Name = "gcolPagare";
            this.gcolPagare.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolPagare.Visible = true;
            this.gcolPagare.VisibleIndex = 1;
            this.gcolPagare.Width = 64;
            // 
            // gcolVale
            // 
            this.gcolVale.AppearanceCell.Options.UseTextOptions = true;
            this.gcolVale.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolVale.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolVale.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolVale.Caption = "VALE";
            this.gcolVale.FieldName = "vale";
            this.gcolVale.Name = "gcolVale";
            this.gcolVale.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolVale.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Custom, "vale", "{0} VALES")});
            this.gcolVale.Visible = true;
            this.gcolVale.VisibleIndex = 2;
            this.gcolVale.Width = 64;
            // 
            // gcolSucursal
            // 
            this.gcolSucursal.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolSucursal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolSucursal.Caption = "SUCURSAL";
            this.gcolSucursal.FieldName = "sucursal";
            this.gcolSucursal.Name = "gcolSucursal";
            this.gcolSucursal.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolSucursal.Visible = true;
            this.gcolSucursal.VisibleIndex = 3;
            this.gcolSucursal.Width = 142;
            // 
            // gcolMontoVale
            // 
            this.gcolMontoVale.AppearanceCell.Options.UseTextOptions = true;
            this.gcolMontoVale.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolMontoVale.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolMontoVale.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolMontoVale.Caption = "MONTO VALE";
            this.gcolMontoVale.DisplayFormat.FormatString = "c2";
            this.gcolMontoVale.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolMontoVale.FieldName = "prestamo";
            this.gcolMontoVale.Name = "gcolMontoVale";
            this.gcolMontoVale.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolMontoVale.Visible = true;
            this.gcolMontoVale.VisibleIndex = 4;
            this.gcolMontoVale.Width = 64;
            // 
            // gcolCliente
            // 
            this.gcolCliente.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolCliente.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolCliente.Caption = "CLIENTE";
            this.gcolCliente.FieldName = "nombrecliente";
            this.gcolCliente.Name = "gcolCliente";
            this.gcolCliente.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolCliente.Visible = true;
            this.gcolCliente.VisibleIndex = 5;
            this.gcolCliente.Width = 214;
            // 
            // gcolQuincenas
            // 
            this.gcolQuincenas.AppearanceCell.Options.UseTextOptions = true;
            this.gcolQuincenas.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolQuincenas.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolQuincenas.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolQuincenas.Caption = "QUINCENAS";
            this.gcolQuincenas.FieldName = "numquincenas";
            this.gcolQuincenas.Name = "gcolQuincenas";
            this.gcolQuincenas.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolQuincenas.Visible = true;
            this.gcolQuincenas.VisibleIndex = 6;
            this.gcolQuincenas.Width = 76;
            // 
            // gcolNumPagos
            // 
            this.gcolNumPagos.AppearanceCell.Options.UseTextOptions = true;
            this.gcolNumPagos.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolNumPagos.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolNumPagos.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolNumPagos.Caption = "NUM. PAGO";
            this.gcolNumPagos.FieldName = "numpago";
            this.gcolNumPagos.Name = "gcolNumPagos";
            this.gcolNumPagos.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolNumPagos.Visible = true;
            this.gcolNumPagos.VisibleIndex = 7;
            this.gcolNumPagos.Width = 76;
            // 
            // gcolFechaPago
            // 
            this.gcolFechaPago.AppearanceCell.Options.UseTextOptions = true;
            this.gcolFechaPago.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolFechaPago.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolFechaPago.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolFechaPago.Caption = "FECHA PAGO";
            this.gcolFechaPago.FieldName = "fechapago";
            this.gcolFechaPago.Name = "gcolFechaPago";
            this.gcolFechaPago.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolFechaPago.Visible = true;
            this.gcolFechaPago.VisibleIndex = 8;
            this.gcolFechaPago.Width = 80;
            // 
            // gcolDescMora
            // 
            this.gcolDescMora.AppearanceCell.Options.UseTextOptions = true;
            this.gcolDescMora.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolDescMora.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolDescMora.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolDescMora.Caption = "$ D/M";
            this.gcolDescMora.DisplayFormat.FormatString = "c2";
            this.gcolDescMora.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolDescMora.FieldName = "totaldescmora";
            this.gcolDescMora.Name = "gcolDescMora";
            this.gcolDescMora.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolDescMora.Visible = true;
            this.gcolDescMora.VisibleIndex = 10;
            this.gcolDescMora.Width = 71;
            // 
            // gcolDias
            // 
            this.gcolDias.AppearanceCell.Options.UseTextOptions = true;
            this.gcolDias.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolDias.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolDias.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolDias.Caption = "DÍAS";
            this.gcolDias.FieldName = "dias";
            this.gcolDias.Name = "gcolDias";
            this.gcolDias.OptionsEditForm.Visible = DevExpress.Utils.DefaultBoolean.False;
            this.gcolDias.Visible = true;
            this.gcolDias.VisibleIndex = 11;
            this.gcolDias.Width = 71;
            // 
            // gcolAdeudo
            // 
            this.gcolAdeudo.AppearanceCell.Options.UseTextOptions = true;
            this.gcolAdeudo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolAdeudo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolAdeudo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolAdeudo.Caption = "ADEUDO";
            this.gcolAdeudo.DisplayFormat.FormatString = "c";
            this.gcolAdeudo.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolAdeudo.FieldName = "saldo";
            this.gcolAdeudo.Name = "gcolAdeudo";
            this.gcolAdeudo.Width = 68;
            // 
            // gcolPagoMinimo
            // 
            this.gcolPagoMinimo.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPagoMinimo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagoMinimo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPagoMinimo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagoMinimo.Caption = "PAGO MÍNIMO";
            this.gcolPagoMinimo.DisplayFormat.FormatString = "c";
            this.gcolPagoMinimo.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolPagoMinimo.FieldName = "pagominimo";
            this.gcolPagoMinimo.Name = "gcolPagoMinimo";
            this.gcolPagoMinimo.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "pagominimo", "TOTAL: {0:c}")});
            this.gcolPagoMinimo.Width = 114;
            // 
            // gcolTotalAPagar
            // 
            this.gcolTotalAPagar.AppearanceCell.Options.UseTextOptions = true;
            this.gcolTotalAPagar.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTotalAPagar.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolTotalAPagar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTotalAPagar.Caption = "TOTAL A PAGAR";
            this.gcolTotalAPagar.DisplayFormat.FormatString = "c2";
            this.gcolTotalAPagar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolTotalAPagar.FieldName = "totalpagar";
            this.gcolTotalAPagar.Name = "gcolTotalAPagar";
            this.gcolTotalAPagar.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Custom, "totalpagar", "TOTAL: {0:c2}")});
            this.gcolTotalAPagar.Visible = true;
            this.gcolTotalAPagar.VisibleIndex = 12;
            this.gcolTotalAPagar.Width = 114;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Name = "gridColumn1";
            // 
            // gpcMontos
            // 
            this.gpcMontos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gpcMontos.Controls.Add(this.dateFechaPago);
            this.gpcMontos.Controls.Add(this.btnGuardar);
            this.gpcMontos.Controls.Add(this.labelControl4);
            this.gpcMontos.Controls.Add(this.btnImprimir);
            this.gpcMontos.Controls.Add(this.lblDiferencia);
            this.gpcMontos.Controls.Add(this.spinFaltante);
            this.gpcMontos.Controls.Add(this.labelControl3);
            this.gpcMontos.Controls.Add(this.spinPagado);
            this.gpcMontos.Location = new System.Drawing.Point(689, 386);
            this.gpcMontos.Name = "gpcMontos";
            this.gpcMontos.Size = new System.Drawing.Size(326, 152);
            this.gpcMontos.TabIndex = 44;
            this.gpcMontos.Text = "Montos";
            // 
            // dateFechaPago
            // 
            this.dateFechaPago.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dateFechaPago.EditValue = null;
            this.dateFechaPago.Location = new System.Drawing.Point(5, 110);
            this.dateFechaPago.Name = "dateFechaPago";
            this.dateFechaPago.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFechaPago.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFechaPago.Size = new System.Drawing.Size(38, 20);
            this.dateFechaPago.TabIndex = 61;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(85, 94);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(115, 51);
            this.btnGuardar.TabIndex = 59;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // labelControl4
            // 
            this.labelControl4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.labelControl4.Location = new System.Drawing.Point(5, 94);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(75, 13);
            this.labelControl4.TabIndex = 60;
            this.labelControl4.Text = "Fecha de Pago:";
            // 
            // btnImprimir
            // 
            this.btnImprimir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImprimir.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnImprimir.Enabled = false;
            this.btnImprimir.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimir.ImageOptions.Image")));
            this.btnImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnImprimir.Location = new System.Drawing.Point(206, 94);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(115, 51);
            this.btnImprimir.TabIndex = 58;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // lblDiferencia
            // 
            this.lblDiferencia.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDiferencia.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblDiferencia.Appearance.Options.UseFont = true;
            this.lblDiferencia.Appearance.Options.UseTextOptions = true;
            this.lblDiferencia.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblDiferencia.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDiferencia.Location = new System.Drawing.Point(68, 58);
            this.lblDiferencia.Name = "lblDiferencia";
            this.lblDiferencia.Size = new System.Drawing.Size(147, 18);
            this.lblDiferencia.TabIndex = 3;
            this.lblDiferencia.Text = "FALTANTE EN PESOS:";
            // 
            // spinFaltante
            // 
            this.spinFaltante.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.spinFaltante.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinFaltante.Enabled = false;
            this.spinFaltante.Location = new System.Drawing.Point(221, 55);
            this.spinFaltante.Name = "spinFaltante";
            this.spinFaltante.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.spinFaltante.Properties.Appearance.Options.UseFont = true;
            this.spinFaltante.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinFaltante.Properties.DisplayFormat.FormatString = "c2";
            this.spinFaltante.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinFaltante.Properties.ReadOnly = true;
            this.spinFaltante.Size = new System.Drawing.Size(100, 24);
            this.spinFaltante.TabIndex = 2;
            this.spinFaltante.EditValueChanged += new System.EventHandler(this.spinFaltante_EditValueChanged);
            // 
            // labelControl3
            // 
            this.labelControl3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(92, 28);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(123, 18);
            this.labelControl3.TabIndex = 1;
            this.labelControl3.Text = "TOTAL EN PESOS:";
            // 
            // spinPagado
            // 
            this.spinPagado.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.spinPagado.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinPagado.Location = new System.Drawing.Point(221, 25);
            this.spinPagado.Name = "spinPagado";
            this.spinPagado.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.spinPagado.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11F);
            this.spinPagado.Properties.Appearance.Options.UseFont = true;
            this.spinPagado.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinPagado.Properties.DisplayFormat.FormatString = "c2";
            this.spinPagado.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spinPagado.Size = new System.Drawing.Size(100, 24);
            this.spinPagado.TabIndex = 0;
            this.spinPagado.EditValueChanged += new System.EventHandler(this.spinPagado_EditValueChanged);
            this.spinPagado.MouseUp += new System.Windows.Forms.MouseEventHandler(this.spinPagado_MouseUp);
            // 
            // v_listadistribuidoresTableAdapter
            // 
            this.v_listadistribuidoresTableAdapter.ClearBeforeFill = true;
            // 
            // splashScreenManager1
            // 
            this.splashScreenManager1.ClosingDelay = 500;
            // 
            // groupControl1
            // 
            this.groupControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl1.Controls.Add(this.labelControl5);
            this.groupControl1.Controls.Add(this.txtNumRecibo);
            this.groupControl1.Controls.Add(this.btnReimprimirRecibos);
            this.groupControl1.Location = new System.Drawing.Point(12, 386);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(94, 152);
            this.groupControl1.TabIndex = 45;
            this.groupControl1.Text = "Reimpresión de Recibos";
            // 
            // labelControl5
            // 
            this.labelControl5.Location = new System.Drawing.Point(16, 40);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(91, 13);
            this.labelControl5.TabIndex = 61;
            this.labelControl5.Text = "Número de Recibo:";
            // 
            // txtNumRecibo
            // 
            this.txtNumRecibo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNumRecibo.Location = new System.Drawing.Point(16, 59);
            this.txtNumRecibo.Name = "txtNumRecibo";
            this.txtNumRecibo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtNumRecibo.Size = new System.Drawing.Size(61, 20);
            this.txtNumRecibo.TabIndex = 46;
            // 
            // btnReimprimirRecibos
            // 
            this.btnReimprimirRecibos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReimprimirRecibos.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnReimprimirRecibos.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnReimprimirRecibos.ImageOptions.Image")));
            this.btnReimprimirRecibos.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnReimprimirRecibos.Location = new System.Drawing.Point(16, 94);
            this.btnReimprimirRecibos.Name = "btnReimprimirRecibos";
            this.btnReimprimirRecibos.Size = new System.Drawing.Size(61, 51);
            this.btnReimprimirRecibos.TabIndex = 58;
            this.btnReimprimirRecibos.Text = "Reimprimir recibos";
            this.btnReimprimirRecibos.Click += new System.EventHandler(this.btnReimprimirRecibos_Click);
            // 
            // identificacionesTableAdapter1
            // 
            this.identificacionesTableAdapter1.ClearBeforeFill = true;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(438, 496);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(201, 45);
            this.simpleButton1.TabIndex = 46;
            this.simpleButton1.Text = "Liquidar Prestamo";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.rdbporcentaje);
            this.groupBox1.Controls.Add(this.rdbcantidad);
            this.groupBox1.Controls.Add(this.txtporcentaje);
            this.groupBox1.Controls.Add(this.txtcantidad);
            this.groupBox1.Location = new System.Drawing.Point(5, 26);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(214, 81);
            this.groupBox1.TabIndex = 48;
            this.groupBox1.TabStop = false;
            // 
            // rdbporcentaje
            // 
            this.rdbporcentaje.AutoSize = true;
            this.rdbporcentaje.Location = new System.Drawing.Point(7, 45);
            this.rdbporcentaje.Name = "rdbporcentaje";
            this.rdbporcentaje.Size = new System.Drawing.Size(77, 17);
            this.rdbporcentaje.TabIndex = 18;
            this.rdbporcentaje.TabStop = true;
            this.rdbporcentaje.Text = "Porcentaje";
            this.rdbporcentaje.UseVisualStyleBackColor = true;
            this.rdbporcentaje.CheckedChanged += new System.EventHandler(this.Rdbporcentaje_CheckedChanged);
            // 
            // rdbcantidad
            // 
            this.rdbcantidad.AutoSize = true;
            this.rdbcantidad.Location = new System.Drawing.Point(7, 21);
            this.rdbcantidad.Name = "rdbcantidad";
            this.rdbcantidad.Size = new System.Drawing.Size(68, 17);
            this.rdbcantidad.TabIndex = 17;
            this.rdbcantidad.TabStop = true;
            this.rdbcantidad.Text = "Cantidad";
            this.rdbcantidad.UseVisualStyleBackColor = true;
            this.rdbcantidad.CheckedChanged += new System.EventHandler(this.Rdbcantidad_CheckedChanged);
            // 
            // txtporcentaje
            // 
            this.txtporcentaje.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtporcentaje.Enabled = false;
            this.txtporcentaje.Location = new System.Drawing.Point(93, 44);
            this.txtporcentaje.Name = "txtporcentaje";
            this.txtporcentaje.Size = new System.Drawing.Size(105, 21);
            this.txtporcentaje.TabIndex = 16;
            this.txtporcentaje.TextChanged += new System.EventHandler(this.Txtporcentaje_TextChanged);
            // 
            // txtcantidad
            // 
            this.txtcantidad.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtcantidad.Enabled = false;
            this.txtcantidad.Location = new System.Drawing.Point(93, 17);
            this.txtcantidad.Name = "txtcantidad";
            this.txtcantidad.Size = new System.Drawing.Size(105, 21);
            this.txtcantidad.TabIndex = 15;
            // 
            // simpleButton2
            // 
            this.simpleButton2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.Location = new System.Drawing.Point(5, 113);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(214, 37);
            this.simpleButton2.TabIndex = 47;
            this.simpleButton2.Text = "Descuento total a pagar";
            this.simpleButton2.Click += new System.EventHandler(this.SimpleButton2_Click);
            // 
            // groupControl2
            // 
            this.groupControl2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupControl2.Controls.Add(this.groupBox1);
            this.groupControl2.Controls.Add(this.simpleButton2);
            this.groupControl2.Location = new System.Drawing.Point(201, 386);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(231, 155);
            this.groupControl2.TabIndex = 62;
            this.groupControl2.Text = "Descuentos";
            // 
            // groupControl3
            // 
            this.groupControl3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupControl3.Controls.Add(this.label1);
            this.groupControl3.Controls.Add(this.txtrecibo);
            this.groupControl3.Controls.Add(this.simpleButton3);
            this.groupControl3.Location = new System.Drawing.Point(438, 386);
            this.groupControl3.Name = "groupControl3";
            this.groupControl3.Size = new System.Drawing.Size(201, 107);
            this.groupControl3.TabIndex = 63;
            this.groupControl3.Text = "Cncelar Recibo";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 66;
            this.label1.Text = "Num. Recibo";
            // 
            // txtrecibo
            // 
            this.txtrecibo.Location = new System.Drawing.Point(6, 40);
            this.txtrecibo.Name = "txtrecibo";
            this.txtrecibo.Size = new System.Drawing.Size(190, 21);
            this.txtrecibo.TabIndex = 65;
            // 
            // simpleButton3
            // 
            this.simpleButton3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.simpleButton3.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton3.ImageOptions.Image")));
            this.simpleButton3.Location = new System.Drawing.Point(5, 66);
            this.simpleButton3.Name = "simpleButton3";
            this.simpleButton3.Size = new System.Drawing.Size(191, 36);
            this.simpleButton3.TabIndex = 64;
            this.simpleButton3.Text = "Cancelar recibo";
            this.simpleButton3.Click += new System.EventHandler(this.SimpleButton3_Click);
            // 
            // RecibosPagos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1028, 550);
            this.Controls.Add(this.groupControl3);
            this.Controls.Add(this.groupControl2);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.groupControl1);
            this.Controls.Add(this.gpcMontos);
            this.Controls.Add(this.btnCargarDatos);
            this.Controls.Add(this.lueDistribuidora);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.dateFechaCorte);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.gcPrestamosClientes);
            this.Name = "RecibosPagos";
            this.Text = "RecibosPagos";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.RecibosPagos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lueDistribuidora.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vlistadistribuidoresBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPrestamosClientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPrestamosClientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gpcMontos)).EndInit();
            this.gpcMontos.ResumeLayout(false);
            this.gpcMontos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaPago.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaPago.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinFaltante.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinPagado.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.groupControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtNumRecibo.Properties)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl3)).EndInit();
            this.groupControl3.ResumeLayout(false);
            this.groupControl3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnCargarDatos;
        private DevExpress.XtraEditors.LookUpEdit lueDistribuidora;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.DateEdit dateFechaCorte;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPrestamosClientes;
        private DevExpress.XtraGrid.Columns.GridColumn gcolSucursal;
        private DevExpress.XtraGrid.Columns.GridColumn gcolCliente;
        private DevExpress.XtraGrid.Columns.GridColumn gcolFechaPago;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPagare;
        private DevExpress.XtraGrid.Columns.GridColumn gcolVale;
        private DevExpress.XtraGrid.Columns.GridColumn gcolQuincenas;
        private DevExpress.XtraGrid.Columns.GridColumn gcolNumPagos;
        private DevExpress.XtraGrid.Columns.GridColumn gcolMontoVale;
        private DevExpress.XtraGrid.Columns.GridColumn gcolAdeudo;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPagoMinimo;
        private DevExpress.XtraGrid.Columns.GridColumn gcolTipo;
        private DevExpress.XtraGrid.Columns.GridColumn gcolDias;
        private DevExpress.XtraEditors.GroupControl gpcMontos;
        private DevExpress.XtraEditors.LabelControl lblDiferencia;
        private DevExpress.XtraEditors.SpinEdit spinFaltante;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.SpinEdit spinPagado;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private DevExpress.XtraEditors.SimpleButton btnImprimir;
        private dsDatos dsDatos;
        private System.Windows.Forms.BindingSource vlistadistribuidoresBindingSource;
        private dsDatosTableAdapters.v_listadistribuidoresTableAdapter v_listadistribuidoresTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn gcolDescMora;
        private DevExpress.XtraGrid.Columns.GridColumn gcolTotalAPagar;
        private DevExpress.XtraSplashScreen.SplashScreenManager splashScreenManager1;
        private DevExpress.XtraEditors.DateEdit dateFechaPago;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.SimpleButton btnReimprimirRecibos;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.TextEdit txtNumRecibo;
        private dsDatosTableAdapters.identificacionesTableAdapter identificacionesTableAdapter1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        public DevExpress.XtraGrid.GridControl gcPrestamosClientes;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdbporcentaje;
        private System.Windows.Forms.RadioButton rdbcantidad;
        private System.Windows.Forms.TextBox txtporcentaje;
        private System.Windows.Forms.TextBox txtcantidad;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private DevExpress.XtraEditors.GroupControl groupControl3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtrecibo;
        private DevExpress.XtraEditors.SimpleButton simpleButton3;
    }
}