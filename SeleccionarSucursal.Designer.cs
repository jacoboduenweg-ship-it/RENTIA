namespace ValesOro
{
    partial class SeleccionarSucursal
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
            this.lbSucursales = new DevExpress.XtraEditors.ListBoxControl();
            this.dsDatos = new ValesOro.dsDatos();
            this.vsucursalesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.v_sucursalesTableAdapter = new ValesOro.dsDatosTableAdapters.v_sucursalesTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.lbSucursales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vsucursalesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // lbSucursales
            // 
            this.lbSucursales.DataSource = this.vsucursalesBindingSource;
            this.lbSucursales.DisplayMember = "descripcionsucursal";
            this.lbSucursales.Location = new System.Drawing.Point(13, 13);
            this.lbSucursales.Name = "lbSucursales";
            this.lbSucursales.Size = new System.Drawing.Size(290, 212);
            this.lbSucursales.TabIndex = 0;
            this.lbSucursales.ValueMember = "idsucursal";
            this.lbSucursales.DoubleClick += new System.EventHandler(this.lbSucursales_DoubleClick);
            // 
            // dsDatos
            // 
            this.dsDatos.DataSetName = "dsDatos";
            this.dsDatos.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // vsucursalesBindingSource
            // 
            this.vsucursalesBindingSource.DataMember = "v_sucursales";
            this.vsucursalesBindingSource.DataSource = this.dsDatos;
            // 
            // v_sucursalesTableAdapter
            // 
            this.v_sucursalesTableAdapter.ClearBeforeFill = true;
            // 
            // SeleccionarSucursal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(315, 236);
            this.Controls.Add(this.lbSucursales);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SeleccionarSucursal";
            this.ShowIcon = false;
            this.Text = "SeleccionarSucursal";
            this.Load += new System.EventHandler(this.SeleccionarSucursal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lbSucursales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vsucursalesBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.ListBoxControl lbSucursales;
        private dsDatos dsDatos;
        private System.Windows.Forms.BindingSource vsucursalesBindingSource;
        private dsDatosTableAdapters.v_sucursalesTableAdapter v_sucursalesTableAdapter;
    }
}