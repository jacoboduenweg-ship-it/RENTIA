using DevExpress.XtraEditors;

namespace ValesOro
{
    partial class AsignarVales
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AsignarVales));
            this.cbbDistribuidoras = new DevExpress.XtraEditors.LookUpEdit();
            this.vlistadistribuidoresBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsDatos = new ValesOro.dsDatos();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.v_listadistribuidoresTableAdapter = new ValesOro.dsDatosTableAdapters.v_listadistribuidoresTableAdapter();
            this.txtFolioFinal = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.txtFolioInicial = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.btnGuardar = new DevExpress.XtraEditors.SimpleButton();
            this.chkUnFolio = new DevExpress.XtraEditors.CheckEdit();
            this.prgAsignacionVales = new DevExpress.XtraEditors.ProgressBarControl();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.cbbDistribuidoras.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vlistadistribuidoresBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioFinal.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioInicial.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUnFolio.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.prgAsignacionVales.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbDistribuidoras
            // 
            this.cbbDistribuidoras.Location = new System.Drawing.Point(90, 9);
            this.cbbDistribuidoras.Name = "cbbDistribuidoras";
            this.cbbDistribuidoras.Properties.AutoSearchColumnIndex = 1;
            this.cbbDistribuidoras.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbDistribuidoras.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("idcliente", "idcliente", 20, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("numdistribuidor", "Num. Distribuidor", 20, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("nombre", "Nombre", 200, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.cbbDistribuidoras.Properties.DataSource = this.vlistadistribuidoresBindingSource;
            this.cbbDistribuidoras.Properties.DisplayMember = "nombre";
            this.cbbDistribuidoras.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            this.cbbDistribuidoras.Properties.SortColumnIndex = 1;
            this.cbbDistribuidoras.Properties.ValueMember = "idcliente";
            this.cbbDistribuidoras.Size = new System.Drawing.Size(369, 20);
            this.cbbDistribuidoras.TabIndex = 0;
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
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(12, 12);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(72, 13);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "Distribuidor(a):";
            // 
            // v_listadistribuidoresTableAdapter
            // 
            this.v_listadistribuidoresTableAdapter.ClearBeforeFill = true;
            // 
            // txtFolioFinal
            // 
            this.txtFolioFinal.Location = new System.Drawing.Point(359, 35);
            this.txtFolioFinal.Name = "txtFolioFinal";
            this.txtFolioFinal.Properties.Mask.EditMask = "n0";
            this.txtFolioFinal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtFolioFinal.Size = new System.Drawing.Size(100, 20);
            this.txtFolioFinal.TabIndex = 3;
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(288, 38);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(51, 13);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "Folio Final:";
            // 
            // txtFolioInicial
            // 
            this.txtFolioInicial.Location = new System.Drawing.Point(90, 35);
            this.txtFolioInicial.Name = "txtFolioInicial";
            this.txtFolioInicial.Properties.Mask.EditMask = "n0";
            this.txtFolioInicial.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtFolioInicial.Size = new System.Drawing.Size(100, 20);
            this.txtFolioInicial.TabIndex = 1;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(12, 38);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(56, 13);
            this.labelControl2.TabIndex = 0;
            this.labelControl2.Text = "Folio Inicial:";
            // 
            // btnGuardar
            // 
            this.btnGuardar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnGuardar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.ImageOptions.Image")));
            this.btnGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(242, 61);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(96, 51);
            this.btnGuardar.TabIndex = 3;
            this.btnGuardar.Text = "Asignar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // chkUnFolio
            // 
            this.chkUnFolio.Location = new System.Drawing.Point(12, 77);
            this.chkUnFolio.Name = "chkUnFolio";
            this.chkUnFolio.Properties.Caption = "Un solo folio";
            this.chkUnFolio.Size = new System.Drawing.Size(129, 19);
            this.chkUnFolio.TabIndex = 6;
            this.chkUnFolio.CheckedChanged += new System.EventHandler(this.chkUnFolio_CheckedChanged_1);
            // 
            // prgAsignacionVales
            // 
            this.prgAsignacionVales.Location = new System.Drawing.Point(12, 124);
            this.prgAsignacionVales.Name = "prgAsignacionVales";
            this.prgAsignacionVales.Properties.ShowTitle = true;
            this.prgAsignacionVales.Properties.Step = 1;
            this.prgAsignacionVales.Size = new System.Drawing.Size(447, 18);
            this.prgAsignacionVales.TabIndex = 7;
            // 
            // simpleButton1
            // 
            this.simpleButton1.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.simpleButton1.Location = new System.Drawing.Point(344, 61);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(115, 51);
            this.simpleButton1.TabIndex = 8;
            this.simpleButton1.Text = "Dar de Baja";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // AsignarVales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(471, 154);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.prgAsignacionVales);
            this.Controls.Add(this.txtFolioFinal);
            this.Controls.Add(this.chkUnFolio);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtFolioInicial);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.cbbDistribuidoras);
            this.Controls.Add(this.labelControl2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AsignarVales";
            this.ShowIcon = false;
            this.Text = "Asignar Vales";
            this.Load += new System.EventHandler(this.AsignarVales_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbDistribuidoras.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vlistadistribuidoresBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioFinal.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFolioInicial.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUnFolio.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.prgAsignacionVales.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LookUpEdit cbbDistribuidoras;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private dsDatos dsDatos;
        private System.Windows.Forms.BindingSource vlistadistribuidoresBindingSource;
        private dsDatosTableAdapters.v_listadistribuidoresTableAdapter v_listadistribuidoresTableAdapter;
        private LabelControl labelControl2;
        private SimpleButton btnGuardar;
        private TextEdit txtFolioInicial;
        private TextEdit txtFolioFinal;
        private LabelControl labelControl3;
        private DevExpress.XtraEditors.CheckEdit chkUnFolio;
        private ProgressBarControl prgAsignacionVales;
        private SimpleButton simpleButton1;
    }
}