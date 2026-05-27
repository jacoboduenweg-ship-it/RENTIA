namespace ValesOro
{
    partial class Cajas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Cajas));
            this.gcCajas = new DevExpress.XtraGrid.GridControl();
            this.cajasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsDatos = new ValesOro.dsDatos();
            this.gvCajas = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colidempresa = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colidcaja = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colidsucursal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colnumcaja = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colconsboleta = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colstatuscaja = new DevExpress.XtraGrid.Columns.GridColumn();
            this.chkStatus = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colstatus = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsaldo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colultimamodificacion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colbobeda = new DevExpress.XtraGrid.Columns.GridColumn();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.btnCancelar = new DevExpress.XtraEditors.SimpleButton();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.cajasTableAdapter = new ValesOro.dsDatosTableAdapters.cajasTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.gcCajas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajasBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvCajas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gcCajas
            // 
            this.gcCajas.DataSource = this.cajasBindingSource;
            this.gcCajas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcCajas.Location = new System.Drawing.Point(2, 20);
            this.gcCajas.MainView = this.gvCajas;
            this.gcCajas.Name = "gcCajas";
            this.gcCajas.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.chkStatus});
            this.gcCajas.Size = new System.Drawing.Size(390, 175);
            this.gcCajas.TabIndex = 0;
            this.gcCajas.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvCajas});
            // 
            // cajasBindingSource
            // 
            this.cajasBindingSource.DataMember = "cajas";
            this.cajasBindingSource.DataSource = this.dsDatos;
            // 
            // dsDatos
            // 
            this.dsDatos.DataSetName = "dsDatos";
            this.dsDatos.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gvCajas
            // 
            this.gvCajas.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colidempresa,
            this.colidcaja,
            this.colidsucursal,
            this.colnumcaja,
            this.colconsboleta,
            this.colstatuscaja,
            this.colstatus,
            this.colsaldo,
            this.colultimamodificacion,
            this.colbobeda});
            this.gvCajas.GridControl = this.gcCajas;
            this.gvCajas.Name = "gvCajas";
            this.gvCajas.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.gvCajas.OptionsView.ShowGroupPanel = false;
            // 
            // colidempresa
            // 
            this.colidempresa.AppearanceHeader.Options.UseTextOptions = true;
            this.colidempresa.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colidempresa.FieldName = "idempresa";
            this.colidempresa.Name = "colidempresa";
            // 
            // colidcaja
            // 
            this.colidcaja.Caption = "ID";
            this.colidcaja.FieldName = "idcaja";
            this.colidcaja.Name = "colidcaja";
            // 
            // colidsucursal
            // 
            this.colidsucursal.FieldName = "idsucursal";
            this.colidsucursal.Name = "colidsucursal";
            // 
            // colnumcaja
            // 
            this.colnumcaja.AppearanceCell.Options.UseTextOptions = true;
            this.colnumcaja.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colnumcaja.AppearanceHeader.Options.UseTextOptions = true;
            this.colnumcaja.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colnumcaja.Caption = "NUM. CAJA";
            this.colnumcaja.FieldName = "numcaja";
            this.colnumcaja.Name = "colnumcaja";
            this.colnumcaja.Visible = true;
            this.colnumcaja.VisibleIndex = 0;
            // 
            // colconsboleta
            // 
            this.colconsboleta.FieldName = "consboleta";
            this.colconsboleta.Name = "colconsboleta";
            // 
            // colstatuscaja
            // 
            this.colstatuscaja.AppearanceCell.Options.UseTextOptions = true;
            this.colstatuscaja.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colstatuscaja.AppearanceHeader.Options.UseTextOptions = true;
            this.colstatuscaja.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colstatuscaja.Caption = "ESTATUS";
            this.colstatuscaja.ColumnEdit = this.chkStatus;
            this.colstatuscaja.FieldName = "statuscaja";
            this.colstatuscaja.Name = "colstatuscaja";
            this.colstatuscaja.Visible = true;
            this.colstatuscaja.VisibleIndex = 1;
            // 
            // chkStatus
            // 
            this.chkStatus.AutoHeight = false;
            this.chkStatus.Name = "chkStatus";
            this.chkStatus.ValueChecked = "S";
            this.chkStatus.ValueUnchecked = "N";
            // 
            // colstatus
            // 
            this.colstatus.FieldName = "status";
            this.colstatus.Name = "colstatus";
            // 
            // colsaldo
            // 
            this.colsaldo.AppearanceHeader.Options.UseTextOptions = true;
            this.colsaldo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colsaldo.Caption = "SALDO";
            this.colsaldo.DisplayFormat.FormatString = "c";
            this.colsaldo.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colsaldo.FieldName = "saldo";
            this.colsaldo.Name = "colsaldo";
            this.colsaldo.Visible = true;
            this.colsaldo.VisibleIndex = 2;
            // 
            // colultimamodificacion
            // 
            this.colultimamodificacion.FieldName = "ultimamodificacion";
            this.colultimamodificacion.Name = "colultimamodificacion";
            // 
            // colbobeda
            // 
            this.colbobeda.AppearanceCell.Options.UseTextOptions = true;
            this.colbobeda.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colbobeda.Caption = "BOVEDA";
            this.colbobeda.FieldName = "bobeda";
            this.colbobeda.Name = "colbobeda";
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.gcCajas);
            this.groupControl1.Location = new System.Drawing.Point(12, 12);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(394, 197);
            this.groupControl1.TabIndex = 1;
            this.groupControl1.Text = "CAJAS";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelar.Image")));
            this.btnCancelar.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnCancelar.Location = new System.Drawing.Point(208, 215);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(96, 51);
            this.btnCancelar.TabIndex = 11;
            this.btnCancelar.Text = "Eliminar";
            // 
            // btnGuardar
            // 
            this.btnGuardar.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.Image")));
            this.btnGuardar.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(310, 215);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(96, 51);
            this.btnGuardar.TabIndex = 10;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // cajasTableAdapter
            // 
            this.cajasTableAdapter.ClearBeforeFill = true;
            // 
            // Cajas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(419, 277);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.groupControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Cajas";
            this.Text = "Cajas";
            this.Load += new System.EventHandler(this.Cajas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gcCajas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajasBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvCajas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gcCajas;
        private DevExpress.XtraGrid.Views.Grid.GridView gvCajas;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.SimpleButton btnCancelar;
        private DevExpress.XtraEditors.SimpleButton btnGuardar;
        private dsDatos dsDatos;
        private System.Windows.Forms.BindingSource cajasBindingSource;
        private dsDatosTableAdapters.cajasTableAdapter cajasTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colidempresa;
        private DevExpress.XtraGrid.Columns.GridColumn colidcaja;
        private DevExpress.XtraGrid.Columns.GridColumn colidsucursal;
        private DevExpress.XtraGrid.Columns.GridColumn colnumcaja;
        private DevExpress.XtraGrid.Columns.GridColumn colconsboleta;
        private DevExpress.XtraGrid.Columns.GridColumn colstatuscaja;
        private DevExpress.XtraGrid.Columns.GridColumn colstatus;
        private DevExpress.XtraGrid.Columns.GridColumn colsaldo;
        private DevExpress.XtraGrid.Columns.GridColumn colultimamodificacion;
        private DevExpress.XtraGrid.Columns.GridColumn colbobeda;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit chkStatus;
    }
}