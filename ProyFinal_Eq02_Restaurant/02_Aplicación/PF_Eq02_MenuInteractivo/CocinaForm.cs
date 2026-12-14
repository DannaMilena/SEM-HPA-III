
using System;
using System.Data;
using System.Windows.Forms;

namespace PF_Eq02_MenuInteractivo
{
    public partial class CocinaForm : Form
    {
        private Timer timer;

        public CocinaForm()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;
            AutoScroll = true;
        }

        // Regresa a la pantalla anterior.
        private void btnRetornar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Libera el temporizador al cerrar la ventana.
        private void CocinaForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (timer != null)
            {
                timer.Dispose();
            }
        }

        // Actualiza los pedidos cada cuatro segundos.
        private void CocinaForm_Load(object sender, EventArgs e)
        {
            timer = new Timer();
            timer.Interval = 4000;

            timer.Tick += (s, a) => Cargar(false);

            Cargar(true);

            timer.Start();
        }

        // Permite ver el detalle o marcar un pedido como preparado.
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

            int idPedido = Convert.ToInt32(fila.Cells[0].Value);
            int estado = (int)fila.Tag;

            string columna = dataGridView1.Columns[e.ColumnIndex].Name;

            if (columna == "Detalle")
            {
                Utilidades.Seguro(() => VerDetalle(idPedido, true));
            }

            if (columna == "Avanzar")
            {
                string siguienteEstado = PedidoNegocio.Estado(estado + 1).ToLower();

                DialogResult respuesta = MessageBox.Show(
                    "¿Confirmar que el pedido #" + idPedido +
                    " está " + siguienteEstado + "?",
                    "Confirmar",
                    MessageBoxButtons.YesNo);

                if (respuesta != DialogResult.Yes)
                {
                    return;
                }

                Utilidades.Seguro(() => PedidoNegocio.Avanzar(idPedido, estado));

                Cargar(false);
            }
        }

        private void VerDetalle(int id, bool cocina)
        {
            using (DetallePedidoForm ventana = new DetallePedidoForm())
            {
                ventana.Cargar(id, cocina);
                ventana.ShowDialog(this);
            }
        }

        // Consulta los pedidos pendientes de preparar.
        private void Cargar(bool avisar)
        {
            try
            {
                

                DataTable pedidos = PedidoNegocio.Cocina();

                dataGridView1.Rows.Clear();

                // Agrega cada pedido a la tabla.
                foreach (DataRow fila in pedidos.Rows)
                {
                    int estado = Convert.ToInt32(fila["Estado"]);

                    string hora = Convert.ToDateTime(
                        fila["FechaPedido"]).ToString("HH:mm");

                    int posicion = dataGridView1.Rows.Add(
                        fila["PedidoID"],
                        fila["NumeroEquipo"],
                        hora,
                        "Ver",
                        "Marcar preparado");

                    dataGridView1.Rows[posicion].Tag = estado;
                }

                lblDescEncabezado.Text =
                    "Órdenes por preparar (" + pedidos.Rows.Count + ")";
            }
            catch (Exception error)
            {
                lblDescEncabezado.Text = "Sin conexión - reintentando";

                if (avisar)
                {
                    MessageBox.Show(error.Message);
                }
            }
        }

        private void gbxEncabezado_Enter(object sender, EventArgs e)
        {

        }

        private void lblNomRest_Click(object sender, EventArgs e)
        {

        }

        private void lblDescEncabezado_Click(object sender, EventArgs e)
        {

        }
    }
}
