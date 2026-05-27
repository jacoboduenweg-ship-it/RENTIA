namespace ValesOro
{
    partial class ConsultaSaldo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConsultaSaldo));
            this.GCsaldos = new DevExpress.XtraGrid.GridControl();
            this.gdSaldos = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnCancelar = new DevExpress.XtraEditors.SimpleButton();
            this.gcsaldos2 = new DevExpress.XtraGrid.GridControl();
            this.gdsaldos2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.GCsaldos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gdSaldos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcsaldos2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gdsaldos2)).BeginInit();
            this.SuspendLayout();
            // 
            // GCsaldos
            // 
            this.GCsaldos.Location = new System.Drawing.Point(12, 12);
            this.GCsaldos.MainView = this.gdSaldos;
            this.GCsaldos.Name = "GCsaldos";
            this.GCsaldos.Size = new System.Drawing.Size(385, 380);
            this.GCsaldos.TabIndex = 12;
            this.GCsaldos.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gdSaldos});
            this.GCsaldos.Visible = false;
            // 
            // gdSaldos
            // 
            this.gdSaldos.GridControl = this.GCsaldos;
            this.gdSaldos.Name = "gdSaldos";
            this.gdSaldos.OptionsBehavior.Editable = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelar.ImageOptions.Image")));
            this.btnCancelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnCancelar.Location = new System.Drawing.Point(418, 408);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 51);
            this.btnCancelar.TabIndex = 14;
            this.btnCancelar.Text = "OK";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // gcsaldos2
            // 
            this.gcsaldos2.Location = new System.Drawing.Point(11, 12);
            this.gcsaldos2.MainView = this.gdsaldos2;
            this.gcsaldos2.Name = "gcsaldos2";
            this.gcsaldos2.Size = new System.Drawing.Size(482, 380);
            this.gcsaldos2.TabIndex = 15;
            this.gcsaldos2.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gdsaldos2});
            // 
            // gdsaldos2
            // 
            this.gdsaldos2.GridControl = this.gcsaldos2;
            this.gdsaldos2.Name = "gdsaldos2";
            this.gdsaldos2.OptionsBehavior.Editable = false;
            // 
            // ConsultaSaldo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(505, 471);
            this.Controls.Add(this.gcsaldos2);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.GCsaldos);
            this.Name = "ConsultaSaldo";
            this.Text = "ConsultaSaldo";
            this.Load += new System.EventHandler(this.ConsultaSaldo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GCsaldos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gdSaldos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcsaldos2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gdsaldos2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl GCsaldos;
        private DevExpress.XtraGrid.Views.Grid.GridView gdSaldos;
        private DevExpress.XtraEditors.SimpleButton btnCancelar;
        private DevExpress.XtraGrid.GridControl gcsaldos2;
        private DevExpress.XtraGrid.Views.Grid.GridView gdsaldos2;
    }
}