namespace ValesOro
{
    partial class EstadoCuentaDistribuidora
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
            DevExpress.XtraGrid.GridFormatRule gridFormatRule1 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleExpression formatConditionRuleExpression1 = new DevExpress.XtraEditors.FormatConditionRuleExpression();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EstadoCuentaDistribuidora));
            this.gcolTipo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcPrestamosClientes = new DevExpress.XtraGrid.GridControl();
            this.gvPrestamosClientes = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcolSucursal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolCliente = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolFechaPago = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPagare = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolVale = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolQuincenas = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolNumPagos = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolMontoVale = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolAdeudo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPagoMinimo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.dateFechaCorte = new DevExpress.XtraEditors.DateEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.lueDistribuidora = new DevExpress.XtraEditors.LookUpEdit();
            this.vlistadistribuidoresBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsDatos = new ValesOro.dsDatos();
            this.v_listadistribuidoresTableAdapter = new ValesOro.dsDatosTableAdapters.v_listadistribuidoresTableAdapter();
            this.btnBuscar = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.lblLimiteCredito = new DevExpress.XtraEditors.LabelControl();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.lblCreditoDisponible = new DevExpress.XtraEditors.LabelControl();
            this.gcPrestamosPersonales = new DevExpress.XtraGrid.GridControl();
            this.gvPrestamosPersonales = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcolSucursalPP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolClientePP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolFechaPagoPP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPagarePP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolValePP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolQuincenasPP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolNumPagosPP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolMontoValePP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolAdeudoPP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPagoMinimoPP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolTipoPP = new DevExpress.XtraGrid.Columns.GridColumn();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.ribbonPage2 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.gcPagos = new DevExpress.XtraGrid.GridControl();
            this.gvPagos = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcolDias = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPorcentaje = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolTotalComision = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPago = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPagoPersonal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolPagoTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnImprimir = new DevExpress.XtraEditors.SimpleButton();
            this.btnImprimirEdoCta = new DevExpress.XtraEditors.SimpleButton();
            this.btnRecibosIndividuales = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.gcPrestamosClientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPrestamosClientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueDistribuidora.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vlistadistribuidoresBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPrestamosPersonales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPrestamosPersonales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPagos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPagos)).BeginInit();
            this.SuspendLayout();
            // 
            // gcolTipo
            // 
            this.gcolTipo.AppearanceCell.Options.UseTextOptions = true;
            this.gcolTipo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTipo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolTipo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTipo.Caption = "TIPO";
            this.gcolTipo.FieldName = "tipo";
            this.gcolTipo.Name = "gcolTipo";
            this.gcolTipo.Visible = true;
            this.gcolTipo.VisibleIndex = 10;
            this.gcolTipo.Width = 86;
            // 
            // gcPrestamosClientes
            // 
            this.gcPrestamosClientes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gcPrestamosClientes.Location = new System.Drawing.Point(12, 56);
            this.gcPrestamosClientes.MainView = this.gvPrestamosClientes;
            this.gcPrestamosClientes.Name = "gcPrestamosClientes";
            this.gcPrestamosClientes.Size = new System.Drawing.Size(1004, 310);
            this.gcPrestamosClientes.TabIndex = 0;
            this.gcPrestamosClientes.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvPrestamosClientes});
            // 
            // gvPrestamosClientes
            // 
            this.gvPrestamosClientes.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcolSucursal,
            this.gcolCliente,
            this.gcolFechaPago,
            this.gcolPagare,
            this.gcolVale,
            this.gcolQuincenas,
            this.gcolNumPagos,
            this.gcolMontoVale,
            this.gcolAdeudo,
            this.gcolPagoMinimo,
            this.gcolTipo});
            gridFormatRule1.ApplyToRow = true;
            gridFormatRule1.Column = this.gcolTipo;
            gridFormatRule1.ColumnApplyTo = this.gcolTipo;
            gridFormatRule1.Name = "Format0";
            formatConditionRuleExpression1.Expression = "ToStr([tipo]) = \'MORA\'";
            formatConditionRuleExpression1.PredefinedName = "Red Fill";
            gridFormatRule1.Rule = formatConditionRuleExpression1;
            this.gvPrestamosClientes.FormatRules.Add(gridFormatRule1);
            this.gvPrestamosClientes.GridControl = this.gcPrestamosClientes;
            this.gvPrestamosClientes.Name = "gvPrestamosClientes";
            this.gvPrestamosClientes.OptionsBehavior.Editable = false;
            this.gvPrestamosClientes.OptionsView.ShowFooter = true;
            this.gvPrestamosClientes.OptionsView.ShowGroupPanel = false;
            // 
            // gcolSucursal
            // 
            this.gcolSucursal.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolSucursal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolSucursal.Caption = "SUCURSAL";
            this.gcolSucursal.FieldName = "sucursal";
            this.gcolSucursal.Name = "gcolSucursal";
            this.gcolSucursal.Visible = true;
            this.gcolSucursal.VisibleIndex = 0;
            this.gcolSucursal.Width = 150;
            // 
            // gcolCliente
            // 
            this.gcolCliente.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolCliente.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolCliente.Caption = "CLIENTE";
            this.gcolCliente.FieldName = "nombrecliente";
            this.gcolCliente.Name = "gcolCliente";
            this.gcolCliente.Visible = true;
            this.gcolCliente.VisibleIndex = 1;
            this.gcolCliente.Width = 226;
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
            this.gcolFechaPago.Visible = true;
            this.gcolFechaPago.VisibleIndex = 2;
            this.gcolFechaPago.Width = 80;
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
            this.gcolPagare.Visible = true;
            this.gcolPagare.VisibleIndex = 3;
            this.gcolPagare.Width = 68;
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
            this.gcolVale.Visible = true;
            this.gcolVale.VisibleIndex = 4;
            this.gcolVale.Width = 68;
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
            this.gcolQuincenas.Visible = true;
            this.gcolQuincenas.VisibleIndex = 5;
            this.gcolQuincenas.Width = 80;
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
            this.gcolNumPagos.Visible = true;
            this.gcolNumPagos.VisibleIndex = 6;
            this.gcolNumPagos.Width = 80;
            // 
            // gcolMontoVale
            // 
            this.gcolMontoVale.AppearanceCell.Options.UseTextOptions = true;
            this.gcolMontoVale.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolMontoVale.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolMontoVale.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolMontoVale.Caption = "MONTO VALE";
            this.gcolMontoVale.DisplayFormat.FormatString = "c";
            this.gcolMontoVale.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolMontoVale.FieldName = "prestamo";
            this.gcolMontoVale.Name = "gcolMontoVale";
            this.gcolMontoVale.Visible = true;
            this.gcolMontoVale.VisibleIndex = 7;
            this.gcolMontoVale.Width = 68;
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
            this.gcolAdeudo.Visible = true;
            this.gcolAdeudo.VisibleIndex = 8;
            this.gcolAdeudo.Width = 68;
            // 
            // gcolPagoMinimo
            // 
            this.gcolPagoMinimo.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPagoMinimo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagoMinimo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPagoMinimo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagoMinimo.Caption = "PAGO MINIMO";
            this.gcolPagoMinimo.DisplayFormat.FormatString = "c";
            this.gcolPagoMinimo.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolPagoMinimo.FieldName = "pagominimo";
            this.gcolPagoMinimo.Name = "gcolPagoMinimo";
            this.gcolPagoMinimo.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "pagominimo", "TOTAL: {0:c}")});
            this.gcolPagoMinimo.Visible = true;
            this.gcolPagoMinimo.VisibleIndex = 9;
            this.gcolPagoMinimo.Width = 114;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(12, 23);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(78, 13);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "Fecha de Corte:";
            // 
            // dateFechaCorte
            // 
            this.dateFechaCorte.EditValue = null;
            this.dateFechaCorte.Location = new System.Drawing.Point(96, 20);
            this.dateFechaCorte.Name = "dateFechaCorte";
            this.dateFechaCorte.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFechaCorte.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFechaCorte.Size = new System.Drawing.Size(127, 20);
            this.dateFechaCorte.TabIndex = 2;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(229, 23);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(64, 13);
            this.labelControl2.TabIndex = 3;
            this.labelControl2.Text = "Distribuidora:";
            // 
            // lueDistribuidora
            // 
            this.lueDistribuidora.Location = new System.Drawing.Point(299, 20);
            this.lueDistribuidora.Name = "lueDistribuidora";
            this.lueDistribuidora.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueDistribuidora.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("idcliente", "idcliente", 62, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("numdistribuidor", "numdistribuidor", 30, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("nombre", "nombre", 100, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lueDistribuidora.Properties.DataSource = this.vlistadistribuidoresBindingSource;
            this.lueDistribuidora.Properties.DisplayMember = "nombre";
            this.lueDistribuidora.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.lueDistribuidora.Properties.ValueMember = "numdistribuidor";
            this.lueDistribuidora.Size = new System.Drawing.Size(279, 20);
            this.lueDistribuidora.TabIndex = 4;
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
            // v_listadistribuidoresTableAdapter
            // 
            this.v_listadistribuidoresTableAdapter.ClearBeforeFill = true;
            // 
            // btnBuscar
            // 
            this.btnBuscar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscar.ImageOptions.Image")));
            this.btnBuscar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnBuscar.Location = new System.Drawing.Point(584, 5);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(71, 35);
            this.btnBuscar.TabIndex = 37;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // labelControl3
            // 
            this.labelControl3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(787, 5);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(99, 13);
            this.labelControl3.TabIndex = 38;
            this.labelControl3.Text = "Límite de Crédito:";
            // 
            // lblLimiteCredito
            // 
            this.lblLimiteCredito.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLimiteCredito.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLimiteCredito.Appearance.Options.UseFont = true;
            this.lblLimiteCredito.Appearance.Options.UseTextOptions = true;
            this.lblLimiteCredito.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblLimiteCredito.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblLimiteCredito.Location = new System.Drawing.Point(892, 5);
            this.lblLimiteCredito.Name = "lblLimiteCredito";
            this.lblLimiteCredito.Size = new System.Drawing.Size(124, 13);
            this.lblLimiteCredito.TabIndex = 39;
            this.lblLimiteCredito.Text = "{LimiteCredito}";
            // 
            // labelControl6
            // 
            this.labelControl6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(782, 27);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(104, 13);
            this.labelControl6.TabIndex = 40;
            this.labelControl6.Text = "Crédito disponible:";
            // 
            // lblCreditoDisponible
            // 
            this.lblCreditoDisponible.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCreditoDisponible.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreditoDisponible.Appearance.Options.UseFont = true;
            this.lblCreditoDisponible.Appearance.Options.UseTextOptions = true;
            this.lblCreditoDisponible.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblCreditoDisponible.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblCreditoDisponible.Location = new System.Drawing.Point(892, 27);
            this.lblCreditoDisponible.Name = "lblCreditoDisponible";
            this.lblCreditoDisponible.Size = new System.Drawing.Size(124, 13);
            this.lblCreditoDisponible.TabIndex = 41;
            this.lblCreditoDisponible.Text = "{CreditoDisponible}";
            // 
            // gcPrestamosPersonales
            // 
            this.gcPrestamosPersonales.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gcPrestamosPersonales.Location = new System.Drawing.Point(12, 391);
            this.gcPrestamosPersonales.MainView = this.gvPrestamosPersonales;
            this.gcPrestamosPersonales.Name = "gcPrestamosPersonales";
            this.gcPrestamosPersonales.Size = new System.Drawing.Size(1004, 113);
            this.gcPrestamosPersonales.TabIndex = 42;
            this.gcPrestamosPersonales.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvPrestamosPersonales});
            // 
            // gvPrestamosPersonales
            // 
            this.gvPrestamosPersonales.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcolSucursalPP,
            this.gcolClientePP,
            this.gcolFechaPagoPP,
            this.gcolPagarePP,
            this.gcolValePP,
            this.gcolQuincenasPP,
            this.gcolNumPagosPP,
            this.gcolMontoValePP,
            this.gcolAdeudoPP,
            this.gcolPagoMinimoPP,
            this.gcolTipoPP});
            this.gvPrestamosPersonales.GridControl = this.gcPrestamosPersonales;
            this.gvPrestamosPersonales.Name = "gvPrestamosPersonales";
            this.gvPrestamosPersonales.OptionsBehavior.Editable = false;
            this.gvPrestamosPersonales.OptionsView.ShowFooter = true;
            this.gvPrestamosPersonales.OptionsView.ShowGroupPanel = false;
            // 
            // gcolSucursalPP
            // 
            this.gcolSucursalPP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolSucursalPP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolSucursalPP.Caption = "SUCURSAL";
            this.gcolSucursalPP.FieldName = "sucursal";
            this.gcolSucursalPP.Name = "gcolSucursalPP";
            this.gcolSucursalPP.Visible = true;
            this.gcolSucursalPP.VisibleIndex = 0;
            this.gcolSucursalPP.Width = 150;
            // 
            // gcolClientePP
            // 
            this.gcolClientePP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolClientePP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolClientePP.Caption = "CLIENTE";
            this.gcolClientePP.FieldName = "nombrecliente";
            this.gcolClientePP.Name = "gcolClientePP";
            this.gcolClientePP.Visible = true;
            this.gcolClientePP.VisibleIndex = 1;
            this.gcolClientePP.Width = 228;
            // 
            // gcolFechaPagoPP
            // 
            this.gcolFechaPagoPP.AppearanceCell.Options.UseTextOptions = true;
            this.gcolFechaPagoPP.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolFechaPagoPP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolFechaPagoPP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolFechaPagoPP.Caption = "FECHA PAGO";
            this.gcolFechaPagoPP.FieldName = "fechapago";
            this.gcolFechaPagoPP.Name = "gcolFechaPagoPP";
            this.gcolFechaPagoPP.Visible = true;
            this.gcolFechaPagoPP.VisibleIndex = 2;
            this.gcolFechaPagoPP.Width = 72;
            // 
            // gcolPagarePP
            // 
            this.gcolPagarePP.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPagarePP.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagarePP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPagarePP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagarePP.Caption = "PAGARÉ";
            this.gcolPagarePP.FieldName = "pagare";
            this.gcolPagarePP.Name = "gcolPagarePP";
            this.gcolPagarePP.Visible = true;
            this.gcolPagarePP.VisibleIndex = 3;
            this.gcolPagarePP.Width = 72;
            // 
            // gcolValePP
            // 
            this.gcolValePP.AppearanceCell.Options.UseTextOptions = true;
            this.gcolValePP.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolValePP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolValePP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolValePP.Caption = "VALE";
            this.gcolValePP.FieldName = "vale";
            this.gcolValePP.Name = "gcolValePP";
            this.gcolValePP.Visible = true;
            this.gcolValePP.VisibleIndex = 4;
            this.gcolValePP.Width = 72;
            // 
            // gcolQuincenasPP
            // 
            this.gcolQuincenasPP.AppearanceCell.Options.UseTextOptions = true;
            this.gcolQuincenasPP.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolQuincenasPP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolQuincenasPP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolQuincenasPP.Caption = "QUINCENAS";
            this.gcolQuincenasPP.FieldName = "numquincenas";
            this.gcolQuincenasPP.Name = "gcolQuincenasPP";
            this.gcolQuincenasPP.Visible = true;
            this.gcolQuincenasPP.VisibleIndex = 5;
            this.gcolQuincenasPP.Width = 83;
            // 
            // gcolNumPagosPP
            // 
            this.gcolNumPagosPP.AppearanceCell.Options.UseTextOptions = true;
            this.gcolNumPagosPP.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolNumPagosPP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolNumPagosPP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolNumPagosPP.Caption = "NUM. PAGO";
            this.gcolNumPagosPP.FieldName = "numpago";
            this.gcolNumPagosPP.Name = "gcolNumPagosPP";
            this.gcolNumPagosPP.Visible = true;
            this.gcolNumPagosPP.VisibleIndex = 6;
            this.gcolNumPagosPP.Width = 83;
            // 
            // gcolMontoValePP
            // 
            this.gcolMontoValePP.AppearanceCell.Options.UseTextOptions = true;
            this.gcolMontoValePP.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolMontoValePP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolMontoValePP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolMontoValePP.Caption = "MONTO VALE";
            this.gcolMontoValePP.DisplayFormat.FormatString = "c";
            this.gcolMontoValePP.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolMontoValePP.FieldName = "prestamo";
            this.gcolMontoValePP.Name = "gcolMontoValePP";
            this.gcolMontoValePP.Visible = true;
            this.gcolMontoValePP.VisibleIndex = 7;
            this.gcolMontoValePP.Width = 72;
            // 
            // gcolAdeudoPP
            // 
            this.gcolAdeudoPP.AppearanceCell.Options.UseTextOptions = true;
            this.gcolAdeudoPP.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolAdeudoPP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolAdeudoPP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolAdeudoPP.Caption = "ADEUDO";
            this.gcolAdeudoPP.DisplayFormat.FormatString = "c";
            this.gcolAdeudoPP.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolAdeudoPP.FieldName = "saldo";
            this.gcolAdeudoPP.Name = "gcolAdeudoPP";
            this.gcolAdeudoPP.Visible = true;
            this.gcolAdeudoPP.VisibleIndex = 8;
            this.gcolAdeudoPP.Width = 72;
            // 
            // gcolPagoMinimoPP
            // 
            this.gcolPagoMinimoPP.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPagoMinimoPP.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagoMinimoPP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPagoMinimoPP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagoMinimoPP.Caption = "PAGO MÍNIMO";
            this.gcolPagoMinimoPP.DisplayFormat.FormatString = "c";
            this.gcolPagoMinimoPP.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolPagoMinimoPP.FieldName = "pagominimo";
            this.gcolPagoMinimoPP.Name = "gcolPagoMinimoPP";
            this.gcolPagoMinimoPP.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "pagominimo", "TOTAL: {0:c}")});
            this.gcolPagoMinimoPP.Visible = true;
            this.gcolPagoMinimoPP.VisibleIndex = 9;
            this.gcolPagoMinimoPP.Width = 114;
            // 
            // gcolTipoPP
            // 
            this.gcolTipoPP.AppearanceCell.Options.UseTextOptions = true;
            this.gcolTipoPP.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTipoPP.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolTipoPP.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTipoPP.Caption = "TIPO";
            this.gcolTipoPP.FieldName = "tipo";
            this.gcolTipoPP.Name = "gcolTipoPP";
            this.gcolTipoPP.Visible = true;
            this.gcolTipoPP.VisibleIndex = 10;
            this.gcolTipoPP.Width = 70;
            // 
            // labelControl7
            // 
            this.labelControl7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Location = new System.Drawing.Point(12, 372);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(129, 13);
            this.labelControl7.TabIndex = 43;
            this.labelControl7.Text = "Préstamos personales:";
            // 
            // ribbonPage2
            // 
            this.ribbonPage2.Name = "ribbonPage2";
            this.ribbonPage2.Text = "ribbonPage2";
            // 
            // labelControl4
            // 
            this.labelControl4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(12, 510);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(93, 13);
            this.labelControl4.TabIndex = 44;
            this.labelControl4.Text = "Formas de pago:";
            // 
            // gcPagos
            // 
            this.gcPagos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.gcPagos.Location = new System.Drawing.Point(12, 529);
            this.gcPagos.MainView = this.gvPagos;
            this.gcPagos.Name = "gcPagos";
            this.gcPagos.Size = new System.Drawing.Size(643, 129);
            this.gcPagos.TabIndex = 45;
            this.gcPagos.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvPagos});
            // 
            // gvPagos
            // 
            this.gvPagos.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcolDias,
            this.gcolPorcentaje,
            this.gcolTotalComision,
            this.gcolPago,
            this.gcolPagoPersonal,
            this.gcolPagoTotal});
            this.gvPagos.GridControl = this.gcPagos;
            this.gvPagos.Name = "gvPagos";
            this.gvPagos.OptionsView.ShowGroupPanel = false;
            // 
            // gcolDias
            // 
            this.gcolDias.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolDias.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolDias.Caption = "DIAS";
            this.gcolDias.FieldName = "DIAS";
            this.gcolDias.Name = "gcolDias";
            this.gcolDias.Visible = true;
            this.gcolDias.VisibleIndex = 0;
            this.gcolDias.Width = 217;
            // 
            // gcolPorcentaje
            // 
            this.gcolPorcentaje.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPorcentaje.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPorcentaje.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPorcentaje.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPorcentaje.Caption = "%";
            this.gcolPorcentaje.FieldName = "PORCENTAJE";
            this.gcolPorcentaje.Name = "gcolPorcentaje";
            this.gcolPorcentaje.Visible = true;
            this.gcolPorcentaje.VisibleIndex = 1;
            this.gcolPorcentaje.Width = 59;
            // 
            // gcolTotalComision
            // 
            this.gcolTotalComision.AppearanceCell.Options.UseTextOptions = true;
            this.gcolTotalComision.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTotalComision.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolTotalComision.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTotalComision.Caption = "DESC/MORA";
            this.gcolTotalComision.DisplayFormat.FormatString = "c2";
            this.gcolTotalComision.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolTotalComision.FieldName = "COMISION";
            this.gcolTotalComision.Name = "gcolTotalComision";
            this.gcolTotalComision.Visible = true;
            this.gcolTotalComision.VisibleIndex = 2;
            // 
            // gcolPago
            // 
            this.gcolPago.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPago.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPago.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPago.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPago.Caption = "PAGO CLIENTES";
            this.gcolPago.FieldName = "PAGO_CLIENTES";
            this.gcolPago.Name = "gcolPago";
            this.gcolPago.Visible = true;
            this.gcolPago.VisibleIndex = 3;
            this.gcolPago.Width = 90;
            // 
            // gcolPagoPersonal
            // 
            this.gcolPagoPersonal.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Italic);
            this.gcolPagoPersonal.AppearanceCell.Options.UseFont = true;
            this.gcolPagoPersonal.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPagoPersonal.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagoPersonal.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPagoPersonal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagoPersonal.Caption = "PAGO PERSONAL";
            this.gcolPagoPersonal.FieldName = "PAGO_PERSONAL";
            this.gcolPagoPersonal.Name = "gcolPagoPersonal";
            this.gcolPagoPersonal.Visible = true;
            this.gcolPagoPersonal.VisibleIndex = 4;
            this.gcolPagoPersonal.Width = 90;
            // 
            // gcolPagoTotal
            // 
            this.gcolPagoTotal.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.gcolPagoTotal.AppearanceCell.Options.UseFont = true;
            this.gcolPagoTotal.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPagoTotal.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagoTotal.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPagoTotal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPagoTotal.Caption = "PAGO TOTAL";
            this.gcolPagoTotal.FieldName = "PAGO_TOTAL";
            this.gcolPagoTotal.Name = "gcolPagoTotal";
            this.gcolPagoTotal.Visible = true;
            this.gcolPagoTotal.VisibleIndex = 5;
            this.gcolPagoTotal.Width = 90;
            // 
            // btnImprimir
            // 
            this.btnImprimir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImprimir.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimir.ImageOptions.Image")));
            this.btnImprimir.Location = new System.Drawing.Point(818, 510);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(96, 48);
            this.btnImprimir.TabIndex = 46;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnImprimirEdoCta
            // 
            this.btnImprimirEdoCta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImprimirEdoCta.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimirEdoCta.ImageOptions.Image")));
            this.btnImprimirEdoCta.Location = new System.Drawing.Point(920, 610);
            this.btnImprimirEdoCta.Name = "btnImprimirEdoCta";
            this.btnImprimirEdoCta.Size = new System.Drawing.Size(96, 48);
            this.btnImprimirEdoCta.TabIndex = 47;
            this.btnImprimirEdoCta.Text = "Pagaré";
            this.btnImprimirEdoCta.Click += new System.EventHandler(this.btnImprimirEdoCta_Click);
            // 
            // btnRecibosIndividuales
            // 
            this.btnRecibosIndividuales.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRecibosIndividuales.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnRecibosIndividuales.ImageOptions.Image")));
            this.btnRecibosIndividuales.Location = new System.Drawing.Point(920, 510);
            this.btnRecibosIndividuales.Name = "btnRecibosIndividuales";
            this.btnRecibosIndividuales.Size = new System.Drawing.Size(96, 48);
            this.btnRecibosIndividuales.TabIndex = 48;
            this.btnRecibosIndividuales.Text = "Recibos";
            this.btnRecibosIndividuales.Click += new System.EventHandler(this.btnRecibosIndividuales_Click);
            // 
            // EstadoCuentaDistribuidora
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1028, 670);
            this.Controls.Add(this.btnRecibosIndividuales);
            this.Controls.Add(this.btnImprimirEdoCta);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.gcPagos);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl7);
            this.Controls.Add(this.gcPrestamosPersonales);
            this.Controls.Add(this.lblCreditoDisponible);
            this.Controls.Add(this.labelControl6);
            this.Controls.Add(this.lblLimiteCredito);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.lueDistribuidora);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.dateFechaCorte);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.gcPrestamosClientes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "EstadoCuentaDistribuidora";
            this.Text = "Estado de Cuenta de las Distribuidoras";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.EstadoCuentaDistribuidora_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gcPrestamosClientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPrestamosClientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueDistribuidora.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vlistadistribuidoresBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPrestamosPersonales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPrestamosPersonales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcPagos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPagos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gcPrestamosClientes;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPrestamosClientes;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.DateEdit dateFechaCorte;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LookUpEdit lueDistribuidora;
        private dsDatos dsDatos;
        private System.Windows.Forms.BindingSource vlistadistribuidoresBindingSource;
        private dsDatosTableAdapters.v_listadistribuidoresTableAdapter v_listadistribuidoresTableAdapter;
        private DevExpress.XtraEditors.SimpleButton btnBuscar;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl lblLimiteCredito;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl lblCreditoDisponible;
        private DevExpress.XtraGrid.GridControl gcPrestamosPersonales;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPrestamosPersonales;
        private DevExpress.XtraGrid.Columns.GridColumn gcolFechaPago;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPagare;
        private DevExpress.XtraGrid.Columns.GridColumn gcolVale;
        private DevExpress.XtraGrid.Columns.GridColumn gcolMontoVale;
        private DevExpress.XtraGrid.Columns.GridColumn gcolAdeudo;
        private DevExpress.XtraGrid.Columns.GridColumn gcolSucursal;
        private DevExpress.XtraGrid.Columns.GridColumn gcolCliente;
        private DevExpress.XtraGrid.Columns.GridColumn gcolQuincenas;
        private DevExpress.XtraGrid.Columns.GridColumn gcolNumPagos;
        private DevExpress.XtraGrid.Columns.GridColumn gcolTipo;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPagoMinimo;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraGrid.Columns.GridColumn gcolFechaPagoPP;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPagarePP;
        private DevExpress.XtraGrid.Columns.GridColumn gcolValePP;
        private DevExpress.XtraGrid.Columns.GridColumn gcolMontoValePP;
        private DevExpress.XtraGrid.Columns.GridColumn gcolAdeudoPP;
        private DevExpress.XtraGrid.Columns.GridColumn gcolSucursalPP;
        private DevExpress.XtraGrid.Columns.GridColumn gcolClientePP;
        private DevExpress.XtraGrid.Columns.GridColumn gcolQuincenasPP;
        private DevExpress.XtraGrid.Columns.GridColumn gcolNumPagosPP;
        private DevExpress.XtraGrid.Columns.GridColumn gcolTipoPP;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPagoMinimoPP;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage2;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraGrid.GridControl gcPagos;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPagos;
        private DevExpress.XtraGrid.Columns.GridColumn gcolDias;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPorcentaje;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPago;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPagoPersonal;
        private DevExpress.XtraGrid.Columns.GridColumn gcolPagoTotal;
        private DevExpress.XtraEditors.SimpleButton btnImprimir;
        private DevExpress.XtraEditors.SimpleButton btnImprimirEdoCta;
        private DevExpress.XtraEditors.SimpleButton btnRecibosIndividuales;
        private DevExpress.XtraGrid.Columns.GridColumn gcolTotalComision;
    }
}