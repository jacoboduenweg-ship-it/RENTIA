namespace ValesOro
{
    partial class Colonias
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Colonias));
            this.gcColonias = new DevExpress.XtraGrid.GridControl();
            this.coloniasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsDatos = new ValesOro.dsDatos();
            this.gvColonias = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colidcolonia = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coldescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coltipo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cbbTipoColonia = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.colstatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.chkEstatus = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colidempresa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colultimamodificacion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.coloniasTableAdapter = new ValesOro.dsDatosTableAdapters.coloniasTableAdapter();
            this.btnBorrar = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.gcColonias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coloniasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvColonias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTipoColonia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkEstatus)).BeginInit();
            this.SuspendLayout();
            // 
            // gcColonias
            // 
            this.gcColonias.DataSource = this.coloniasBindingSource;
            this.gcColonias.Location = new System.Drawing.Point(12, 12);
            this.gcColonias.MainView = this.gvColonias;
            this.gcColonias.Name = "gcColonias";
            this.gcColonias.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.chkEstatus,
            this.cbbTipoColonia});
            this.gcColonias.Size = new System.Drawing.Size(479, 429);
            this.gcColonias.TabIndex = 0;
            this.gcColonias.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvColonias});
            // 
            // coloniasBindingSource
            // 
            this.coloniasBindingSource.DataMember = "colonias";
            this.coloniasBindingSource.DataSource = this.dsDatos;
            // 
            // dsDatos
            // 
            this.dsDatos.DataSetName = "dsDatos";
            this.dsDatos.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gvColonias
            // 
            this.gvColonias.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colidcolonia,
            this.coldescripcion,
            this.coltipo,
            this.colstatus,
            this.colidempresa,
            this.colultimamodificacion});
            this.gvColonias.GridControl = this.gcColonias;
            this.gvColonias.Name = "gvColonias";
            this.gvColonias.NewItemRowText = "Agregue nueva colonia";
            this.gvColonias.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True;
            this.gvColonias.OptionsView.EnableAppearanceOddRow = true;
            this.gvColonias.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.gvColonias.OptionsView.ShowGroupPanel = false;
            this.gvColonias.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.gvColonias_InitNewRow);
            // 
            // colidcolonia
            // 
            this.colidcolonia.FieldName = "idcolonia";
            this.colidcolonia.Name = "colidcolonia";
            this.colidcolonia.OptionsColumn.AllowFocus = false;
            this.colidcolonia.OptionsColumn.AllowMove = false;
            this.colidcolonia.Width = 30;
            // 
            // coldescripcion
            // 
            this.coldescripcion.Caption = "DESCRIPCIÓN";
            this.coldescripcion.FieldName = "descripcion";
            this.coldescripcion.Name = "coldescripcion";
            this.coldescripcion.Visible = true;
            this.coldescripcion.VisibleIndex = 0;
            this.coldescripcion.Width = 250;
            // 
            // coltipo
            // 
            this.coltipo.Caption = "TIPO";
            this.coltipo.ColumnEdit = this.cbbTipoColonia;
            this.coltipo.FieldName = "tipo";
            this.coltipo.Name = "coltipo";
            this.coltipo.Visible = true;
            this.coltipo.VisibleIndex = 1;
            this.coltipo.Width = 146;
            // 
            // cbbTipoColonia
            // 
            this.cbbTipoColonia.AutoHeight = false;
            this.cbbTipoColonia.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbTipoColonia.Items.AddRange(new object[] {
            "AMPL.",
            "BARRIO",
            "COL.",
            "DOM. CONOC.",
            "EJIDO",
            "FRACC.",
            "LOCALIDAD",
            "POBL.",
            "PREDIO",
            "PRIV."});
            this.cbbTipoColonia.Name = "cbbTipoColonia";
            // 
            // colstatus
            // 
            this.colstatus.Caption = "ESTATUS";
            this.colstatus.ColumnEdit = this.chkEstatus;
            this.colstatus.FieldName = "status";
            this.colstatus.Name = "colstatus";
            this.colstatus.Visible = true;
            this.colstatus.VisibleIndex = 2;
            this.colstatus.Width = 60;
            // 
            // chkEstatus
            // 
            this.chkEstatus.AllowGrayed = true;
            this.chkEstatus.AutoHeight = false;
            this.chkEstatus.Caption = "Estatus";
            this.chkEstatus.Name = "chkEstatus";
            this.chkEstatus.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked;
            this.chkEstatus.ValueChecked = "S";
            this.chkEstatus.ValueUnchecked = "N";
            // 
            // colidempresa
            // 
            this.colidempresa.FieldName = "idempresa";
            this.colidempresa.Name = "colidempresa";
            // 
            // colultimamodificacion
            // 
            this.colultimamodificacion.FieldName = "ultimamodificacion";
            this.colultimamodificacion.Name = "colultimamodificacion";
            // 
            // btnGuardar
            // 
            this.btnGuardar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnGuardar.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.Image")));
            this.btnGuardar.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(497, 333);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(96, 51);
            this.btnGuardar.TabIndex = 2;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // coloniasTableAdapter
            // 
            this.coloniasTableAdapter.ClearBeforeFill = true;
            // 
            // btnBorrar
            // 
            this.btnBorrar.Image = ((System.Drawing.Image)(resources.GetObject("btnBorrar.Image")));
            this.btnBorrar.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnBorrar.Location = new System.Drawing.Point(497, 390);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(96, 51);
            this.btnBorrar.TabIndex = 4;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // Colonias
            // 
            this.AcceptButton = this.btnGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(605, 453);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.gcColonias);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Colonias";
            this.ShowIcon = false;
            this.Text = "Colonias";
            this.Load += new System.EventHandler(this.Colonias_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gcColonias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coloniasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvColonias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTipoColonia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkEstatus)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gcColonias;
        private DevExpress.XtraGrid.Views.Grid.GridView gvColonias;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private dsDatos dsDatos;
        private System.Windows.Forms.BindingSource coloniasBindingSource;
        private dsDatosTableAdapters.coloniasTableAdapter coloniasTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colidcolonia;
        private DevExpress.XtraGrid.Columns.GridColumn coldescripcion;
        private DevExpress.XtraGrid.Columns.GridColumn coltipo;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox cbbTipoColonia;
        private DevExpress.XtraGrid.Columns.GridColumn colstatus;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit chkEstatus;
        private DevExpress.XtraGrid.Columns.GridColumn colidempresa;
        private DevExpress.XtraGrid.Columns.GridColumn colultimamodificacion;
        private DevExpress.XtraEditors.SimpleButton btnBorrar;
    }
}