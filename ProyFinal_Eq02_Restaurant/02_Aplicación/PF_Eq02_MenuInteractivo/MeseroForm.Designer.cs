using System.Drawing;
using System.Windows.Forms;
namespace PF_Eq02_MenuInteractivo
{
    partial class MeseroForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();

            this.gbxEncabezado = new System.Windows.Forms.GroupBox();
            this.MeseroLogo = new System.Windows.Forms.PictureBox();
            this.lblDescEncabezado = new System.Windows.Forms.Label();
            this.lblNomRest = new System.Windows.Forms.Label();
            this.btnRetornar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gbxEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MeseroLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(238)))));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(235)))), ((int)(((byte)(210)))));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.HotPink;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.HotPink;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Location = new System.Drawing.Point(32, 119);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToFirstHeader;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.dataGridView1.Size = new System.Drawing.Size(498, 464);
            this.dataGridView1.TabIndex = 5;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // gbxEncabezado
            // 
            this.gbxEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(177)))));
            this.gbxEncabezado.Controls.Add(this.MeseroLogo);
            this.gbxEncabezado.Controls.Add(this.lblDescEncabezado);
            this.gbxEncabezado.Controls.Add(this.lblNomRest);
            this.gbxEncabezado.Location = new System.Drawing.Point(32, 12);
            this.gbxEncabezado.Name = "gbxEncabezado";
            this.gbxEncabezado.Size = new System.Drawing.Size(499, 77);
            this.gbxEncabezado.TabIndex = 6;
            this.gbxEncabezado.TabStop = false;
            this.gbxEncabezado.Enter += new System.EventHandler(this.gbxEncabezado_Enter);
            // 
            // MeseroLogo
            // 
            this.MeseroLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.MeseroLogo.Image = global::PF_Eq02_MenuInteractivo.Properties.Resources.SABOR_Y_GUSTO_LOGO;
            this.MeseroLogo.Location = new System.Drawing.Point(6, 4);
            this.MeseroLogo.Name = "MeseroLogo";
            this.MeseroLogo.Size = new System.Drawing.Size(74, 67);
            this.MeseroLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.MeseroLogo.TabIndex = 2;
            this.MeseroLogo.TabStop = false;
            this.MeseroLogo.Click += new System.EventHandler(this.MeseroLogo_Click);
            // 
            // lblDescEncabezado
            // 
            this.lblDescEncabezado.AutoSize = true;
            this.lblDescEncabezado.Font = new System.Drawing.Font("Ink Free", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescEncabezado.Location = new System.Drawing.Point(90, 55);
            this.lblDescEncabezado.Name = "lblDescEncabezado";
            this.lblDescEncabezado.Size = new System.Drawing.Size(255, 21);
            this.lblDescEncabezado.TabIndex = 1;
            this.lblDescEncabezado.Text = "Lista de órdenes por entregar";
            this.lblDescEncabezado.Click += new System.EventHandler(this.lblDescEncabezado_Click);
            // 
            // lblNomRest
            // 
            this.lblNomRest.AutoSize = true;
            this.lblNomRest.Font = new System.Drawing.Font("Script MT Bold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomRest.Location = new System.Drawing.Point(86, 11);
            this.lblNomRest.Name = "lblNomRest";
            this.lblNomRest.Size = new System.Drawing.Size(187, 37);
            this.lblNomRest.TabIndex = 0;
            this.lblNomRest.Text = "Sabor y Gusto";
            this.lblNomRest.Click += new System.EventHandler(this.lblNomRest_Click);
            // 
            // btnRetornar
            // 
            this.btnRetornar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.btnRetornar.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetornar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.btnRetornar.Location = new System.Drawing.Point(216, 625);
            this.btnRetornar.Name = "btnRetornar";
            this.btnRetornar.Size = new System.Drawing.Size(118, 41);
            this.btnRetornar.TabIndex = 7;
            this.btnRetornar.Text = "Regresar";
            this.btnRetornar.UseVisualStyleBackColor = false;
            this.btnRetornar.Click += new System.EventHandler(this.btnRetornar_Click);
            // 
            // MeseroForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(562, 703);
            this.Controls.Add(this.btnRetornar);
            this.Controls.Add(this.gbxEncabezado);
            this.Controls.Add(this.dataGridView1);
            this.Name = "MeseroForm";
            this.Text = "MeseroForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MeseroForm_FormClosed);
            this.Load += new System.EventHandler(this.MeseroForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gbxEncabezado.ResumeLayout(false);
            this.gbxEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MeseroLogo)).EndInit();
            this.ClientSize = new Size(860, 703);
            this.dataGridView1.Width = 796;
            this.dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dataGridView1.ScrollBars = ScrollBars.Both;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;
            this.colPedido = new DataGridViewTextBoxColumn();
            this.colPedido.Name = "Pedido";
            this.colPedido.HeaderText = "Pedido";
            this.colMesa = new DataGridViewTextBoxColumn();
            this.colMesa.Name = "Mesa";
            this.colMesa.HeaderText = "Mesa";
            this.colHora = new DataGridViewTextBoxColumn();
            this.colHora.Name = "Hora";
            this.colHora.HeaderText = "Hora";
            this.colEstado = new DataGridViewTextBoxColumn();
            this.colEstado.Name = "Estado";
            this.colEstado.HeaderText = "Estado";
            this.colTotal = new DataGridViewTextBoxColumn();
            this.colTotal.Name = "Total";
            this.colTotal.HeaderText = "Total";
            this.colPago = new DataGridViewTextBoxColumn();
            this.colPago.Name = "Pago";
            this.colPago.HeaderText = "Pago";
            this.colDetalle = new DataGridViewButtonColumn();
            this.colDetalle.Name = "Detalle";
            this.colDetalle.HeaderText = "Orden";
            this.colDetalle.Text = "Ver";
            this.colDetalle.UseColumnTextForButtonValue = true;
            this.colAvanzar = new DataGridViewButtonColumn();
            this.colAvanzar.Name = "Avanzar";
            this.colAvanzar.HeaderText = "Acción";
            this.colAvanzar.FillWeight = 150F;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] {this.colPedido, this.colMesa, this.colHora, this.colEstado, this.colTotal, this.colPago, this.colDetalle, this.colAvanzar});

            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox gbxEncabezado;
        private System.Windows.Forms.Label lblDescEncabezado;
        private System.Windows.Forms.Label lblNomRest;
        private System.Windows.Forms.Button btnRetornar;
        private System.Windows.Forms.PictureBox MeseroLogo;
        private DataGridViewTextBoxColumn colPedido;
        private DataGridViewTextBoxColumn colMesa;
        private DataGridViewTextBoxColumn colHora;
        private DataGridViewTextBoxColumn colEstado;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colPago;
        private DataGridViewButtonColumn colDetalle;
        private DataGridViewButtonColumn colAvanzar;
    }
}