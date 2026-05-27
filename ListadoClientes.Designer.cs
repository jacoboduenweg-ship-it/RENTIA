namespace ValesOro
{
    partial class ListadoClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListadoClientes));
            this.gvClientes = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colidcliente = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colidcliente2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colnombre1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colnombre2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colappaterno = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colapmaterno = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colidentificacion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.identificacionesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsDatos = new ValesOro.dsDatos();
            this.colcalle = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colcolonia = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colcodpostal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colestado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colmunicipio = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colnumidentificacion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colclaveelector = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colserieife = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coltelefono = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colrfc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colfoto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colmarketing = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colstatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colalerta = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colidempresa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colemail = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colfecha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colempleo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colfotonombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colultimamodificacion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coldefaulindicador = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colusuario = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colcoloniaanterior = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colcredencial1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colcredencial2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colavisoprivacidad = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coltipocliente = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colcredito = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colnumdistribuidor = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colfirma = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcClientes = new DevExpress.XtraGrid.GridControl();
            this.clientesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.clientesTableAdapter = new ValesOro.dsDatosTableAdapters.clientesTableAdapter();
            this.btnModificar = new DevExpress.XtraEditors.SimpleButton();
            this.btnNuevoCliente = new DevExpress.XtraEditors.SimpleButton();
            this.identificacionesTableAdapter = new ValesOro.dsDatosTableAdapters.identificacionesTableAdapter();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.gvClientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.identificacionesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcClientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // gvClientes
            // 
            this.gvClientes.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colidcliente,
            this.colidcliente2,
            this.colnombre1,
            this.colnombre2,
            this.colappaterno,
            this.colapmaterno,
            this.colidentificacion,
            this.colcalle,
            this.colcolonia,
            this.colcodpostal,
            this.colestado,
            this.colmunicipio,
            this.colnumidentificacion,
            this.colclaveelector,
            this.colserieife,
            this.coltelefono,
            this.colrfc,
            this.colfoto,
            this.colmarketing,
            this.colstatus,
            this.colalerta,
            this.colidempresa,
            this.colemail,
            this.colfecha,
            this.colempleo,
            this.colfotonombre,
            this.colultimamodificacion,
            this.coldefaulindicador,
            this.colusuario,
            this.colcoloniaanterior,
            this.colcredencial1,
            this.colcredencial2,
            this.colavisoprivacidad,
            this.coltipocliente,
            this.colcredito,
            this.colnumdistribuidor,
            this.colfirma});
            this.gvClientes.GridControl = this.gcClientes;
            this.gvClientes.Name = "gvClientes";
            this.gvClientes.OptionsBehavior.Editable = false;
            this.gvClientes.OptionsBehavior.ReadOnly = true;
            this.gvClientes.OptionsCustomization.AllowGroup = false;
            this.gvClientes.OptionsView.ShowAutoFilterRow = true;
            this.gvClientes.OptionsView.ShowGroupPanel = false;
            // 
            // colidcliente
            // 
            this.colidcliente.AppearanceHeader.Options.UseTextOptions = true;
            this.colidcliente.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colidcliente.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colidcliente.Caption = "Num. Cliente";
            this.colidcliente.FieldName = "idcliente";
            this.colidcliente.Name = "colidcliente";
            this.colidcliente.OptionsColumn.ReadOnly = true;
            this.colidcliente.Visible = true;
            this.colidcliente.VisibleIndex = 0;
            this.colidcliente.Width = 51;
            // 
            // colidcliente2
            // 
            this.colidcliente2.FieldName = "idcliente2";
            this.colidcliente2.Name = "colidcliente2";
            // 
            // colnombre1
            // 
            this.colnombre1.AppearanceHeader.Options.UseTextOptions = true;
            this.colnombre1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colnombre1.Caption = "Nombre";
            this.colnombre1.FieldName = "nombre1";
            this.colnombre1.Name = "colnombre1";
            this.colnombre1.OptionsColumn.ReadOnly = true;
            this.colnombre1.Visible = true;
            this.colnombre1.VisibleIndex = 1;
            this.colnombre1.Width = 125;
            // 
            // colnombre2
            // 
            this.colnombre2.AppearanceHeader.Options.UseTextOptions = true;
            this.colnombre2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colnombre2.Caption = "Seg. Nombre";
            this.colnombre2.FieldName = "nombre2";
            this.colnombre2.Name = "colnombre2";
            this.colnombre2.OptionsColumn.ReadOnly = true;
            this.colnombre2.Visible = true;
            this.colnombre2.VisibleIndex = 2;
            this.colnombre2.Width = 125;
            // 
            // colappaterno
            // 
            this.colappaterno.AppearanceHeader.Options.UseTextOptions = true;
            this.colappaterno.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colappaterno.Caption = "Ap. Paterno";
            this.colappaterno.FieldName = "appaterno";
            this.colappaterno.Name = "colappaterno";
            this.colappaterno.OptionsColumn.ReadOnly = true;
            this.colappaterno.Visible = true;
            this.colappaterno.VisibleIndex = 3;
            this.colappaterno.Width = 125;
            // 
            // colapmaterno
            // 
            this.colapmaterno.AppearanceHeader.Options.UseTextOptions = true;
            this.colapmaterno.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colapmaterno.Caption = "Ap. Materno";
            this.colapmaterno.FieldName = "apmaterno";
            this.colapmaterno.Name = "colapmaterno";
            this.colapmaterno.OptionsColumn.ReadOnly = true;
            this.colapmaterno.Visible = true;
            this.colapmaterno.VisibleIndex = 4;
            this.colapmaterno.Width = 125;
            // 
            // colidentificacion
            // 
            this.colidentificacion.AppearanceHeader.Options.UseTextOptions = true;
            this.colidentificacion.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colidentificacion.Caption = "Identificación";
            this.colidentificacion.ColumnEdit = this.repositoryItemLookUpEdit1;
            this.colidentificacion.FieldName = "identificacion";
            this.colidentificacion.Name = "colidentificacion";
            this.colidentificacion.OptionsColumn.ReadOnly = true;
            this.colidentificacion.Width = 119;
            // 
            // repositoryItemLookUpEdit1
            // 
            this.repositoryItemLookUpEdit1.AutoHeight = false;
            this.repositoryItemLookUpEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEdit1.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ididentificacion", "ididentificacion", 93, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("descripcion", "descripcion", 63, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("status", "status", 40, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("defecto", "defecto", 47, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ultimamodificacion", "ultimamodificacion", 96, DevExpress.Utils.FormatType.DateTime, "dd/MM/yyyy", false, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("idempresa", "idempresa", 59, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEdit1.DataSource = this.identificacionesBindingSource;
            this.repositoryItemLookUpEdit1.DisplayMember = "descripcion";
            this.repositoryItemLookUpEdit1.Name = "repositoryItemLookUpEdit1";
            this.repositoryItemLookUpEdit1.ReadOnly = true;
            this.repositoryItemLookUpEdit1.ValueMember = "ididentificacion";
            // 
            // identificacionesBindingSource
            // 
            this.identificacionesBindingSource.DataMember = "identificaciones";
            this.identificacionesBindingSource.DataSource = this.dsDatos;
            // 
            // dsDatos
            // 
            this.dsDatos.DataSetName = "dsDatos";
            this.dsDatos.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // colcalle
            // 
            this.colcalle.FieldName = "calle";
            this.colcalle.Name = "colcalle";
            this.colcalle.Visible = true;
            this.colcalle.VisibleIndex = 7;
            // 
            // colcolonia
            // 
            this.colcolonia.FieldName = "colonia";
            this.colcolonia.Name = "colcolonia";
            this.colcolonia.Visible = true;
            this.colcolonia.VisibleIndex = 8;
            // 
            // colcodpostal
            // 
            this.colcodpostal.FieldName = "codpostal";
            this.colcodpostal.Name = "colcodpostal";
            // 
            // colestado
            // 
            this.colestado.FieldName = "estado";
            this.colestado.Name = "colestado";
            // 
            // colmunicipio
            // 
            this.colmunicipio.FieldName = "municipio";
            this.colmunicipio.Name = "colmunicipio";
            // 
            // colnumidentificacion
            // 
            this.colnumidentificacion.AppearanceHeader.Options.UseTextOptions = true;
            this.colnumidentificacion.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colnumidentificacion.Caption = "Num. Identificación";
            this.colnumidentificacion.FieldName = "numidentificacion";
            this.colnumidentificacion.Name = "colnumidentificacion";
            this.colnumidentificacion.OptionsColumn.ReadOnly = true;
            this.colnumidentificacion.Width = 128;
            // 
            // colclaveelector
            // 
            this.colclaveelector.FieldName = "claveelector";
            this.colclaveelector.Name = "colclaveelector";
            // 
            // colserieife
            // 
            this.colserieife.FieldName = "serieife";
            this.colserieife.Name = "colserieife";
            // 
            // coltelefono
            // 
            this.coltelefono.AppearanceHeader.Options.UseTextOptions = true;
            this.coltelefono.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.coltelefono.Caption = "Teléfono";
            this.coltelefono.FieldName = "telefono";
            this.coltelefono.Name = "coltelefono";
            this.coltelefono.OptionsColumn.ReadOnly = true;
            this.coltelefono.Visible = true;
            this.coltelefono.VisibleIndex = 5;
            this.coltelefono.Width = 89;
            // 
            // colrfc
            // 
            this.colrfc.FieldName = "rfc";
            this.colrfc.Name = "colrfc";
            // 
            // colfoto
            // 
            this.colfoto.FieldName = "foto";
            this.colfoto.Name = "colfoto";
            // 
            // colmarketing
            // 
            this.colmarketing.FieldName = "marketing";
            this.colmarketing.Name = "colmarketing";
            // 
            // colstatus
            // 
            this.colstatus.AppearanceHeader.Options.UseTextOptions = true;
            this.colstatus.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colstatus.Caption = "Status";
            this.colstatus.ColumnEdit = this.repositoryItemCheckEdit1;
            this.colstatus.FieldName = "status";
            this.colstatus.Name = "colstatus";
            this.colstatus.OptionsColumn.ReadOnly = true;
            this.colstatus.Visible = true;
            this.colstatus.VisibleIndex = 6;
            this.colstatus.Width = 59;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            this.repositoryItemCheckEdit1.ReadOnly = true;
            this.repositoryItemCheckEdit1.ValueChecked = "S";
            this.repositoryItemCheckEdit1.ValueUnchecked = "N";
            // 
            // colalerta
            // 
            this.colalerta.FieldName = "alerta";
            this.colalerta.Name = "colalerta";
            // 
            // colidempresa
            // 
            this.colidempresa.FieldName = "idempresa";
            this.colidempresa.Name = "colidempresa";
            // 
            // colemail
            // 
            this.colemail.FieldName = "email";
            this.colemail.Name = "colemail";
            // 
            // colfecha
            // 
            this.colfecha.FieldName = "fecha";
            this.colfecha.Name = "colfecha";
            // 
            // colempleo
            // 
            this.colempleo.FieldName = "empleo";
            this.colempleo.Name = "colempleo";
            // 
            // colfotonombre
            // 
            this.colfotonombre.FieldName = "fotonombre";
            this.colfotonombre.Name = "colfotonombre";
            // 
            // colultimamodificacion
            // 
            this.colultimamodificacion.FieldName = "ultimamodificacion";
            this.colultimamodificacion.Name = "colultimamodificacion";
            // 
            // coldefaulindicador
            // 
            this.coldefaulindicador.FieldName = "defaulindicador";
            this.coldefaulindicador.Name = "coldefaulindicador";
            // 
            // colusuario
            // 
            this.colusuario.FieldName = "usuario";
            this.colusuario.Name = "colusuario";
            // 
            // colcoloniaanterior
            // 
            this.colcoloniaanterior.FieldName = "coloniaanterior";
            this.colcoloniaanterior.Name = "colcoloniaanterior";
            // 
            // colcredencial1
            // 
            this.colcredencial1.FieldName = "credencial1";
            this.colcredencial1.Name = "colcredencial1";
            // 
            // colcredencial2
            // 
            this.colcredencial2.FieldName = "credencial2";
            this.colcredencial2.Name = "colcredencial2";
            // 
            // colavisoprivacidad
            // 
            this.colavisoprivacidad.FieldName = "avisoprivacidad";
            this.colavisoprivacidad.Name = "colavisoprivacidad";
            // 
            // coltipocliente
            // 
            this.coltipocliente.FieldName = "tipocliente";
            this.coltipocliente.Name = "coltipocliente";
            // 
            // colcredito
            // 
            this.colcredito.FieldName = "credito";
            this.colcredito.Name = "colcredito";
            // 
            // colnumdistribuidor
            // 
            this.colnumdistribuidor.FieldName = "numdistribuidor";
            this.colnumdistribuidor.Name = "colnumdistribuidor";
            // 
            // colfirma
            // 
            this.colfirma.FieldName = "firma";
            this.colfirma.Name = "colfirma";
            // 
            // gcClientes
            // 
            this.gcClientes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gcClientes.DataSource = this.clientesBindingSource;
            this.gcClientes.Location = new System.Drawing.Point(12, 12);
            this.gcClientes.MainView = this.gvClientes;
            this.gcClientes.Name = "gcClientes";
            this.gcClientes.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemLookUpEdit1,
            this.repositoryItemCheckEdit1});
            this.gcClientes.Size = new System.Drawing.Size(964, 433);
            this.gcClientes.TabIndex = 0;
            this.gcClientes.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvClientes});
            // 
            // clientesBindingSource
            // 
            this.clientesBindingSource.DataMember = "clientes";
            this.clientesBindingSource.DataSource = this.dsDatos;
            // 
            // clientesTableAdapter
            // 
            this.clientesTableAdapter.ClearBeforeFill = true;
            // 
            // btnModificar
            // 
            this.btnModificar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModificar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnModificar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnModificar.ImageOptions.Image")));
            this.btnModificar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnModificar.Location = new System.Drawing.Point(880, 451);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(96, 51);
            this.btnModificar.TabIndex = 4;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnNuevoCliente
            // 
            this.btnNuevoCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNuevoCliente.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnNuevoCliente.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnNuevoCliente.ImageOptions.Image")));
            this.btnNuevoCliente.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnNuevoCliente.Location = new System.Drawing.Point(778, 451);
            this.btnNuevoCliente.Name = "btnNuevoCliente";
            this.btnNuevoCliente.Size = new System.Drawing.Size(96, 51);
            this.btnNuevoCliente.TabIndex = 5;
            this.btnNuevoCliente.Text = "Nuevo";
            this.btnNuevoCliente.Click += new System.EventHandler(this.btnNuevoCliente_Click);
            // 
            // identificacionesTableAdapter
            // 
            this.identificacionesTableAdapter.ClearBeforeFill = true;
            // 
            // ListadoClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(988, 514);
            this.Controls.Add(this.btnNuevoCliente);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.gcClientes);
            this.MaximizeBox = false;
            this.Name = "ListadoClientes";
            this.Text = "Listado de Clientes";
            this.Load += new System.EventHandler(this.ListadoClientes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvClientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.identificacionesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcClientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.Views.Grid.GridView gvClientes;
        private DevExpress.XtraGrid.GridControl gcClientes;
        private dsDatos dsDatos;
        private System.Windows.Forms.BindingSource clientesBindingSource;
        private dsDatosTableAdapters.clientesTableAdapter clientesTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colidcliente;
        private DevExpress.XtraGrid.Columns.GridColumn colidcliente2;
        private DevExpress.XtraGrid.Columns.GridColumn colnombre1;
        private DevExpress.XtraGrid.Columns.GridColumn colnombre2;
        private DevExpress.XtraGrid.Columns.GridColumn colappaterno;
        private DevExpress.XtraGrid.Columns.GridColumn colapmaterno;
        private DevExpress.XtraGrid.Columns.GridColumn colidentificacion;
        private DevExpress.XtraGrid.Columns.GridColumn colcalle;
        private DevExpress.XtraGrid.Columns.GridColumn colcolonia;
        private DevExpress.XtraGrid.Columns.GridColumn colcodpostal;
        private DevExpress.XtraGrid.Columns.GridColumn colestado;
        private DevExpress.XtraGrid.Columns.GridColumn colmunicipio;
        private DevExpress.XtraGrid.Columns.GridColumn colnumidentificacion;
        private DevExpress.XtraGrid.Columns.GridColumn colclaveelector;
        private DevExpress.XtraGrid.Columns.GridColumn colserieife;
        private DevExpress.XtraGrid.Columns.GridColumn coltelefono;
        private DevExpress.XtraGrid.Columns.GridColumn colrfc;
        private DevExpress.XtraGrid.Columns.GridColumn colfoto;
        private DevExpress.XtraGrid.Columns.GridColumn colmarketing;
        private DevExpress.XtraGrid.Columns.GridColumn colstatus;
        private DevExpress.XtraGrid.Columns.GridColumn colalerta;
        private DevExpress.XtraGrid.Columns.GridColumn colidempresa;
        private DevExpress.XtraGrid.Columns.GridColumn colemail;
        private DevExpress.XtraGrid.Columns.GridColumn colfecha;
        private DevExpress.XtraGrid.Columns.GridColumn colempleo;
        private DevExpress.XtraGrid.Columns.GridColumn colfotonombre;
        private DevExpress.XtraGrid.Columns.GridColumn colultimamodificacion;
        private DevExpress.XtraGrid.Columns.GridColumn coldefaulindicador;
        private DevExpress.XtraGrid.Columns.GridColumn colusuario;
        private DevExpress.XtraGrid.Columns.GridColumn colcoloniaanterior;
        private DevExpress.XtraGrid.Columns.GridColumn colcredencial1;
        private DevExpress.XtraGrid.Columns.GridColumn colcredencial2;
        private DevExpress.XtraGrid.Columns.GridColumn colavisoprivacidad;
        private DevExpress.XtraGrid.Columns.GridColumn coltipocliente;
        private DevExpress.XtraGrid.Columns.GridColumn colcredito;
        private DevExpress.XtraGrid.Columns.GridColumn colnumdistribuidor;
        private DevExpress.XtraGrid.Columns.GridColumn colfirma;
        private DevExpress.XtraEditors.SimpleButton btnModificar;
        private DevExpress.XtraEditors.SimpleButton btnNuevoCliente;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private System.Windows.Forms.BindingSource identificacionesBindingSource;
        private dsDatosTableAdapters.identificacionesTableAdapter identificacionesTableAdapter;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
    }
}