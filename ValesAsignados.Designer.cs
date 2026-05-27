namespace ValesOro
{
    partial class ValesAsignados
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
            this.listdist = new System.Windows.Forms.ListBox();
            this.dgvfolios = new System.Windows.Forms.DataGridView();
            this.dgv2 = new System.Windows.Forms.DataGridView();
            this.folio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Fecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfolios)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv2)).BeginInit();
            this.SuspendLayout();
            // 
            // listdist
            // 
            this.listdist.Dock = System.Windows.Forms.DockStyle.Left;
            this.listdist.FormattingEnabled = true;
            this.listdist.Location = new System.Drawing.Point(0, 0);
            this.listdist.Name = "listdist";
            this.listdist.Size = new System.Drawing.Size(227, 450);
            this.listdist.TabIndex = 1;
            this.listdist.SelectedValueChanged += new System.EventHandler(this.Listdist_SelectedValueChanged);
            // 
            // dgvfolios
            // 
            this.dgvfolios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvfolios.Location = new System.Drawing.Point(295, 223);
            this.dgvfolios.Name = "dgvfolios";
            this.dgvfolios.Size = new System.Drawing.Size(115, 102);
            this.dgvfolios.TabIndex = 4;
            this.dgvfolios.Visible = false;
            // 
            // dgv2
            // 
            this.dgv2.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgv2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.folio,
            this.Fecha});
            this.dgv2.GridColor = System.Drawing.SystemColors.ControlLight;
            this.dgv2.Location = new System.Drawing.Point(233, 0);
            this.dgv2.Name = "dgv2";
            this.dgv2.Size = new System.Drawing.Size(238, 450);
            this.dgv2.TabIndex = 5;
            // 
            // folio
            // 
            this.folio.HeaderText = "Folio";
            this.folio.Name = "folio";
            this.folio.ReadOnly = true;
            // 
            // Fecha
            // 
            this.Fecha.HeaderText = "Fecha";
            this.Fecha.Name = "Fecha";
            this.Fecha.ReadOnly = true;
            // 
            // ValesAsignados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(476, 450);
            this.Controls.Add(this.dgv2);
            this.Controls.Add(this.dgvfolios);
            this.Controls.Add(this.listdist);
            this.Name = "ValesAsignados";
            this.Text = "ValesAsignados";
            this.Load += new System.EventHandler(this.ValesAsignados_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvfolios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListBox listdist;
        private System.Windows.Forms.DataGridView dgvfolios;
        private System.Windows.Forms.DataGridView dgv2;
        private System.Windows.Forms.DataGridViewTextBoxColumn folio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fecha;
    }
}