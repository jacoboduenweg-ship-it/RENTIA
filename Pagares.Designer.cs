namespace ValesOro
{
    partial class Pagares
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pagares));
            DevExpress.XtraGrid.GridFormatRule gridFormatRule1 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleExpression formatConditionRuleExpression1 = new DevExpress.XtraEditors.FormatConditionRuleExpression();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule2 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleValue formatConditionRuleValue1 = new DevExpress.XtraEditors.FormatConditionRuleValue();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule3 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleValue formatConditionRuleValue2 = new DevExpress.XtraEditors.FormatConditionRuleValue();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule4 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleValue formatConditionRuleValue3 = new DevExpress.XtraEditors.FormatConditionRuleValue();
            DevExpress.XtraGrid.GridFormatRule gridFormatRule5 = new DevExpress.XtraGrid.GridFormatRule();
            DevExpress.XtraEditors.FormatConditionRuleExpression formatConditionRuleExpression2 = new DevExpress.XtraEditors.FormatConditionRuleExpression();
            this.gcRecibo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcolStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnBuscar = new DevExpress.XtraEditors.SimpleButton();
            this.lkeClientes = new DevExpress.XtraEditors.LookUpEdit();
            this.wClientesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsDatos = new ValesOro.dsDatos();
            this.tabPeriodosPagos = new DevExpress.XtraBars.Navigation.TabPane();
            this.tabPeriodosPago = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this.gcPeriodosPago = new DevExpress.XtraGrid.GridControl();
            this.gvPeriods = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gcNumPago = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcFechaPago = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcCantidadPagar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcSaldo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcfecharecibo = new DevExpress.XtraGrid.Columns.GridColumn();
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
            this.tabDetallePagos = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this.gcDetallePagos = new DevExpress.XtraGrid.GridControl();
            this.gvDetallePagos = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn12 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.w_ClientesTableAdapter = new ValesOro.dsDatosTableAdapters.w_ClientesTableAdapter();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.lkeClientes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wClientesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabPeriodosPagos)).BeginInit();
            this.tabPeriodosPagos.SuspendLayout();
            this.tabPeriodosPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcPeriodosPago)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPeriods)).BeginInit();
            this.tabHistorialPagares.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcHistorialPagares)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvHistorialPagares)).BeginInit();
            this.tabDetallePagos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcDetallePagos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDetallePagos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // gcRecibo
            // 
            this.gcRecibo.AppearanceCell.Options.UseTextOptions = true;
            this.gcRecibo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcRecibo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcRecibo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcRecibo.Caption = "RECIBO";
            this.gcRecibo.FieldName = "recibo";
            this.gcRecibo.Name = "gcRecibo";
            this.gcRecibo.Visible = true;
            this.gcRecibo.VisibleIndex = 4;
            this.gcRecibo.Width = 234;
            // 
            // gcolStatus
            // 
            this.gcolStatus.AppearanceCell.Options.UseTextOptions = true;
            this.gcolStatus.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolStatus.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolStatus.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolStatus.Caption = "STATUS";
            this.gcolStatus.FieldName = "status";
            this.gcolStatus.Name = "gcolStatus";
            this.gcolStatus.OptionsColumn.AllowEdit = false;
            this.gcolStatus.OptionsColumn.ReadOnly = true;
            this.gcolStatus.Visible = true;
            this.gcolStatus.VisibleIndex = 5;
            this.gcolStatus.Width = 50;
            // 
            // btnBuscar
            // 
            this.btnBuscar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscar.ImageOptions.Image")));
            this.btnBuscar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnBuscar.Location = new System.Drawing.Point(349, 12);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(71, 35);
            this.btnBuscar.TabIndex = 40;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // lkeClientes
            // 
            this.lkeClientes.Location = new System.Drawing.Point(12, 27);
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
            this.lkeClientes.TabIndex = 39;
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
            // tabPeriodosPagos
            // 
            this.tabPeriodosPagos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabPeriodosPagos.Controls.Add(this.tabPeriodosPago);
            this.tabPeriodosPagos.Controls.Add(this.tabHistorialPagares);
            this.tabPeriodosPagos.Controls.Add(this.tabDetallePagos);
            this.tabPeriodosPagos.Location = new System.Drawing.Point(12, 53);
            this.tabPeriodosPagos.Name = "tabPeriodosPagos";
            this.tabPeriodosPagos.PageProperties.ShowMode = DevExpress.XtraBars.Navigation.ItemShowMode.ImageAndText;
            this.tabPeriodosPagos.Pages.AddRange(new DevExpress.XtraBars.Navigation.NavigationPageBase[] {
            this.tabHistorialPagares,
            this.tabPeriodosPago,
            this.tabDetallePagos});
            this.tabPeriodosPagos.RegularSize = new System.Drawing.Size(855, 271);
            this.tabPeriodosPagos.SelectedPage = this.tabHistorialPagares;
            this.tabPeriodosPagos.Size = new System.Drawing.Size(855, 271);
            this.tabPeriodosPagos.TabIndex = 41;
            this.tabPeriodosPagos.Text = "Periodos de Pago";
            // 
            // tabPeriodosPago
            // 
            this.tabPeriodosPago.Caption = "Periodos de Pago";
            this.tabPeriodosPago.Controls.Add(this.gcPeriodosPago);
            this.tabPeriodosPago.Name = "tabPeriodosPago";
            this.tabPeriodosPago.PageText = "";
            this.tabPeriodosPago.Size = new System.Drawing.Size(837, 226);
            // 
            // gcPeriodosPago
            // 
            this.gcPeriodosPago.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcPeriodosPago.Location = new System.Drawing.Point(0, 0);
            this.gcPeriodosPago.MainView = this.gvPeriods;
            this.gcPeriodosPago.Name = "gcPeriodosPago";
            this.gcPeriodosPago.Size = new System.Drawing.Size(837, 226);
            this.gcPeriodosPago.TabIndex = 0;
            this.gcPeriodosPago.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvPeriods});
            // 
            // gvPeriods
            // 
            this.gvPeriods.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gcNumPago,
            this.gcFechaPago,
            this.gcCantidadPagar,
            this.gcSaldo,
            this.gcRecibo,
            this.gcfecharecibo});
            gridFormatRule1.ApplyToRow = true;
            gridFormatRule1.Column = this.gcRecibo;
            gridFormatRule1.Name = "Format0";
            formatConditionRuleExpression1.Expression = "ToStr([recibo]) = \'-\'";
            formatConditionRuleExpression1.PredefinedName = "Strikeout Text";
            gridFormatRule1.Rule = formatConditionRuleExpression1;
            this.gvPeriods.FormatRules.Add(gridFormatRule1);
            this.gvPeriods.GridControl = this.gcPeriodosPago;
            this.gvPeriods.Name = "gvPeriods";
            this.gvPeriods.OptionsBehavior.ReadOnly = true;
            this.gvPeriods.OptionsView.ShowFooter = true;
            this.gvPeriods.OptionsView.ShowGroupPanel = false;
            this.gvPeriods.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.GvPeriods_RowStyle);
            // 
            // gcNumPago
            // 
            this.gcNumPago.AppearanceCell.Options.UseTextOptions = true;
            this.gcNumPago.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcNumPago.AppearanceHeader.Options.UseTextOptions = true;
            this.gcNumPago.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcNumPago.Caption = "NÚMERO DE PAGO";
            this.gcNumPago.FieldName = "numpago";
            this.gcNumPago.Name = "gcNumPago";
            this.gcNumPago.Visible = true;
            this.gcNumPago.VisibleIndex = 0;
            this.gcNumPago.Width = 103;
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
            this.gcFechaPago.FieldName = "fecha";
            this.gcFechaPago.Name = "gcFechaPago";
            this.gcFechaPago.Visible = true;
            this.gcFechaPago.VisibleIndex = 1;
            this.gcFechaPago.Width = 149;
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
            this.gcCantidadPagar.FieldName = "pago";
            this.gcCantidadPagar.Name = "gcCantidadPagar";
            this.gcCantidadPagar.Visible = true;
            this.gcCantidadPagar.VisibleIndex = 2;
            this.gcCantidadPagar.Width = 188;
            // 
            // gcSaldo
            // 
            this.gcSaldo.AppearanceCell.Options.UseTextOptions = true;
            this.gcSaldo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcSaldo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcSaldo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcSaldo.Caption = "INTERÉS (%)";
            this.gcSaldo.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcSaldo.FieldName = "interes";
            this.gcSaldo.Name = "gcSaldo";
            this.gcSaldo.Visible = true;
            this.gcSaldo.VisibleIndex = 3;
            this.gcSaldo.Width = 145;
            // 
            // gcfecharecibo
            // 
            this.gcfecharecibo.Caption = "FECHA RECIBO";
            this.gcfecharecibo.FieldName = "fecharecibo";
            this.gcfecharecibo.Name = "gcfecharecibo";
            this.gcfecharecibo.Width = 124;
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
            gridFormatRule2.ApplyToRow = true;
            gridFormatRule2.Column = this.gcolStatus;
            gridFormatRule2.Name = "FormatC";
            formatConditionRuleValue1.Condition = DevExpress.XtraEditors.FormatCondition.Equal;
            formatConditionRuleValue1.PredefinedName = "Red Fill, Red Text";
            formatConditionRuleValue1.Value1 = "\'C\'";
            gridFormatRule2.Rule = formatConditionRuleValue1;
            gridFormatRule3.ApplyToRow = true;
            gridFormatRule3.Column = this.gcolStatus;
            gridFormatRule3.Name = "FormatD";
            formatConditionRuleValue2.Condition = DevExpress.XtraEditors.FormatCondition.Equal;
            formatConditionRuleValue2.PredefinedName = "Green Fill, Green Text";
            formatConditionRuleValue2.Value1 = "\'D\'";
            gridFormatRule3.Rule = formatConditionRuleValue2;
            this.gvHistorialPagares.FormatRules.Add(gridFormatRule2);
            this.gvHistorialPagares.FormatRules.Add(gridFormatRule3);
            this.gvHistorialPagares.GridControl = this.gcHistorialPagares;
            this.gvHistorialPagares.Name = "gvHistorialPagares";
            this.gvHistorialPagares.OptionsBehavior.ReadOnly = true;
            this.gvHistorialPagares.OptionsView.ShowFooter = true;
            this.gvHistorialPagares.OptionsView.ShowGroupPanel = false;
            this.gvHistorialPagares.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.GvHistorialPagares_RowStyle);
            this.gvHistorialPagares.DoubleClick += new System.EventHandler(this.gvHistorialPagares_DoubleClick);
            // 
            // gcolIdPagare
            // 
            this.gcolIdPagare.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolIdPagare.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolIdPagare.Caption = "ID PAGARÉ";
            this.gcolIdPagare.FieldName = "idpagare";
            this.gcolIdPagare.Name = "gcolIdPagare";
            this.gcolIdPagare.OptionsColumn.ReadOnly = true;
            // 
            // gcolNumPagare
            // 
            this.gcolNumPagare.AppearanceCell.Options.UseTextOptions = true;
            this.gcolNumPagare.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolNumPagare.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolNumPagare.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolNumPagare.Caption = "PAGARÉ";
            this.gcolNumPagare.FieldName = "pagare_num";
            this.gcolNumPagare.Name = "gcolNumPagare";
            this.gcolNumPagare.OptionsColumn.AllowEdit = false;
            this.gcolNumPagare.OptionsColumn.ReadOnly = true;
            this.gcolNumPagare.Visible = true;
            this.gcolNumPagare.VisibleIndex = 0;
            this.gcolNumPagare.Width = 60;
            // 
            // gcolIdSucursal
            // 
            this.gcolIdSucursal.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolIdSucursal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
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
            this.gcolDescSucursal.OptionsColumn.AllowEdit = false;
            this.gcolDescSucursal.OptionsColumn.ReadOnly = true;
            this.gcolDescSucursal.Visible = true;
            this.gcolDescSucursal.VisibleIndex = 1;
            this.gcolDescSucursal.Width = 112;
            // 
            // gcolPlazo
            // 
            this.gcolPlazo.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPlazo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPlazo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPlazo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPlazo.Caption = "PLAZO";
            this.gcolPlazo.FieldName = "plazo";
            this.gcolPlazo.Name = "gcolPlazo";
            this.gcolPlazo.OptionsColumn.AllowEdit = false;
            this.gcolPlazo.OptionsColumn.ReadOnly = true;
            this.gcolPlazo.Visible = true;
            this.gcolPlazo.VisibleIndex = 2;
            this.gcolPlazo.Width = 71;
            // 
            // gcolPrestamo
            // 
            this.gcolPrestamo.AppearanceCell.Options.UseTextOptions = true;
            this.gcolPrestamo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPrestamo.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolPrestamo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolPrestamo.Caption = "PRÉSTAMO";
            this.gcolPrestamo.DisplayFormat.FormatString = "c";
            this.gcolPrestamo.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolPrestamo.FieldName = "prestamo";
            this.gcolPrestamo.Name = "gcolPrestamo";
            this.gcolPrestamo.OptionsColumn.AllowEdit = false;
            this.gcolPrestamo.OptionsColumn.ReadOnly = true;
            this.gcolPrestamo.Visible = true;
            this.gcolPrestamo.VisibleIndex = 3;
            this.gcolPrestamo.Width = 91;
            // 
            // gcolTotal
            // 
            this.gcolTotal.AppearanceCell.Options.UseTextOptions = true;
            this.gcolTotal.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTotal.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolTotal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolTotal.Caption = "TOTAL A PAGAR";
            this.gcolTotal.DisplayFormat.FormatString = "c";
            this.gcolTotal.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gcolTotal.FieldName = "total";
            this.gcolTotal.Name = "gcolTotal";
            this.gcolTotal.OptionsColumn.AllowEdit = false;
            this.gcolTotal.OptionsColumn.ReadOnly = true;
            this.gcolTotal.Visible = true;
            this.gcolTotal.VisibleIndex = 4;
            this.gcolTotal.Width = 91;
            // 
            // gcolFecha
            // 
            this.gcolFecha.AppearanceCell.Options.UseTextOptions = true;
            this.gcolFecha.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolFecha.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolFecha.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolFecha.Caption = "FECHA";
            this.gcolFecha.DisplayFormat.FormatString = "d";
            this.gcolFecha.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gcolFecha.FieldName = "fecha";
            this.gcolFecha.Name = "gcolFecha";
            this.gcolFecha.OptionsColumn.AllowEdit = false;
            this.gcolFecha.OptionsColumn.ReadOnly = true;
            this.gcolFecha.Visible = true;
            this.gcolFecha.VisibleIndex = 6;
            this.gcolFecha.Width = 71;
            // 
            // gcolVencimiento
            // 
            this.gcolVencimiento.AppearanceCell.Options.UseTextOptions = true;
            this.gcolVencimiento.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolVencimiento.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolVencimiento.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gcolVencimiento.Caption = "VENCIMIENTO";
            this.gcolVencimiento.DisplayFormat.FormatString = "d";
            this.gcolVencimiento.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gcolVencimiento.FieldName = "vencimiento";
            this.gcolVencimiento.Name = "gcolVencimiento";
            this.gcolVencimiento.OptionsColumn.AllowEdit = false;
            this.gcolVencimiento.OptionsColumn.ReadOnly = true;
            this.gcolVencimiento.Visible = true;
            this.gcolVencimiento.VisibleIndex = 7;
            this.gcolVencimiento.Width = 79;
            // 
            // gcolNumDistribuidor
            // 
            this.gcolNumDistribuidor.AppearanceHeader.Options.UseTextOptions = true;
            this.gcolNumDistribuidor.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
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
            this.gcolDistribuidor.OptionsColumn.AllowEdit = false;
            this.gcolDistribuidor.OptionsColumn.ReadOnly = true;
            this.gcolDistribuidor.Visible = true;
            this.gcolDistribuidor.VisibleIndex = 8;
            this.gcolDistribuidor.Width = 194;
            // 
            // tabDetallePagos
            // 
            this.tabDetallePagos.Caption = "Detalle de Pagos";
            this.tabDetallePagos.Controls.Add(this.gcDetallePagos);
            this.tabDetallePagos.Name = "tabDetallePagos";
            this.tabDetallePagos.Size = new System.Drawing.Size(837, 226);
            // 
            // gcDetallePagos
            // 
            this.gcDetallePagos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcDetallePagos.Location = new System.Drawing.Point(0, 0);
            this.gcDetallePagos.MainView = this.gvDetallePagos;
            this.gcDetallePagos.Name = "gcDetallePagos";
            this.gcDetallePagos.Size = new System.Drawing.Size(837, 226);
            this.gcDetallePagos.TabIndex = 1;
            this.gcDetallePagos.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDetallePagos});
            // 
            // gvDetallePagos
            // 
            this.gvDetallePagos.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn9,
            this.gridColumn12});
            gridFormatRule4.ApplyToRow = true;
            gridFormatRule4.Name = "FormatC";
            formatConditionRuleValue3.Condition = DevExpress.XtraEditors.FormatCondition.Equal;
            formatConditionRuleValue3.PredefinedName = "Red Fill, Red Text";
            formatConditionRuleValue3.Value1 = "\'C\'";
            gridFormatRule4.Rule = formatConditionRuleValue3;
            gridFormatRule5.Name = "FormatD";
            formatConditionRuleExpression2.Expression = "ToStr([status]) = \'D\'";
            formatConditionRuleExpression2.PredefinedName = "Green Fill, Green Text";
            gridFormatRule5.Rule = formatConditionRuleExpression2;
            this.gvDetallePagos.FormatRules.Add(gridFormatRule4);
            this.gvDetallePagos.FormatRules.Add(gridFormatRule5);
            this.gvDetallePagos.GridControl = this.gcDetallePagos;
            this.gvDetallePagos.Name = "gvDetallePagos";
            this.gvDetallePagos.OptionsBehavior.ReadOnly = true;
            this.gvDetallePagos.OptionsView.ShowFooter = true;
            this.gvDetallePagos.OptionsView.ShowGroupPanel = false;
            this.gvDetallePagos.CustomSummaryCalculate += new DevExpress.Data.CustomSummaryEventHandler(this.gvDetallePagos_CustomSummaryCalculate);
            // 
            // gridColumn1
            // 
            this.gridColumn1.AppearanceCell.Options.UseTextOptions = true;
            this.gridColumn1.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn1.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumn1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn1.Caption = "ID PAGARÉ";
            this.gridColumn1.FieldName = "idpagare";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.OptionsColumn.ReadOnly = true;
            // 
            // gridColumn2
            // 
            this.gridColumn2.AppearanceCell.Options.UseTextOptions = true;
            this.gridColumn2.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn2.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumn2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn2.Caption = "NUM PAGO";
            this.gridColumn2.FieldName = "numpago";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.OptionsColumn.ReadOnly = true;
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            this.gridColumn2.Width = 95;
            // 
            // gridColumn3
            // 
            this.gridColumn3.AppearanceCell.Options.UseTextOptions = true;
            this.gridColumn3.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn3.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumn3.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn3.Caption = "CONCEPTO";
            this.gridColumn3.FieldName = "concepto";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.OptionsColumn.ReadOnly = true;
            this.gridColumn3.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Custom, "concepto", "CAPITAL: {0:c2}")});
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 1;
            this.gridColumn3.Width = 190;
            // 
            // gridColumn4
            // 
            this.gridColumn4.AppearanceCell.Options.UseTextOptions = true;
            this.gridColumn4.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn4.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumn4.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn4.Caption = "PAGO";
            this.gridColumn4.DisplayFormat.FormatString = "c2";
            this.gridColumn4.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.gridColumn4.FieldName = "pago";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.OptionsColumn.ReadOnly = true;
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 2;
            this.gridColumn4.Width = 157;
            // 
            // gridColumn9
            // 
            this.gridColumn9.AppearanceCell.Options.UseTextOptions = true;
            this.gridColumn9.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn9.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumn9.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn9.Caption = "FECHA";
            this.gridColumn9.DisplayFormat.FormatString = "d";
            this.gridColumn9.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.gridColumn9.FieldName = "fechapago";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.OptionsColumn.ReadOnly = true;
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 3;
            this.gridColumn9.Width = 150;
            // 
            // gridColumn12
            // 
            this.gridColumn12.AppearanceCell.Options.UseTextOptions = true;
            this.gridColumn12.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn12.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumn12.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn12.Caption = "USUARIO";
            this.gridColumn12.FieldName = "usuario";
            this.gridColumn12.Name = "gridColumn12";
            this.gridColumn12.OptionsColumn.ReadOnly = true;
            this.gridColumn12.Visible = true;
            this.gridColumn12.VisibleIndex = 4;
            this.gridColumn12.Width = 100;
            // 
            // w_ClientesTableAdapter
            // 
            this.w_ClientesTableAdapter.ClearBeforeFill = true;
            // 
            // Pagares
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(877, 336);
            this.Controls.Add(this.tabPeriodosPagos);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.lkeClientes);
            this.Name = "Pagares";
            this.Text = "Pagares";
            this.Load += new System.EventHandler(this.Pagares_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lkeClientes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wClientesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabPeriodosPagos)).EndInit();
            this.tabPeriodosPagos.ResumeLayout(false);
            this.tabPeriodosPago.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcPeriodosPago)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPeriods)).EndInit();
            this.tabHistorialPagares.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcHistorialPagares)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvHistorialPagares)).EndInit();
            this.tabDetallePagos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcDetallePagos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDetallePagos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnBuscar;
        private DevExpress.XtraEditors.LookUpEdit lkeClientes;
        private DevExpress.XtraBars.Navigation.TabPane tabPeriodosPagos;
        private DevExpress.XtraBars.Navigation.TabNavigationPage tabPeriodosPago;
        private DevExpress.XtraGrid.GridControl gcPeriodosPago;
        private DevExpress.XtraGrid.Views.Grid.GridView gvPeriods;
        private DevExpress.XtraGrid.Columns.GridColumn gcNumPago;
        private DevExpress.XtraGrid.Columns.GridColumn gcFechaPago;
        private DevExpress.XtraGrid.Columns.GridColumn gcCantidadPagar;
        private DevExpress.XtraGrid.Columns.GridColumn gcSaldo;
        private DevExpress.XtraBars.Navigation.TabNavigationPage tabHistorialPagares;
        private DevExpress.XtraGrid.GridControl gcHistorialPagares;
        private DevExpress.XtraGrid.Views.Grid.GridView gvHistorialPagares;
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
        private DevExpress.XtraBars.Navigation.TabNavigationPage tabDetallePagos;
        private dsDatos dsDatos;
        private System.Windows.Forms.BindingSource wClientesBindingSource;
        private dsDatosTableAdapters.w_ClientesTableAdapter w_ClientesTableAdapter;
        private DevExpress.XtraGrid.GridControl gcDetallePagos;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDetallePagos;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn12;
        private DevExpress.XtraGrid.Columns.GridColumn gcRecibo;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private DevExpress.XtraGrid.Columns.GridColumn gcfecharecibo;
    }
}