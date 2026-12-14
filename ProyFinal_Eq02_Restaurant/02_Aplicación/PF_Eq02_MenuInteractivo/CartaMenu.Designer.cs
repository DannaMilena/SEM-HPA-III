namespace PF_Eq02_MenuInteractivo
{
    partial class CartaMenu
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartaMenu));
            this.pbxItem = new System.Windows.Forms.PictureBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.pbxDieta = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbxItem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxDieta)).BeginInit();
            this.SuspendLayout();
            // 
            // pbxItem
            // 
            this.pbxItem.Dock = System.Windows.Forms.DockStyle.None;
            this.pbxItem.Image = ((System.Drawing.Image)(resources.GetObject("pbxItem.Image")));
            this.pbxItem.Location = new System.Drawing.Point(8, 8);
            this.pbxItem.Name = "pbxItem";
            this.pbxItem.Size = new System.Drawing.Size(235, 120);
            this.pbxItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbxItem.TabIndex = 0;
            this.pbxItem.TabStop = false;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAgregar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.btnAgregar.Location = new System.Drawing.Point(8, 311);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(235, 36);
            this.btnAgregar.TabIndex = 4;
            this.btnAgregar.Text = "+ Agregar";
            this.btnAgregar.UseVisualStyleBackColor = false;
            // 
            // pbxDieta
            // 
            this.pbxDieta.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pbxDieta.Image = ((System.Drawing.Image)(resources.GetObject("pbxDieta.Image")));
            this.pbxDieta.Location = new System.Drawing.Point(124, 81);
            this.pbxDieta.Name = "pbxDieta";
            this.pbxDieta.Size = new System.Drawing.Size(21, 21);
            this.pbxDieta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxDieta.TabIndex = 5;
            this.pbxDieta.TabStop = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblTitulo.Location = new System.Drawing.Point(8, 135);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(235, 42);
            this.lblTitulo.TabIndex = 6;
            this.lblTitulo.Text = "Nombre del producto";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = false;
            this.lblPrecio.BackColor = System.Drawing.Color.Transparent;
            this.lblPrecio.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(99,55,28);
            this.lblPrecio.Location = new System.Drawing.Point(8, 274);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(235, 32);
            this.lblPrecio.TabIndex = 7;
            this.lblPrecio.Text = "$0.00";
            // 
            // label2
            // 
            this.label2.AutoSize = false;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.label2.Location = new System.Drawing.Point(8, 181);
            this.label2.MaximumSize = System.Drawing.Size.Empty;
            this.label2.MinimumSize = System.Drawing.Size.Empty;
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(235, 88);
            this.label2.TabIndex = 8;
            this.label2.Text = "Entrada | 190 kcal\nIngredientes: descripción\nDietas: clasificación";
            // 
            // CartaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(255, 240, 224);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pbxDieta);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.pbxItem);
            this.Name = "CartaMenu";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.Size = new System.Drawing.Size(255, 365);
            ((System.ComponentModel.ISupportInitialize)(this.pbxItem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxDieta)).EndInit();
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(7);
            this.pbxDieta.Visible = false;
            this.pbxItem.BackColor = System.Drawing.Color.FromArgb(247,222,200);
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(253,213,222);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbxItem;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.PictureBox pbxDieta;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label label2;
    }
}
