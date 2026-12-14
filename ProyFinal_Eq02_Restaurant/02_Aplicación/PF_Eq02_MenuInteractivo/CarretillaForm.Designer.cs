using System.Drawing;
using System.Windows.Forms;
namespace PF_Eq02_MenuInteractivo
{
    partial class CarretillaForm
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
            this.gbxEncabezado = new System.Windows.Forms.GroupBox();
            this.lblDescEncabezado = new System.Windows.Forms.Label();
            this.CarretillaLogo = new System.Windows.Forms.PictureBox();
            this.lblNomRest = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.itemCarretilla1 = new PF_Eq02_MenuInteractivo.ItemCarretilla();
            this.itemCarretilla2 = new PF_Eq02_MenuInteractivo.ItemCarretilla();
            this.itemCarretilla3 = new PF_Eq02_MenuInteractivo.ItemCarretilla();
            this.btnACarretilla = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblNumTotal = new System.Windows.Forms.Label();
            this.raiz = new System.Windows.Forms.TableLayoutPanel();
            this.resumen = new System.Windows.Forms.TableLayoutPanel();
            this.pago = new System.Windows.Forms.ComboBox();
            this.acciones = new System.Windows.Forms.TableLayoutPanel();
            this.gbxEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CarretillaLogo)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.raiz.SuspendLayout();
            this.resumen.SuspendLayout();
            this.acciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbxEncabezado
            // 
            this.gbxEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(190)))));
            this.gbxEncabezado.Controls.Add(this.lblDescEncabezado);
            this.gbxEncabezado.Controls.Add(this.CarretillaLogo);
            this.gbxEncabezado.Controls.Add(this.lblNomRest);
            this.gbxEncabezado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbxEncabezado.Location = new System.Drawing.Point(15, 15);
            this.gbxEncabezado.Name = "gbxEncabezado";
            this.gbxEncabezado.Size = new System.Drawing.Size(532, 84);
            this.gbxEncabezado.TabIndex = 3;
            this.gbxEncabezado.TabStop = false;
            this.gbxEncabezado.Enter += new System.EventHandler(this.gbxEncabezado_Enter);
            // 
            // lblDescEncabezado
            // 
            this.lblDescEncabezado.AutoSize = true;
            this.lblDescEncabezado.Font = new System.Drawing.Font("Ink Free", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescEncabezado.Location = new System.Drawing.Point(94, 46);
            this.lblDescEncabezado.Name = "lblDescEncabezado";
            this.lblDescEncabezado.Size = new System.Drawing.Size(205, 21);
            this.lblDescEncabezado.TabIndex = 1;
            this.lblDescEncabezado.Text = "Menú digital - Mi pedido";
            this.lblDescEncabezado.Click += new System.EventHandler(this.lblDescEncabezado_Click);
            // 
            // CarretillaLogo
            // 
            this.CarretillaLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CarretillaLogo.Image = global::PF_Eq02_MenuInteractivo.Properties.Resources.SABOR_Y_GUSTO_LOGO;
            this.CarretillaLogo.Location = new System.Drawing.Point(6, 2);
            this.CarretillaLogo.Name = "CarretillaLogo";
            this.CarretillaLogo.Size = new System.Drawing.Size(78, 70);
            this.CarretillaLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.CarretillaLogo.TabIndex = 1;
            this.CarretillaLogo.TabStop = false;
            this.CarretillaLogo.Click += new System.EventHandler(this.CarretillaLogo_Click);
            // 
            // lblNomRest
            // 
            this.lblNomRest.AutoSize = true;
            this.lblNomRest.Font = new System.Drawing.Font("Script MT Bold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomRest.Location = new System.Drawing.Point(90, 2);
            this.lblNomRest.Name = "lblNomRest";
            this.lblNomRest.Size = new System.Drawing.Size(187, 37);
            this.lblNomRest.TabIndex = 0;
            this.lblNomRest.Text = "Sabor y Gusto";
            this.lblNomRest.Click += new System.EventHandler(this.lblNomRest_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(169)))));
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Controls.Add(this.itemCarretilla1);
            this.flowLayoutPanel1.Controls.Add(this.itemCarretilla2);
            this.flowLayoutPanel1.Controls.Add(this.itemCarretilla3);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(15, 105);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(532, 485);
            this.flowLayoutPanel1.TabIndex = 4;
            this.flowLayoutPanel1.WrapContents = false;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // itemCarretilla1
            // 
            this.itemCarretilla1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(224)))));
            this.itemCarretilla1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.itemCarretilla1.Location = new System.Drawing.Point(5, 5);
            this.itemCarretilla1.Margin = new System.Windows.Forms.Padding(5);
            this.itemCarretilla1.Name = "itemCarretilla1";
            this.itemCarretilla1.Padding = new System.Windows.Forms.Padding(2);
            this.itemCarretilla1.Size = new System.Drawing.Size(510, 112);
            this.itemCarretilla1.TabIndex = 0;
            this.itemCarretilla1.Load += new System.EventHandler(this.itemCarretilla1_Load);
            // 
            // itemCarretilla2
            // 
            this.itemCarretilla2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(224)))));
            this.itemCarretilla2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.itemCarretilla2.Location = new System.Drawing.Point(5, 127);
            this.itemCarretilla2.Margin = new System.Windows.Forms.Padding(5);
            this.itemCarretilla2.Name = "itemCarretilla2";
            this.itemCarretilla2.Padding = new System.Windows.Forms.Padding(2);
            this.itemCarretilla2.Size = new System.Drawing.Size(510, 112);
            this.itemCarretilla2.TabIndex = 1;
            this.itemCarretilla2.Load += new System.EventHandler(this.itemCarretilla2_Load);
            // 
            // itemCarretilla3
            // 
            this.itemCarretilla3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(224)))));
            this.itemCarretilla3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.itemCarretilla3.Location = new System.Drawing.Point(5, 249);
            this.itemCarretilla3.Margin = new System.Windows.Forms.Padding(5);
            this.itemCarretilla3.Name = "itemCarretilla3";
            this.itemCarretilla3.Padding = new System.Windows.Forms.Padding(2);
            this.itemCarretilla3.Size = new System.Drawing.Size(510, 112);
            this.itemCarretilla3.TabIndex = 2;
            this.itemCarretilla3.Load += new System.EventHandler(this.itemCarretilla3_Load);
            // 
            // btnACarretilla
            // 
            this.btnACarretilla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(180)))));
            this.btnACarretilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnACarretilla.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnACarretilla.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.btnACarretilla.Location = new System.Drawing.Point(269, 3);
            this.btnACarretilla.Name = "btnACarretilla";
            this.btnACarretilla.Size = new System.Drawing.Size(260, 36);
            this.btnACarretilla.TabIndex = 12;
            this.btnACarretilla.Text = "Confirmar pedido";
            this.btnACarretilla.UseVisualStyleBackColor = false;
            this.btnACarretilla.Click += new System.EventHandler(this.btnACarretilla_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button1.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.button1.Location = new System.Drawing.Point(3, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(260, 36);
            this.button1.TabIndex = 13;
            this.button1.Text = "Regresar al menú";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblTotal.Location = new System.Drawing.Point(294, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(73, 44);
            this.lblTotal.TabIndex = 14;
            this.lblTotal.Text = "Total: ";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotal.Click += new System.EventHandler(this.lblTotal_Click);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 44);
            this.label1.TabIndex = 15;
            this.label1.Text = "Método de pago | Mesa 1";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblNumTotal
            // 
            this.lblNumTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblNumTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNumTotal.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblNumTotal.Location = new System.Drawing.Point(373, 0);
            this.lblNumTotal.Name = "lblNumTotal";
            this.lblNumTotal.Size = new System.Drawing.Size(156, 44);
            this.lblNumTotal.TabIndex = 16;
            this.lblNumTotal.Text = "$0.00";
            this.lblNumTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNumTotal.Click += new System.EventHandler(this.lblNumTotal_Click);
            // 
            // raiz
            // 
            this.raiz.ColumnCount = 1;
            this.raiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.raiz.Controls.Add(this.gbxEncabezado, 0, 0);
            this.raiz.Controls.Add(this.flowLayoutPanel1, 0, 1);
            this.raiz.Controls.Add(this.resumen, 0, 2);
            this.raiz.Controls.Add(this.acciones, 0, 3);
            this.raiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this.raiz.Location = new System.Drawing.Point(0, 0);
            this.raiz.Name = "raiz";
            this.raiz.Padding = new System.Windows.Forms.Padding(12);
            this.raiz.RowCount = 4;
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.raiz.Size = new System.Drawing.Size(562, 703);
            this.raiz.TabIndex = 0;
            // 
            // resumen
            // 
            this.resumen.ColumnCount = 4;
            this.resumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27F));
            this.resumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.resumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.resumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.resumen.Controls.Add(this.label1, 0, 0);
            this.resumen.Controls.Add(this.lblTotal, 2, 0);
            this.resumen.Controls.Add(this.lblNumTotal, 3, 0);
            this.resumen.Controls.Add(this.pago, 1, 0);
            this.resumen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resumen.Location = new System.Drawing.Point(15, 596);
            this.resumen.Name = "resumen";
            this.resumen.RowCount = 1;
            this.resumen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.resumen.Size = new System.Drawing.Size(532, 44);
            this.resumen.TabIndex = 5;
            // 
            // pago
            // 
            this.pago.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.pago.Items.AddRange(new object[] {
            "Efectivo",
            "Tarjeta",
            "Transferencia"});
            this.pago.Location = new System.Drawing.Point(146, 3);
            this.pago.Name = "pago";
            this.pago.Size = new System.Drawing.Size(142, 24);
            this.pago.TabIndex = 17;
            this.pago.SelectedIndexChanged += new System.EventHandler(this.pago_SelectedIndexChanged);
            // 
            // acciones
            // 
            this.acciones.ColumnCount = 2;
            this.acciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.acciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.acciones.Controls.Add(this.button1, 0, 0);
            this.acciones.Controls.Add(this.btnACarretilla, 1, 0);
            this.acciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acciones.Location = new System.Drawing.Point(15, 646);
            this.acciones.Name = "acciones";
            this.acciones.RowCount = 1;
            this.acciones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.acciones.Size = new System.Drawing.Size(532, 42);
            this.acciones.TabIndex = 6;
            // 
            // CarretillaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(562, 703);
            this.Controls.Add(this.raiz);
            this.Name = "CarretillaForm";
            this.Text = "Carretilla";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CarretillaForm_FormClosed);
            this.Load += new System.EventHandler(this.CarretillaForm_Load);
            this.gbxEncabezado.ResumeLayout(false);
            this.gbxEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CarretillaLogo)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.raiz.ResumeLayout(false);
            this.resumen.ResumeLayout(false);
            this.acciones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbxEncabezado;
        private System.Windows.Forms.Label lblDescEncabezado;
        private System.Windows.Forms.Label lblNomRest;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnACarretilla;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblNumTotal;
        private ItemCarretilla itemCarretilla1;
        private ItemCarretilla itemCarretilla2;
        private ItemCarretilla itemCarretilla3;
        private System.Windows.Forms.PictureBox CarretillaLogo;
        private TableLayoutPanel raiz;
        private TableLayoutPanel resumen;
        private TableLayoutPanel acciones;
        private ComboBox pago;
    }
}