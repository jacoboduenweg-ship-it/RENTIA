namespace ValesOro
{
    partial class CorteDeCaja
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CorteDeCaja));
            this.dateFechaCorte = new DevExpress.XtraEditors.DateEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.gcDenominaciones = new DevExpress.XtraGrid.GridControl();
            this.monedasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsDatos = new ValesOro.dsDatos();
            this.gvDenominaciones = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.coldescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colnominacion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colcantidad = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coltotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colidmoneda = new DevExpress.XtraGrid.Columns.GridColumn();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.lblSaldoInicial = new DevExpress.XtraEditors.LabelControl();
            this.lblPagosVales = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.monedasTableAdapter = new ValesOro.dsDatosTableAdapters.monedasTableAdapter();
            this.lblRetiroEfectivo = new DevExpress.XtraEditors.LabelControl();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.lblIngresoEfectivo = new DevExpress.XtraEditors.LabelControl();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.lblVales = new DevExpress.XtraEditors.LabelControl();
            this.labelControl11 = new DevExpress.XtraEditors.LabelControl();
            this.lblSaldoFinal = new DevExpress.XtraEditors.LabelControl();
            this.labelControl13 = new DevExpress.XtraEditors.LabelControl();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.labelControl14 = new DevExpress.XtraEditors.LabelControl();
            this.lblbonos = new DevExpress.XtraEditors.LabelControl();
            this.lblDiferencia = new DevExpress.XtraEditors.LabelControl();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.btnImprimir = new DevExpress.XtraEditors.SimpleButton();
            this.btnSaldos = new DevExpress.XtraEditors.SimpleButton();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.groupControl3 = new DevExpress.XtraEditors.GroupControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.txtConceptoMovimiento = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.spedCantidadMovimiento = new DevExpress.XtraEditors.SpinEdit();
            this.cbbMovimientos = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnGuardarMovimiento = new DevExpress.XtraEditors.SimpleButton();
            this.btnRecibir = new DevExpress.XtraEditors.SimpleButton();
            this.groupControl4 = new DevExpress.XtraEditors.GroupControl();
            this.lblUsuarioCierre = new DevExpress.XtraEditors.LabelControl();
            this.labelControl15 = new DevExpress.XtraEditors.LabelControl();
            this.lblFechaCierre = new DevExpress.XtraEditors.LabelControl();
            this.labelControl12 = new DevExpress.XtraEditors.LabelControl();
            this.lblEstadoCorte = new DevExpress.XtraEditors.LabelControl();
            this.labelControl17 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl10 = new DevExpress.XtraEditors.LabelControl();
            this.lblFechaEntrega = new DevExpress.XtraEditors.LabelControl();
            this.lblFechaRecibe = new DevExpress.XtraEditors.LabelControl();
            this.labelControl20 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl21 = new DevExpress.XtraEditors.LabelControl();
            this.lblUsuarioRecibe = new DevExpress.XtraEditors.LabelControl();
            this.lblUsuarioEntrega = new DevExpress.XtraEditors.LabelControl();
            this.labelControl24 = new DevExpress.XtraEditors.LabelControl();
            this.btnBorrarCorte = new DevExpress.XtraEditors.SimpleButton();
            this.btnpoliza = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcDenominaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.monedasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDenominaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl3)).BeginInit();
            this.groupControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtConceptoMovimiento.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spedCantidadMovimiento.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbMovimientos.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl4)).BeginInit();
            this.groupControl4.SuspendLayout();
            this.SuspendLayout();
            // 
            // dateFechaCorte
            // 
            this.dateFechaCorte.EditValue = null;
            this.dateFechaCorte.Location = new System.Drawing.Point(96, 9);
            this.dateFechaCorte.Name = "dateFechaCorte";
            this.dateFechaCorte.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFechaCorte.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateFechaCorte.Size = new System.Drawing.Size(170, 20);
            this.dateFechaCorte.TabIndex = 4;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(12, 12);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(78, 13);
            this.labelControl1.TabIndex = 3;
            this.labelControl1.Text = "Fecha de Corte:";
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.gcDenominaciones);
            this.groupControl1.Location = new System.Drawing.Point(12, 35);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(363, 419);
            this.groupControl1.TabIndex = 5;
            this.groupControl1.Text = "Denominaciones";
            // 
            // gcDenominaciones
            // 
            this.gcDenominaciones.DataSource = this.monedasBindingSource;
            this.gcDenominaciones.Location = new System.Drawing.Point(5, 23);
            this.gcDenominaciones.MainView = this.gvDenominaciones;
            this.gcDenominaciones.Name = "gcDenominaciones";
            this.gcDenominaciones.Size = new System.Drawing.Size(353, 391);
            this.gcDenominaciones.TabIndex = 6;
            this.gcDenominaciones.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDenominaciones});
            this.gcDenominaciones.ProcessGridKey += new System.Windows.Forms.KeyEventHandler(this.gcDenominaciones_ProcessGridKey);
            // 
            // monedasBindingSource
            // 
            this.monedasBindingSource.DataMember = "monedas";
            this.monedasBindingSource.DataSource = this.dsDatos;
            // 
            // dsDatos
            // 
            this.dsDatos.DataSetName = "dsDatos";
            this.dsDatos.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gvDenominaciones
            // 
            this.gvDenominaciones.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.coldescripcion,
            this.colnominacion,
            this.colcantidad,
            this.coltotal,
            this.colidmoneda});
            this.gvDenominaciones.GridControl = this.gcDenominaciones;
            this.gvDenominaciones.Name = "gvDenominaciones";
            this.gvDenominaciones.OptionsBehavior.EditingMode = DevExpress.XtraGrid.Views.Grid.GridEditingMode.Inplace;
            this.gvDenominaciones.OptionsView.ShowFooter = true;
            this.gvDenominaciones.OptionsView.ShowGroupPanel = false;
            this.gvDenominaciones.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gvDenominaciones_CellValueChanged);
            this.gvDenominaciones.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.gvDenominaciones_CustomUnboundColumnData);
            // 
            // coldescripcion
            // 
            this.coldescripcion.AppearanceHeader.Options.UseTextOptions = true;
            this.coldescripcion.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.coldescripcion.Caption = "DESCRIPCIÓN";
            this.coldescripcion.FieldName = "descripcion";
            this.coldescripcion.Name = "coldescripcion";
            this.coldescripcion.OptionsColumn.ReadOnly = true;
            this.coldescripcion.Visible = true;
            this.coldescripcion.VisibleIndex = 0;
            this.coldescripcion.Width = 150;
            // 
            // colnominacion
            // 
            this.colnominacion.AppearanceHeader.Options.UseTextOptions = true;
            this.colnominacion.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colnominacion.Caption = "NOMINACIÓN";
            this.colnominacion.DisplayFormat.FormatString = "c";
            this.colnominacion.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colnominacion.FieldName = "nominacion";
            this.colnominacion.Name = "colnominacion";
            this.colnominacion.OptionsColumn.ReadOnly = true;
            this.colnominacion.Visible = true;
            this.colnominacion.VisibleIndex = 1;
            this.colnominacion.Width = 60;
            // 
            // colcantidad
            // 
            this.colcantidad.AppearanceHeader.Options.UseTextOptions = true;
            this.colcantidad.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colcantidad.Caption = "CANTIDAD";
            this.colcantidad.DisplayFormat.FormatString = "d";
            this.colcantidad.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colcantidad.FieldName = "colcantidad";
            this.colcantidad.Name = "colcantidad";
            this.colcantidad.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
            this.colcantidad.Visible = true;
            this.colcantidad.VisibleIndex = 2;
            this.colcantidad.Width = 60;
            // 
            // coltotal
            // 
            this.coltotal.AppearanceHeader.Options.UseTextOptions = true;
            this.coltotal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.coltotal.Caption = "TOTAL";
            this.coltotal.DisplayFormat.FormatString = "c";
            this.coltotal.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.coltotal.FieldName = "coltotal";
            this.coltotal.Name = "coltotal";
            this.coltotal.OptionsColumn.ReadOnly = true;
            this.coltotal.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "coltotal", "{0:c}")});
            this.coltotal.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.coltotal.Visible = true;
            this.coltotal.VisibleIndex = 3;
            this.coltotal.Width = 90;
            // 
            // colidmoneda
            // 
            this.colidmoneda.FieldName = "idmoneda";
            this.colidmoneda.Name = "colidmoneda";
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(5, 146);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(129, 13);
            this.labelControl6.TabIndex = 44;
            this.labelControl6.Text = "PAGOS Y ABONO A VALES:";
            // 
            // lblSaldoInicial
            // 
            this.lblSaldoInicial.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoInicial.Appearance.Options.UseFont = true;
            this.lblSaldoInicial.Appearance.Options.UseTextOptions = true;
            this.lblSaldoInicial.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblSaldoInicial.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblSaldoInicial.Location = new System.Drawing.Point(140, 23);
            this.lblSaldoInicial.Name = "lblSaldoInicial";
            this.lblSaldoInicial.Size = new System.Drawing.Size(100, 13);
            this.lblSaldoInicial.TabIndex = 43;
            this.lblSaldoInicial.Text = "{SaldoInicial}";
            // 
            // lblPagosVales
            // 
            this.lblPagosVales.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPagosVales.Appearance.Options.UseFont = true;
            this.lblPagosVales.Appearance.Options.UseTextOptions = true;
            this.lblPagosVales.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblPagosVales.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblPagosVales.Location = new System.Drawing.Point(140, 146);
            this.lblPagosVales.Name = "lblPagosVales";
            this.lblPagosVales.Size = new System.Drawing.Size(100, 13);
            this.lblPagosVales.TabIndex = 45;
            this.lblPagosVales.Text = "{PagosAbonosVales}";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(56, 23);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(78, 13);
            this.labelControl3.TabIndex = 42;
            this.labelControl3.Text = "SALDO INICIAL:";
            // 
            // monedasTableAdapter
            // 
            this.monedasTableAdapter.ClearBeforeFill = true;
            // 
            // lblRetiroEfectivo
            // 
            this.lblRetiroEfectivo.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRetiroEfectivo.Appearance.Options.UseFont = true;
            this.lblRetiroEfectivo.Appearance.Options.UseTextOptions = true;
            this.lblRetiroEfectivo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblRetiroEfectivo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblRetiroEfectivo.Location = new System.Drawing.Point(140, 55);
            this.lblRetiroEfectivo.Name = "lblRetiroEfectivo";
            this.lblRetiroEfectivo.Size = new System.Drawing.Size(100, 13);
            this.lblRetiroEfectivo.TabIndex = 47;
            this.lblRetiroEfectivo.Text = "{RetiroDeEfectivo}";
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Location = new System.Drawing.Point(18, 55);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(116, 13);
            this.labelControl7.TabIndex = 46;
            this.labelControl7.Text = "RETIROS DE EFECTIVO:";
            // 
            // lblIngresoEfectivo
            // 
            this.lblIngresoEfectivo.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIngresoEfectivo.Appearance.Options.UseFont = true;
            this.lblIngresoEfectivo.Appearance.Options.UseTextOptions = true;
            this.lblIngresoEfectivo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblIngresoEfectivo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblIngresoEfectivo.Location = new System.Drawing.Point(140, 127);
            this.lblIngresoEfectivo.Name = "lblIngresoEfectivo";
            this.lblIngresoEfectivo.Size = new System.Drawing.Size(100, 13);
            this.lblIngresoEfectivo.TabIndex = 49;
            this.lblIngresoEfectivo.Text = "{IngresoDeEfectivo}";
            // 
            // labelControl9
            // 
            this.labelControl9.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl9.Appearance.Options.UseFont = true;
            this.labelControl9.Location = new System.Drawing.Point(11, 127);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(123, 13);
            this.labelControl9.TabIndex = 48;
            this.labelControl9.Text = "INGRESOS DE EFECTIVO:";
            // 
            // lblVales
            // 
            this.lblVales.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVales.Appearance.Options.UseFont = true;
            this.lblVales.Appearance.Options.UseTextOptions = true;
            this.lblVales.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblVales.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblVales.Location = new System.Drawing.Point(140, 74);
            this.lblVales.Name = "lblVales";
            this.lblVales.Size = new System.Drawing.Size(100, 13);
            this.lblVales.TabIndex = 51;
            this.lblVales.Text = "{Vales}";
            // 
            // labelControl11
            // 
            this.labelControl11.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl11.Appearance.Options.UseFont = true;
            this.labelControl11.Location = new System.Drawing.Point(41, 74);
            this.labelControl11.Name = "labelControl11";
            this.labelControl11.Size = new System.Drawing.Size(93, 13);
            this.labelControl11.TabIndex = 50;
            this.labelControl11.Text = "VALES COBRADOS:";
            // 
            // lblSaldoFinal
            // 
            this.lblSaldoFinal.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoFinal.Appearance.Options.UseFont = true;
            this.lblSaldoFinal.Appearance.Options.UseTextOptions = true;
            this.lblSaldoFinal.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblSaldoFinal.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblSaldoFinal.Location = new System.Drawing.Point(140, 182);
            this.lblSaldoFinal.Name = "lblSaldoFinal";
            this.lblSaldoFinal.Size = new System.Drawing.Size(100, 13);
            this.lblSaldoFinal.TabIndex = 53;
            this.lblSaldoFinal.Text = "{SaldoFinal}";
            // 
            // labelControl13
            // 
            this.labelControl13.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl13.Appearance.Options.UseFont = true;
            this.labelControl13.Location = new System.Drawing.Point(52, 182);
            this.labelControl13.Name = "labelControl13";
            this.labelControl13.Size = new System.Drawing.Size(82, 13);
            this.labelControl13.TabIndex = 52;
            this.labelControl13.Text = "SALDO EN CAJA:";
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this.labelControl14);
            this.groupControl2.Controls.Add(this.lblbonos);
            this.groupControl2.Controls.Add(this.lblDiferencia);
            this.groupControl2.Controls.Add(this.labelControl8);
            this.groupControl2.Controls.Add(this.labelControl3);
            this.groupControl2.Controls.Add(this.lblSaldoFinal);
            this.groupControl2.Controls.Add(this.lblSaldoInicial);
            this.groupControl2.Controls.Add(this.labelControl13);
            this.groupControl2.Controls.Add(this.labelControl6);
            this.groupControl2.Controls.Add(this.lblVales);
            this.groupControl2.Controls.Add(this.lblPagosVales);
            this.groupControl2.Controls.Add(this.labelControl11);
            this.groupControl2.Controls.Add(this.labelControl7);
            this.groupControl2.Controls.Add(this.lblIngresoEfectivo);
            this.groupControl2.Controls.Add(this.lblRetiroEfectivo);
            this.groupControl2.Controls.Add(this.labelControl9);
            this.groupControl2.Location = new System.Drawing.Point(381, 35);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(247, 225);
            this.groupControl2.TabIndex = 54;
            this.groupControl2.Text = "Saldos y Movimientos";
            // 
            // labelControl14
            // 
            this.labelControl14.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl14.Appearance.Options.UseFont = true;
            this.labelControl14.Location = new System.Drawing.Point(95, 95);
            this.labelControl14.Name = "labelControl14";
            this.labelControl14.Size = new System.Drawing.Size(39, 13);
            this.labelControl14.TabIndex = 57;
            this.labelControl14.Text = "BONOS:";
            // 
            // lblbonos
            // 
            this.lblbonos.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbonos.Appearance.Options.UseFont = true;
            this.lblbonos.Location = new System.Drawing.Point(207, 95);
            this.lblbonos.Name = "lblbonos";
            this.lblbonos.Size = new System.Drawing.Size(12, 13);
            this.lblbonos.TabIndex = 56;
            this.lblbonos.Text = "$0";
            // 
            // lblDiferencia
            // 
            this.lblDiferencia.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiferencia.Appearance.Options.UseFont = true;
            this.lblDiferencia.Appearance.Options.UseTextOptions = true;
            this.lblDiferencia.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblDiferencia.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDiferencia.Location = new System.Drawing.Point(140, 201);
            this.lblDiferencia.Name = "lblDiferencia";
            this.lblDiferencia.Size = new System.Drawing.Size(100, 13);
            this.lblDiferencia.TabIndex = 55;
            this.lblDiferencia.Text = "{Diferencia}";
            // 
            // labelControl8
            // 
            this.labelControl8.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl8.Appearance.Options.UseFont = true;
            this.labelControl8.Location = new System.Drawing.Point(69, 201);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(65, 13);
            this.labelControl8.TabIndex = 54;
            this.labelControl8.Text = "DIFERENCIA:";
            // 
            // btnImprimir
            // 
            this.btnImprimir.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnImprimir.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimir.ImageOptions.Image")));
            this.btnImprimir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnImprimir.Location = new System.Drawing.Point(634, 189);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(115, 51);
            this.btnImprimir.TabIndex = 55;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnSaldos
            // 
            this.btnSaldos.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnSaldos.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnSaldos.ImageOptions.Image")));
            this.btnSaldos.ImageOptions.ImageToTextIndent = 5;
            this.btnSaldos.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnSaldos.Location = new System.Drawing.Point(634, 35);
            this.btnSaldos.Name = "btnSaldos";
            this.btnSaldos.Size = new System.Drawing.Size(116, 51);
            this.btnSaldos.TabIndex = 56;
            this.btnSaldos.Text = "Consultar";
            this.btnSaldos.Click += new System.EventHandler(this.btnSaldos_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.Appearance.Options.UseFont = true;
            this.btnGuardar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(634, 92);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(115, 51);
            this.btnGuardar.TabIndex = 57;
            this.btnGuardar.Text = "Cerrar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // groupControl3
            // 
            this.groupControl3.Controls.Add(this.labelControl2);
            this.groupControl3.Controls.Add(this.txtConceptoMovimiento);
            this.groupControl3.Controls.Add(this.labelControl4);
            this.groupControl3.Controls.Add(this.spedCantidadMovimiento);
            this.groupControl3.Controls.Add(this.cbbMovimientos);
            this.groupControl3.Controls.Add(this.btnGuardarMovimiento);
            this.groupControl3.Location = new System.Drawing.Point(6, 480);
            this.groupControl3.Name = "groupControl3";
            this.groupControl3.Size = new System.Drawing.Size(743, 79);
            this.groupControl3.TabIndex = 58;
            this.groupControl3.Text = "MOVIMIENTOS DE CAJA";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(5, 53);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(59, 13);
            this.labelControl2.TabIndex = 16;
            this.labelControl2.Text = "CONCEPTO:";
            // 
            // txtConceptoMovimiento
            // 
            this.txtConceptoMovimiento.Location = new System.Drawing.Point(70, 50);
            this.txtConceptoMovimiento.Name = "txtConceptoMovimiento";
            this.txtConceptoMovimiento.Size = new System.Drawing.Size(563, 20);
            this.txtConceptoMovimiento.TabIndex = 15;
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(418, 27);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(56, 13);
            this.labelControl4.TabIndex = 14;
            this.labelControl4.Text = "CANTIDAD:";
            // 
            // spedCantidadMovimiento
            // 
            this.spedCantidadMovimiento.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spedCantidadMovimiento.Location = new System.Drawing.Point(480, 24);
            this.spedCantidadMovimiento.Name = "spedCantidadMovimiento";
            this.spedCantidadMovimiento.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spedCantidadMovimiento.Properties.DisplayFormat.FormatString = "c2";
            this.spedCantidadMovimiento.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spedCantidadMovimiento.Properties.Mask.EditMask = "c";
            this.spedCantidadMovimiento.Size = new System.Drawing.Size(153, 20);
            this.spedCantidadMovimiento.TabIndex = 13;
            // 
            // cbbMovimientos
            // 
            this.cbbMovimientos.EditValue = "SELECCIONA EL MOVIMIENTO A REALIZAR:";
            this.cbbMovimientos.Location = new System.Drawing.Point(5, 24);
            this.cbbMovimientos.Name = "cbbMovimientos";
            this.cbbMovimientos.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbMovimientos.Properties.Items.AddRange(new object[] {
            "RETIRO DE EFECTIVO",
            "INGRESO DE EFECTIVO"});
            this.cbbMovimientos.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cbbMovimientos.Size = new System.Drawing.Size(407, 20);
            this.cbbMovimientos.TabIndex = 12;
            // 
            // btnGuardarMovimiento
            // 
            this.btnGuardarMovimiento.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardarMovimiento.ImageOptions.Image")));
            this.btnGuardarMovimiento.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardarMovimiento.Location = new System.Drawing.Point(639, 27);
            this.btnGuardarMovimiento.Name = "btnGuardarMovimiento";
            this.btnGuardarMovimiento.Size = new System.Drawing.Size(96, 47);
            this.btnGuardarMovimiento.TabIndex = 11;
            this.btnGuardarMovimiento.Text = "Guardar";
            this.btnGuardarMovimiento.Click += new System.EventHandler(this.btnGuardarMovimiento_Click);
            // 
            // btnRecibir
            // 
            this.btnRecibir.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnRecibir.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnRecibir.ImageOptions.Image")));
            this.btnRecibir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnRecibir.Location = new System.Drawing.Point(634, 246);
            this.btnRecibir.Name = "btnRecibir";
            this.btnRecibir.Size = new System.Drawing.Size(115, 51);
            this.btnRecibir.TabIndex = 59;
            this.btnRecibir.Text = "Recibir";
            this.btnRecibir.Click += new System.EventHandler(this.btnRecibir_Click);
            // 
            // groupControl4
            // 
            this.groupControl4.Controls.Add(this.lblUsuarioCierre);
            this.groupControl4.Controls.Add(this.labelControl15);
            this.groupControl4.Controls.Add(this.lblFechaCierre);
            this.groupControl4.Controls.Add(this.labelControl12);
            this.groupControl4.Controls.Add(this.lblEstadoCorte);
            this.groupControl4.Controls.Add(this.labelControl17);
            this.groupControl4.Controls.Add(this.labelControl10);
            this.groupControl4.Controls.Add(this.lblFechaEntrega);
            this.groupControl4.Controls.Add(this.lblFechaRecibe);
            this.groupControl4.Controls.Add(this.labelControl20);
            this.groupControl4.Controls.Add(this.labelControl21);
            this.groupControl4.Controls.Add(this.lblUsuarioRecibe);
            this.groupControl4.Controls.Add(this.lblUsuarioEntrega);
            this.groupControl4.Controls.Add(this.labelControl24);
            this.groupControl4.Location = new System.Drawing.Point(382, 266);
            this.groupControl4.Name = "groupControl4";
            this.groupControl4.Size = new System.Drawing.Size(247, 208);
            this.groupControl4.TabIndex = 60;
            this.groupControl4.Text = "Datos del Corte";
            // 
            // lblUsuarioCierre
            // 
            this.lblUsuarioCierre.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarioCierre.Appearance.Options.UseFont = true;
            this.lblUsuarioCierre.Appearance.Options.UseTextOptions = true;
            this.lblUsuarioCierre.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblUsuarioCierre.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal;
            this.lblUsuarioCierre.Location = new System.Drawing.Point(126, 61);
            this.lblUsuarioCierre.Name = "lblUsuarioCierre";
            this.lblUsuarioCierre.Size = new System.Drawing.Size(75, 13);
            this.lblUsuarioCierre.TabIndex = 66;
            this.lblUsuarioCierre.Text = "---------------";
            // 
            // labelControl15
            // 
            this.labelControl15.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl15.Appearance.Options.UseFont = true;
            this.labelControl15.Location = new System.Drawing.Point(6, 61);
            this.labelControl15.Name = "labelControl15";
            this.labelControl15.Size = new System.Drawing.Size(55, 13);
            this.labelControl15.TabIndex = 65;
            this.labelControl15.Text = "USUARIO:";
            // 
            // lblFechaCierre
            // 
            this.lblFechaCierre.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaCierre.Appearance.Options.UseFont = true;
            this.lblFechaCierre.Appearance.Options.UseTextOptions = true;
            this.lblFechaCierre.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblFechaCierre.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal;
            this.lblFechaCierre.Location = new System.Drawing.Point(126, 42);
            this.lblFechaCierre.Name = "lblFechaCierre";
            this.lblFechaCierre.Size = new System.Drawing.Size(75, 13);
            this.lblFechaCierre.TabIndex = 64;
            this.lblFechaCierre.Text = "---------------";
            // 
            // labelControl12
            // 
            this.labelControl12.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl12.Appearance.Options.UseFont = true;
            this.labelControl12.Location = new System.Drawing.Point(6, 42);
            this.labelControl12.Name = "labelControl12";
            this.labelControl12.Size = new System.Drawing.Size(98, 13);
            this.labelControl12.TabIndex = 63;
            this.labelControl12.Text = "FECHA DE CIERRE:";
            // 
            // lblEstadoCorte
            // 
            this.lblEstadoCorte.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoCorte.Appearance.Options.UseFont = true;
            this.lblEstadoCorte.Appearance.Options.UseTextOptions = true;
            this.lblEstadoCorte.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblEstadoCorte.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal;
            this.lblEstadoCorte.Location = new System.Drawing.Point(126, 23);
            this.lblEstadoCorte.Name = "lblEstadoCorte";
            this.lblEstadoCorte.Size = new System.Drawing.Size(75, 13);
            this.lblEstadoCorte.TabIndex = 62;
            this.lblEstadoCorte.Text = "---------------";
            // 
            // labelControl17
            // 
            this.labelControl17.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl17.Appearance.Options.UseFont = true;
            this.labelControl17.Location = new System.Drawing.Point(6, 185);
            this.labelControl17.Name = "labelControl17";
            this.labelControl17.Size = new System.Drawing.Size(114, 13);
            this.labelControl17.TabIndex = 44;
            this.labelControl17.Text = "FECHA DE RECEPCIÓN:";
            // 
            // labelControl10
            // 
            this.labelControl10.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl10.Appearance.Options.UseFont = true;
            this.labelControl10.Location = new System.Drawing.Point(5, 23);
            this.labelControl10.Name = "labelControl10";
            this.labelControl10.Size = new System.Drawing.Size(109, 13);
            this.labelControl10.TabIndex = 61;
            this.labelControl10.Text = "ESTADO DEL CORTE:";
            // 
            // lblFechaEntrega
            // 
            this.lblFechaEntrega.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaEntrega.Appearance.Options.UseFont = true;
            this.lblFechaEntrega.Appearance.Options.UseTextOptions = true;
            this.lblFechaEntrega.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblFechaEntrega.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblFechaEntrega.Location = new System.Drawing.Point(131, 128);
            this.lblFechaEntrega.Name = "lblFechaEntrega";
            this.lblFechaEntrega.Size = new System.Drawing.Size(110, 13);
            this.lblFechaEntrega.TabIndex = 51;
            this.lblFechaEntrega.Text = "{Fecha de entrega}";
            // 
            // lblFechaRecibe
            // 
            this.lblFechaRecibe.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaRecibe.Appearance.Options.UseFont = true;
            this.lblFechaRecibe.Appearance.Options.UseTextOptions = true;
            this.lblFechaRecibe.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblFechaRecibe.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblFechaRecibe.Location = new System.Drawing.Point(131, 185);
            this.lblFechaRecibe.Name = "lblFechaRecibe";
            this.lblFechaRecibe.Size = new System.Drawing.Size(110, 13);
            this.lblFechaRecibe.TabIndex = 45;
            this.lblFechaRecibe.Text = "{Fecha de recepción}";
            // 
            // labelControl20
            // 
            this.labelControl20.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl20.Appearance.Options.UseFont = true;
            this.labelControl20.Location = new System.Drawing.Point(5, 128);
            this.labelControl20.Name = "labelControl20";
            this.labelControl20.Size = new System.Drawing.Size(102, 13);
            this.labelControl20.TabIndex = 50;
            this.labelControl20.Text = "FECHA DE ENTREGA:";
            // 
            // labelControl21
            // 
            this.labelControl21.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl21.Appearance.Options.UseFont = true;
            this.labelControl21.Location = new System.Drawing.Point(6, 90);
            this.labelControl21.Name = "labelControl21";
            this.labelControl21.Size = new System.Drawing.Size(87, 13);
            this.labelControl21.TabIndex = 46;
            this.labelControl21.Text = "ENTREGA CORTE:";
            // 
            // lblUsuarioRecibe
            // 
            this.lblUsuarioRecibe.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarioRecibe.Appearance.Options.UseFont = true;
            this.lblUsuarioRecibe.Appearance.Options.UseTextOptions = true;
            this.lblUsuarioRecibe.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblUsuarioRecibe.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal;
            this.lblUsuarioRecibe.Location = new System.Drawing.Point(5, 166);
            this.lblUsuarioRecibe.Name = "lblUsuarioRecibe";
            this.lblUsuarioRecibe.Size = new System.Drawing.Size(119, 13);
            this.lblUsuarioRecibe.TabIndex = 49;
            this.lblUsuarioRecibe.Text = "{Usuario que recibe}";
            // 
            // lblUsuarioEntrega
            // 
            this.lblUsuarioEntrega.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarioEntrega.Appearance.Options.UseFont = true;
            this.lblUsuarioEntrega.Appearance.Options.UseTextOptions = true;
            this.lblUsuarioEntrega.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblUsuarioEntrega.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal;
            this.lblUsuarioEntrega.Location = new System.Drawing.Point(6, 109);
            this.lblUsuarioEntrega.Name = "lblUsuarioEntrega";
            this.lblUsuarioEntrega.Size = new System.Drawing.Size(129, 13);
            this.lblUsuarioEntrega.TabIndex = 47;
            this.lblUsuarioEntrega.Text = "{Usuario que entrega}";
            // 
            // labelControl24
            // 
            this.labelControl24.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl24.Appearance.Options.UseFont = true;
            this.labelControl24.Location = new System.Drawing.Point(5, 147);
            this.labelControl24.Name = "labelControl24";
            this.labelControl24.Size = new System.Drawing.Size(77, 13);
            this.labelControl24.TabIndex = 48;
            this.labelControl24.Text = "RECIBE CORTE:";
            // 
            // btnBorrarCorte
            // 
            this.btnBorrarCorte.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnBorrarCorte.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnBorrarCorte.ImageOptions.Image")));
            this.btnBorrarCorte.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnBorrarCorte.Location = new System.Drawing.Point(635, 423);
            this.btnBorrarCorte.Name = "btnBorrarCorte";
            this.btnBorrarCorte.Size = new System.Drawing.Size(115, 51);
            this.btnBorrarCorte.TabIndex = 61;
            this.btnBorrarCorte.Text = "Borrar corte";
            this.btnBorrarCorte.Click += new System.EventHandler(this.btnBorrarCorte_Click);
            // 
            // btnpoliza
            // 
            this.btnpoliza.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnpoliza.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnpoliza.ImageOptions.Image")));
            this.btnpoliza.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnpoliza.Location = new System.Drawing.Point(635, 366);
            this.btnpoliza.Name = "btnpoliza";
            this.btnpoliza.Size = new System.Drawing.Size(115, 51);
            this.btnpoliza.TabIndex = 62;
            this.btnpoliza.Text = " Poliza";
            this.btnpoliza.Click += new System.EventHandler(this.btnpoliza_Click);
            // 
            // CorteDeCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(755, 568);
            this.Controls.Add(this.btnpoliza);
            this.Controls.Add(this.btnBorrarCorte);
            this.Controls.Add(this.groupControl4);
            this.Controls.Add(this.btnRecibir);
            this.Controls.Add(this.groupControl3);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnSaldos);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.groupControl2);
            this.Controls.Add(this.groupControl1);
            this.Controls.Add(this.dateFechaCorte);
            this.Controls.Add(this.labelControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CorteDeCaja";
            this.Text = "Corte De Caja";
            this.Load += new System.EventHandler(this.CorteDeCaja_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateFechaCorte.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcDenominaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.monedasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDenominaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            this.groupControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl3)).EndInit();
            this.groupControl3.ResumeLayout(false);
            this.groupControl3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtConceptoMovimiento.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spedCantidadMovimiento.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbMovimientos.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl4)).EndInit();
            this.groupControl4.ResumeLayout(false);
            this.groupControl4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.DateEdit dateFechaCorte;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraGrid.GridControl gcDenominaciones;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDenominaciones;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl lblSaldoInicial;
        private DevExpress.XtraEditors.LabelControl lblPagosVales;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private dsDatos dsDatos;
        private System.Windows.Forms.BindingSource monedasBindingSource;
        private dsDatosTableAdapters.monedasTableAdapter monedasTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colcantidad;
        private DevExpress.XtraGrid.Columns.GridColumn coldescripcion;
        private DevExpress.XtraGrid.Columns.GridColumn colnominacion;
        private DevExpress.XtraGrid.Columns.GridColumn coltotal;
        private DevExpress.XtraEditors.LabelControl lblRetiroEfectivo;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.LabelControl lblIngresoEfectivo;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.LabelControl lblVales;
        private DevExpress.XtraEditors.LabelControl labelControl11;
        private DevExpress.XtraEditors.LabelControl lblSaldoFinal;
        private DevExpress.XtraEditors.LabelControl labelControl13;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private DevExpress.XtraEditors.SimpleButton btnImprimir;
        private DevExpress.XtraEditors.SimpleButton btnSaldos;
        private DevExpress.XtraGrid.Columns.GridColumn colidmoneda;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private DevExpress.XtraEditors.GroupControl groupControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit txtConceptoMovimiento;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.SpinEdit spedCantidadMovimiento;
        private DevExpress.XtraEditors.ComboBoxEdit cbbMovimientos;
        private DevExpress.XtraEditors.SimpleButton btnGuardarMovimiento;
        private DevExpress.XtraEditors.LabelControl lblDiferencia;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.SimpleButton btnRecibir;
        private DevExpress.XtraEditors.GroupControl groupControl4;
        private DevExpress.XtraEditors.LabelControl labelControl17;
        private DevExpress.XtraEditors.LabelControl lblFechaEntrega;
        private DevExpress.XtraEditors.LabelControl lblFechaRecibe;
        private DevExpress.XtraEditors.LabelControl labelControl20;
        private DevExpress.XtraEditors.LabelControl labelControl21;
        private DevExpress.XtraEditors.LabelControl lblUsuarioRecibe;
        private DevExpress.XtraEditors.LabelControl lblUsuarioEntrega;
        private DevExpress.XtraEditors.LabelControl labelControl24;
        private DevExpress.XtraEditors.LabelControl lblEstadoCorte;
        private DevExpress.XtraEditors.LabelControl labelControl10;
        private DevExpress.XtraEditors.SimpleButton btnBorrarCorte;
        private DevExpress.XtraEditors.LabelControl lblFechaCierre;
        private DevExpress.XtraEditors.LabelControl labelControl12;
        private DevExpress.XtraEditors.LabelControl lblUsuarioCierre;
        private DevExpress.XtraEditors.LabelControl labelControl15;
        private DevExpress.XtraEditors.SimpleButton btnpoliza;
        private DevExpress.XtraEditors.LabelControl labelControl14;
        private DevExpress.XtraEditors.LabelControl lblbonos;
    }
}