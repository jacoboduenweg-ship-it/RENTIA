namespace ValesOro
{
    partial class Descuentos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Descuentos));
            this.sqlDataSource1 = new DevExpress.DataAccess.Sql.SqlDataSource(this.components);
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblinteres = new System.Windows.Forms.Label();
            this.lblcapital = new System.Windows.Forms.Label();
            this.lblcomision = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btncancelar = new DevExpress.XtraEditors.SimpleButton();
            this.btnaceptar = new DevExpress.XtraEditors.SimpleButton();
            this.gcdescuentos = new DevExpress.XtraGrid.GridControl();
            this.gvdesceuntos = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.gcdescuentos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvdesceuntos)).BeginInit();
            this.SuspendLayout();
            // 
            // sqlDataSource1
            // 
            this.sqlDataSource1.Name = "sqlDataSource1";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(161, 292);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 13);
            this.label6.TabIndex = 80;
            this.label6.Text = "Capital";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(161, 318);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 13);
            this.label5.TabIndex = 79;
            this.label5.Text = "Interes";
            // 
            // lblinteres
            // 
            this.lblinteres.AutoSize = true;
            this.lblinteres.Location = new System.Drawing.Point(232, 318);
            this.lblinteres.Name = "lblinteres";
            this.lblinteres.Size = new System.Drawing.Size(10, 13);
            this.lblinteres.TabIndex = 78;
            this.lblinteres.Text = " ";
            // 
            // lblcapital
            // 
            this.lblcapital.AutoSize = true;
            this.lblcapital.Location = new System.Drawing.Point(232, 292);
            this.lblcapital.Name = "lblcapital";
            this.lblcapital.Size = new System.Drawing.Size(10, 13);
            this.lblcapital.TabIndex = 77;
            this.lblcapital.Text = " ";
            // 
            // lblcomision
            // 
            this.lblcomision.AutoSize = true;
            this.lblcomision.Location = new System.Drawing.Point(232, 268);
            this.lblcomision.Name = "lblcomision";
            this.lblcomision.Size = new System.Drawing.Size(10, 13);
            this.lblcomision.TabIndex = 76;
            this.lblcomision.Text = " ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(161, 268);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 75;
            this.label1.Text = "Comision";
            // 
            // btncancelar
            // 
            this.btncancelar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btncancelar.ImageOptions.Image")));
            this.btncancelar.Location = new System.Drawing.Point(500, 255);
            this.btncancelar.Name = "btncancelar";
            this.btncancelar.Size = new System.Drawing.Size(116, 39);
            this.btncancelar.TabIndex = 72;
            this.btncancelar.Text = "Cancelar";
            // 
            // btnaceptar
            // 
            this.btnaceptar.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnaceptar.ImageOptions.Image")));
            this.btnaceptar.Location = new System.Drawing.Point(633, 255);
            this.btnaceptar.Name = "btnaceptar";
            this.btnaceptar.Size = new System.Drawing.Size(116, 39);
            this.btnaceptar.TabIndex = 71;
            this.btnaceptar.Text = "Aceptar";
            this.btnaceptar.Click += new System.EventHandler(this.btnaceptar_Click_1);
            // 
            // gcdescuentos
            // 
            this.gcdescuentos.Location = new System.Drawing.Point(12, 12);
            this.gcdescuentos.MainView = this.gvdesceuntos;
            this.gcdescuentos.Name = "gcdescuentos";
            this.gcdescuentos.Size = new System.Drawing.Size(737, 223);
            this.gcdescuentos.TabIndex = 70;
            this.gcdescuentos.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvdesceuntos});
            // 
            // gvdesceuntos
            // 
            this.gvdesceuntos.GridControl = this.gcdescuentos;
            this.gvdesceuntos.Name = "gvdesceuntos";
            // 
            // Descuentos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(764, 340);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblinteres);
            this.Controls.Add(this.lblcapital);
            this.Controls.Add(this.lblcomision);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btncancelar);
            this.Controls.Add(this.btnaceptar);
            this.Controls.Add(this.gcdescuentos);
            this.Name = "Descuentos";
            this.Text = "Descuentos";
            this.Load += new System.EventHandler(this.Descuentos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gcdescuentos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvdesceuntos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.DataAccess.Sql.SqlDataSource sqlDataSource1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblinteres;
        private System.Windows.Forms.Label lblcapital;
        private System.Windows.Forms.Label lblcomision;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.SimpleButton btncancelar;
        private DevExpress.XtraEditors.SimpleButton btnaceptar;
        private DevExpress.XtraGrid.GridControl gcdescuentos;
        private DevExpress.XtraGrid.Views.Grid.GridView gvdesceuntos;
    }
}