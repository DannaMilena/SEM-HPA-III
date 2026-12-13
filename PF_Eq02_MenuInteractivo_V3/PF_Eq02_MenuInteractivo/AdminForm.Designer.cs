namespace PF_Eq02_MenuInteractivo
{
    partial class AdminForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnRetornar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.lblTituloEstaistica = new System.Windows.Forms.Label();
            this.lblganancias = new System.Windows.Forms.Label();
            this.pnlGananciasDiarias = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblGananciasdehoy = new System.Windows.Forms.Label();
            this.lblPresentacion = new System.Windows.Forms.Label();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlPlatosVendidos = new System.Windows.Forms.Panel();
            this.dgvPlatosVendidos = new System.Windows.Forms.DataGridView();
            this.ColPosicion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPlato = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlGrafica = new System.Windows.Forms.Panel();
            this.chartGanancias = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblTituloGrafica = new System.Windows.Forms.Label();
            this.pnlTotalMes = new System.Windows.Forms.Panel();
            this.lblTotalMes = new System.Windows.Forms.Label();
            this.lblTituloToalMes = new System.Windows.Forms.Label();
            this.btnPDF = new System.Windows.Forms.Button();
            this.pnlGananciasDiarias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlPlatosVendidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlatosVendidos)).BeginInit();
            this.pnlGrafica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartGanancias)).BeginInit();
            this.pnlTotalMes.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnRetornar
            // 
            this.btnRetornar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(222)))));
            this.btnRetornar.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetornar.ForeColor = System.Drawing.Color.White;
            this.btnRetornar.Location = new System.Drawing.Point(816, 503);
            this.btnRetornar.Margin = new System.Windows.Forms.Padding(4);
            this.btnRetornar.Name = "btnRetornar";
            this.btnRetornar.Size = new System.Drawing.Size(148, 90);
            this.btnRetornar.TabIndex = 6;
            this.btnRetornar.Text = "Regresar";
            this.btnRetornar.UseVisualStyleBackColor = false;
            this.btnRetornar.Click += new System.EventHandler(this.btnRetornar_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(123)))));
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Location = new System.Drawing.Point(816, 292);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(4);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(148, 83);
            this.btnActualizar.TabIndex = 7;
            this.btnActualizar.Text = "Actualizar Datos";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // lblTituloEstaistica
            // 
            this.lblTituloEstaistica.AutoSize = true;
            this.lblTituloEstaistica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.lblTituloEstaistica.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloEstaistica.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTituloEstaistica.Location = new System.Drawing.Point(376, 27);
            this.lblTituloEstaistica.Name = "lblTituloEstaistica";
            this.lblTituloEstaistica.Size = new System.Drawing.Size(287, 25);
            this.lblTituloEstaistica.TabIndex = 8;
            this.lblTituloEstaistica.Text = "PANEL DE ADMINISTRACIÓN";
            this.lblTituloEstaistica.Click += new System.EventHandler(this.lblTituloEstaistica_Click);
            // 
            // lblganancias
            // 
            this.lblganancias.AutoSize = true;
            this.lblganancias.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblganancias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblganancias.Location = new System.Drawing.Point(416, 52);
            this.lblganancias.Name = "lblganancias";
            this.lblganancias.Size = new System.Drawing.Size(214, 25);
            this.lblganancias.TabIndex = 9;
            this.lblganancias.Text = "Estadisticas y Reportes";
            this.lblganancias.Click += new System.EventHandler(this.lblganancias_Click);
            // 
            // pnlGananciasDiarias
            // 
            this.pnlGananciasDiarias.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGananciasDiarias.Controls.Add(this.label3);
            this.pnlGananciasDiarias.Controls.Add(this.label1);
            this.pnlGananciasDiarias.Controls.Add(this.lblGananciasdehoy);
            this.pnlGananciasDiarias.Location = new System.Drawing.Point(12, 119);
            this.pnlGananciasDiarias.Name = "pnlGananciasDiarias";
            this.pnlGananciasDiarias.Size = new System.Drawing.Size(265, 131);
            this.pnlGananciasDiarias.TabIndex = 10;
            this.pnlGananciasDiarias.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGananciasDiarias_Paint);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(-1, 91);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(265, 38);
            this.label3.TabIndex = 14;
            this.label3.Text = "Fecha actual";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Olive;
            this.label1.Location = new System.Drawing.Point(-1, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(265, 67);
            this.label1.TabIndex = 1;
            this.label1.Text = "B/.0.00";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblGananciasdehoy
            // 
            this.lblGananciasdehoy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.lblGananciasdehoy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGananciasdehoy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGananciasdehoy.ForeColor = System.Drawing.Color.White;
            this.lblGananciasdehoy.Location = new System.Drawing.Point(-1, 0);
            this.lblGananciasdehoy.Name = "lblGananciasdehoy";
            this.lblGananciasdehoy.Size = new System.Drawing.Size(264, 24);
            this.lblGananciasdehoy.TabIndex = 0;
            this.lblGananciasdehoy.Text = "Ingresos del día";
            this.lblGananciasdehoy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGananciasdehoy.Click += new System.EventHandler(this.lblGananciasdehoy_Click);
            // 
            // lblPresentacion
            // 
            this.lblPresentacion.AutoSize = true;
            this.lblPresentacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.lblPresentacion.Font = new System.Drawing.Font("Script MT Bold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPresentacion.Location = new System.Drawing.Point(124, 29);
            this.lblPresentacion.Name = "lblPresentacion";
            this.lblPresentacion.Size = new System.Drawing.Size(194, 37);
            this.lblPresentacion.TabIndex = 11;
            this.lblPresentacion.Text = "Sabor Y Gusto";
            this.lblPresentacion.Click += new System.EventHandler(this.lblPresentacion_Click);
            // 
            // pbLogo
            // 
            this.pbLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.pbLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbLogo.Image = global::PF_Eq02_MenuInteractivo.Properties.Resources.SABOR_Y_GUSTO_LOGO;
            this.pbLogo.Location = new System.Drawing.Point(3, 11);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(115, 83);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogo.TabIndex = 12;
            this.pbLogo.TabStop = false;
            this.pbLogo.Click += new System.EventHandler(this.pbLogo_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblPresentacion);
            this.panel1.Controls.Add(this.lblganancias);
            this.panel1.Controls.Add(this.pbLogo);
            this.panel1.Controls.Add(this.lblTituloEstaistica);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(987, 100);
            this.panel1.TabIndex = 13;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // pnlPlatosVendidos
            // 
            this.pnlPlatosVendidos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPlatosVendidos.Controls.Add(this.dgvPlatosVendidos);
            this.pnlPlatosVendidos.Controls.Add(this.label4);
            this.pnlPlatosVendidos.Location = new System.Drawing.Point(283, 120);
            this.pnlPlatosVendidos.Name = "pnlPlatosVendidos";
            this.pnlPlatosVendidos.Size = new System.Drawing.Size(398, 130);
            this.pnlPlatosVendidos.TabIndex = 14;
            this.pnlPlatosVendidos.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlPlatosVendidos_Paint);
            // 
            // dgvPlatosVendidos
            // 
            this.dgvPlatosVendidos.AllowUserToAddRows = false;
            this.dgvPlatosVendidos.AllowUserToDeleteRows = false;
            this.dgvPlatosVendidos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPlatosVendidos.BackgroundColor = System.Drawing.Color.White;
            this.dgvPlatosVendidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlatosVendidos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColPosicion,
            this.ColPlato,
            this.ColCantidad});
            this.dgvPlatosVendidos.Location = new System.Drawing.Point(-1, 23);
            this.dgvPlatosVendidos.Name = "dgvPlatosVendidos";
            this.dgvPlatosVendidos.ReadOnly = true;
            this.dgvPlatosVendidos.RowHeadersVisible = false;
            this.dgvPlatosVendidos.RowHeadersWidth = 51;
            this.dgvPlatosVendidos.RowTemplate.Height = 24;
            this.dgvPlatosVendidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlatosVendidos.Size = new System.Drawing.Size(398, 106);
            this.dgvPlatosVendidos.TabIndex = 16;
            this.dgvPlatosVendidos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlatosVendidos_CellContentClick);
            // 
            // ColPosicion
            // 
            this.ColPosicion.HeaderText = "Posición";
            this.ColPosicion.MinimumWidth = 6;
            this.ColPosicion.Name = "ColPosicion";
            this.ColPosicion.ReadOnly = true;
            // 
            // ColPlato
            // 
            this.ColPlato.HeaderText = "Plato";
            this.ColPlato.MinimumWidth = 6;
            this.ColPlato.Name = "ColPlato";
            this.ColPlato.ReadOnly = true;
            // 
            // ColCantidad
            // 
            this.ColCantidad.HeaderText = "Cantidad";
            this.ColCantidad.MinimumWidth = 6;
            this.ColCantidad.Name = "ColCantidad";
            this.ColCantidad.ReadOnly = true;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(-1, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(398, 23);
            this.label4.TabIndex = 15;
            this.label4.Text = "Platos Más Vendidos";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // pnlGrafica
            // 
            this.pnlGrafica.BackColor = System.Drawing.Color.White;
            this.pnlGrafica.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGrafica.Controls.Add(this.chartGanancias);
            this.pnlGrafica.Controls.Add(this.lblTituloGrafica);
            this.pnlGrafica.Location = new System.Drawing.Point(16, 292);
            this.pnlGrafica.Name = "pnlGrafica";
            this.pnlGrafica.Size = new System.Drawing.Size(779, 398);
            this.pnlGrafica.TabIndex = 15;
            this.pnlGrafica.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint_1);
            // 
            // chartGanancias
            // 
            chartArea1.AxisX.Title = "Días de la semana";
            chartArea1.AxisX2.Title = "Días de la semana";
            chartArea1.AxisY.Title = "Cantidad de dinero";
            chartArea1.AxisY2.Title = "Cantidad de dinero";
            chartArea1.Name = "ChartArea1";
            this.chartGanancias.ChartAreas.Add(chartArea1);
            this.chartGanancias.Dock = System.Windows.Forms.DockStyle.Bottom;
            legend1.Name = "Legend1";
            this.chartGanancias.Legends.Add(legend1);
            this.chartGanancias.Location = new System.Drawing.Point(0, 54);
            this.chartGanancias.Name = "chartGanancias";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Ganancias";
            series1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Chocolate;
            this.chartGanancias.Series.Add(series1);
            this.chartGanancias.Size = new System.Drawing.Size(777, 342);
            this.chartGanancias.TabIndex = 1;
            this.chartGanancias.Text = "chart1";
            this.chartGanancias.Click += new System.EventHandler(this.chartGanancias_Click);
            // 
            // lblTituloGrafica
            // 
            this.lblTituloGrafica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.lblTituloGrafica.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloGrafica.ForeColor = System.Drawing.Color.White;
            this.lblTituloGrafica.Location = new System.Drawing.Point(-1, 0);
            this.lblTituloGrafica.Name = "lblTituloGrafica";
            this.lblTituloGrafica.Size = new System.Drawing.Size(779, 32);
            this.lblTituloGrafica.TabIndex = 0;
            this.lblTituloGrafica.Text = "INGRESOS POR DÍA";
            this.lblTituloGrafica.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTituloGrafica.Click += new System.EventHandler(this.lblTituloGrafica_Click);
            // 
            // pnlTotalMes
            // 
            this.pnlTotalMes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalMes.Controls.Add(this.lblTotalMes);
            this.pnlTotalMes.Controls.Add(this.lblTituloToalMes);
            this.pnlTotalMes.Location = new System.Drawing.Point(697, 121);
            this.pnlTotalMes.Name = "pnlTotalMes";
            this.pnlTotalMes.Size = new System.Drawing.Size(278, 129);
            this.pnlTotalMes.TabIndex = 16;
            this.pnlTotalMes.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGananciasMensuales_Paint);
            // 
            // lblTotalMes
            // 
            this.lblTotalMes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalMes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTotalMes.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalMes.ForeColor = System.Drawing.Color.Olive;
            this.lblTotalMes.Location = new System.Drawing.Point(70, 39);
            this.lblTotalMes.Name = "lblTotalMes";
            this.lblTotalMes.Size = new System.Drawing.Size(148, 57);
            this.lblTotalMes.TabIndex = 1;
            this.lblTotalMes.Text = "B/. 0.00";
            this.lblTotalMes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalMes.Click += new System.EventHandler(this.lblTotalMes_Click);
            // 
            // lblTituloToalMes
            // 
            this.lblTituloToalMes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(184)))));
            this.lblTituloToalMes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTituloToalMes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloToalMes.ForeColor = System.Drawing.Color.White;
            this.lblTituloToalMes.Location = new System.Drawing.Point(-1, 0);
            this.lblTituloToalMes.Name = "lblTituloToalMes";
            this.lblTituloToalMes.Size = new System.Drawing.Size(278, 25);
            this.lblTituloToalMes.TabIndex = 0;
            this.lblTituloToalMes.Text = "Ingresos mensuales";
            this.lblTituloToalMes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTituloToalMes.Click += new System.EventHandler(this.lblTituloToalMes_Click);
            // 
            // btnPDF
            // 
            this.btnPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(144)))));
            this.btnPDF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPDF.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPDF.ForeColor = System.Drawing.Color.White;
            this.btnPDF.Location = new System.Drawing.Point(816, 393);
            this.btnPDF.Name = "btnPDF";
            this.btnPDF.Size = new System.Drawing.Size(148, 88);
            this.btnPDF.TabIndex = 17;
            this.btnPDF.Text = "Exportar TXT / PDF";
            this.btnPDF.UseVisualStyleBackColor = false;
            this.btnPDF.Click += new System.EventHandler(this.btnPDF_Click);
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(987, 736);
            this.Controls.Add(this.btnPDF);
            this.Controls.Add(this.pnlTotalMes);
            this.Controls.Add(this.pnlGrafica);
            this.Controls.Add(this.pnlPlatosVendidos);
            this.Controls.Add(this.pnlGananciasDiarias);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnRetornar);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Estadísticas del restaurante";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AdminForm_FormClosed);
            this.pnlGananciasDiarias.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlPlatosVendidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlatosVendidos)).EndInit();
            this.pnlGrafica.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartGanancias)).EndInit();
            this.pnlTotalMes.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnRetornar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Label lblTituloEstaistica;
        private System.Windows.Forms.Label lblganancias;
        private System.Windows.Forms.Panel pnlGananciasDiarias;
        private System.Windows.Forms.Label lblGananciasdehoy;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPresentacion;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlPlatosVendidos;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvPlatosVendidos;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPosicion;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPlato;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCantidad;
        private System.Windows.Forms.Panel pnlGrafica;
        private System.Windows.Forms.Label lblTituloGrafica;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGanancias;
        private System.Windows.Forms.Panel pnlTotalMes;
        private System.Windows.Forms.Label lblTituloToalMes;
        private System.Windows.Forms.Label lblTotalMes;
        private System.Windows.Forms.Button btnPDF;
    }
}