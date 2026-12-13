using System.Drawing;
using System.Windows.Forms;
namespace PF_Eq02_MenuInteractivo
{
    partial class CocinaForm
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
            this.gbxEncabezado = new System.Windows.Forms.GroupBox();
            this.lblDescEncabezado = new System.Windows.Forms.Label();
            this.lblNomRest = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.idOrden = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.verOrden = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idMesa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ordenLista = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnRetornar = new System.Windows.Forms.Button();
            this.gbxEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gbxEncabezado
            // 
            this.gbxEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.gbxEncabezado.Controls.Add(this.lblDescEncabezado);
            this.gbxEncabezado.Controls.Add(this.lblNomRest);
            this.gbxEncabezado.Location = new System.Drawing.Point(32, 12);
            this.gbxEncabezado.Name = "gbxEncabezado";
            this.gbxEncabezado.Size = new System.Drawing.Size(499, 77);
            this.gbxEncabezado.TabIndex = 3;
            this.gbxEncabezado.TabStop = false;
            this.gbxEncabezado.Enter += new System.EventHandler(this.gbxEncabezado_Enter);
            // 
            // lblDescEncabezado
            // 
            this.lblDescEncabezado.AutoSize = true;
            this.lblDescEncabezado.Font = new System.Drawing.Font("Ink Free", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescEncabezado.Location = new System.Drawing.Point(26, 58);
            this.lblDescEncabezado.Name = "lblDescEncabezado";
            this.lblDescEncabezado.Size = new System.Drawing.Size(256, 21);
            this.lblDescEncabezado.TabIndex = 1;
            this.lblDescEncabezado.Text = "Lista de órdenes por preparar";
            this.lblDescEncabezado.Click += new System.EventHandler(this.lblDescEncabezado_Click);
            // 
            // lblNomRest
            // 
            this.lblNomRest.AutoSize = true;
            this.lblNomRest.Font = new System.Drawing.Font("Script MT Bold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomRest.Location = new System.Drawing.Point(22, 13);
            this.lblNomRest.Name = "lblNomRest";
            this.lblNomRest.Size = new System.Drawing.Size(187, 37);
            this.lblNomRest.TabIndex = 0;
            this.lblNomRest.Text = "Sabor y Gusto";
            this.lblNomRest.Click += new System.EventHandler(this.lblNomRest_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(235)))), ((int)(((byte)(210)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.HotPink;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.HotPink;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Location = new System.Drawing.Point(33, 124);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(498, 464);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // idOrden
            // 
            this.idOrden.HeaderText = "Número de orden";
            this.idOrden.MinimumWidth = 6;
            this.idOrden.Name = "idOrden";
            this.idOrden.ReadOnly = true;
            this.idOrden.Width = 72;
            // 
            // verOrden
            // 
            this.verOrden.HeaderText = "Orden";
            this.verOrden.MinimumWidth = 6;
            this.verOrden.Name = "verOrden";
            this.verOrden.ReadOnly = true;
            this.verOrden.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.verOrden.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.verOrden.Width = 130;
            // 
            // idMesa
            // 
            this.idMesa.HeaderText = "Número de mesa";
            this.idMesa.MinimumWidth = 6;
            this.idMesa.Name = "idMesa";
            this.idMesa.ReadOnly = true;
            this.idMesa.Width = 72;
            // 
            // ordenLista
            // 
            this.ordenLista.HeaderText = "Marcar orden como lista";
            this.ordenLista.MinimumWidth = 6;
            this.ordenLista.Name = "ordenLista";
            this.ordenLista.ReadOnly = true;
            this.ordenLista.Width = 97;
            // 
            // btnRetornar
            // 
            this.btnRetornar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.btnRetornar.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetornar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.btnRetornar.Location = new System.Drawing.Point(220, 624);
            this.btnRetornar.Name = "btnRetornar";
            this.btnRetornar.Size = new System.Drawing.Size(118, 41);
            this.btnRetornar.TabIndex = 5;
            this.btnRetornar.Text = "Regresar";
            this.btnRetornar.UseVisualStyleBackColor = false;
            this.btnRetornar.Click += new System.EventHandler(this.btnRetornar_Click);
            // 
            // CocinaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(562, 703);
            this.Controls.Add(this.btnRetornar);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.gbxEncabezado);
            this.Name = "CocinaForm";
            this.Text = "CocinaForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CocinaForm_FormClosed);
            this.Load += new System.EventHandler(this.CocinaForm_Load);
            this.gbxEncabezado.ResumeLayout(false);
            this.gbxEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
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
            this.colPedido.Name = "colPedido";
            this.colPedido.Name = "Pedido";
            this.colPedido.HeaderText = "Pedido";
            this.colMesa = new DataGridViewTextBoxColumn();
            this.colMesa.Name = "colMesa";
            this.colMesa.Name = "Mesa";
            this.colMesa.HeaderText = "Mesa";
            this.colHora = new DataGridViewTextBoxColumn();
            this.colHora.Name = "colHora";
            this.colHora.Name = "Hora";
            this.colHora.HeaderText = "Hora";
            this.colDetalle = new DataGridViewButtonColumn();
            this.colDetalle.Name = "colDetalle";
            this.colDetalle.Name = "Detalle";
            this.colDetalle.HeaderText = "Orden";
            this.colDetalle.Text = "Ver";
            this.colDetalle.UseColumnTextForButtonValue = true;
            this.colAvanzar = new DataGridViewButtonColumn();
            this.colAvanzar.Name = "colAvanzar";
            this.colAvanzar.Name = "Avanzar";
            this.colAvanzar.HeaderText = "Acción";
            this.colAvanzar.FillWeight = 150F;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] {this.colPedido, this.colMesa, this.colHora, this.colDetalle, this.colAvanzar});

            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbxEncabezado;
        private System.Windows.Forms.Label lblDescEncabezado;
        private System.Windows.Forms.Label lblNomRest;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnRetornar;
        private System.Windows.Forms.DataGridViewTextBoxColumn idOrden;
        private System.Windows.Forms.DataGridViewTextBoxColumn verOrden;
        private System.Windows.Forms.DataGridViewTextBoxColumn idMesa;
        private System.Windows.Forms.DataGridViewButtonColumn ordenLista;
        private DataGridViewTextBoxColumn colPedido;
        private DataGridViewTextBoxColumn colMesa;
        private DataGridViewTextBoxColumn colHora;
        private DataGridViewButtonColumn colDetalle;
        private DataGridViewButtonColumn colAvanzar;
    }
}