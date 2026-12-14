
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PF_Eq02_MenuInteractivo
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();

            AutoScroll = true;
            StartPosition = FormStartPosition.CenterScreen;

            MaximumSize = new Size(
                Screen.PrimaryScreen.WorkingArea.Width,
                Screen.PrimaryScreen.WorkingArea.Height);

            Load += (s, e) => Actualizar();
        }

        // Regresa a la selección de usuarios.
        private void btnRetornar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AdminForm_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        // Actualiza las estadísticas.
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Actualizar();
        }

        private void lblTituloEstaistica_Click(object sender, EventArgs e)
        {

        }

        private void lblganancias_Click(object sender, EventArgs e)
        {

        }

        private void lblGananciasdehoy_Click(object sender, EventArgs e)
        {

        }

        private void pnlGananciasDiarias_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pnlPlatosVendidos_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dgvPlatosVendidos_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void chartGanancias_Click(object sender, EventArgs e)
        {

        }

        private void pnlGananciasMensuales_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTotalMes_Click(object sender, EventArgs e)
        {

        }

        private void lblTituloToalMes_Click(object sender, EventArgs e)
        {

        }

        private void lblPresentacion_Click(object sender, EventArgs e)
        {

        }

        private void pbLogo_Click(object sender, EventArgs e)
        {

        }

        private void lblTituloGrafica_Click(object sender, EventArgs e)
        {

        }

        // Abre la opción para guardar el reporte.
        private void btnPDF_Click(object sender, EventArgs e)
        {
            Exportar();
        }

        // Actualiza los ingresos, los platos vendidos y la gráfica.
        private void Actualizar()
        {
            Utilidades.Seguro(() =>
            {
                // Consulta los ingresos del día y del mes.
                

                DataTable ingresos = ReporteNegocio.Ingresos();

                label1.Text = Utilidades.Dinero(ingresos.Rows[0]["Hoy"]);

                lblTotalMes.Text = Utilidades.Dinero(ingresos.Rows[0]["Mes"]);

                label3.Text = DateTime.Today.ToString("dd/MM/yyyy");

                lblganancias.Text =
                    "Pedidos pagados: " + ingresos.Rows[0]["Pedidos"];

                // Consulta los diez platos más vendidos.
                

                DataTable platos = ReporteNegocio.Platos();

                dgvPlatosVendidos.AllowUserToAddRows = false;
                dgvPlatosVendidos.Rows.Clear();

                int posicion = 1;

                foreach (DataRow fila in platos.Rows)
                {
                    dgvPlatosVendidos.Rows.Add(
                        posicion,
                        fila["NombreProducto"],
                        fila["Cantidad"]);

                    posicion++;
                }

                // Consulta los ingresos de los últimos siete días.
                

                DataTable dias = ReporteNegocio.Dias();

                Series serie = chartGanancias.Series[0];

                serie.LegendText = "Ingresos";
                serie.Points.Clear();

                // Agrega los ingresos de cada día a la gráfica.
                for (int i = 6; i >= 0; i--)
                {
                    DateTime dia = DateTime.Today.AddDays(-i);

                    decimal totalDia = 0;

                    foreach (DataRow fila in dias.Rows)
                    {
                        DateTime fecha = Convert.ToDateTime(fila["Dia"]);

                        if (fecha == dia)
                        {
                            totalDia = Convert.ToDecimal(fila["Total"]);
                            break;
                        }
                    }

                    serie.Points.AddXY(
                        dia.ToString("dd/MM"),
                        totalDia);
                }
            });
        }

        // Genera el reporte de pedidos e ingresos.
        private void Exportar()
        {
            Utilidades.Seguro(() =>
            {
                

                List<string> lineas = ReporteNegocio.GenerarLineas();

                // Permite elegir dónde guardar el reporte.
                using (SaveFileDialog ventana = new SaveFileDialog())
                {
                    ventana.Filter =
                        "Texto (*.txt)|*.txt|PDF (*.pdf)|*.pdf";

                    ventana.FileName = "Reporte_Sabor_y_Gusto";

                    ventana.AddExtension = true;

                    if (ventana.ShowDialog(this) == DialogResult.OK)
                    {
                        if (ventana.FilterIndex == 1)
                        {
                            File.WriteAllLines(
                                ventana.FileName,
                                lineas,
                                Encoding.UTF8);
                        }
                        else
                        {
                            PdfSimple.Guardar(
                                ventana.FileName,
                                lineas);
                        }

                        MessageBox.Show(
                            "Reporte guardado correctamente.");
                    }
                }
            });
        }
    }
}
