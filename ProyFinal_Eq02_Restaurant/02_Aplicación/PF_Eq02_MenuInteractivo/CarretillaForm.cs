
using System;
using System.Data;
using System.Windows.Forms;

namespace PF_Eq02_MenuInteractivo
{
    public partial class CarretillaForm : Form
    {
        public CarretillaForm()
        {
            InitializeComponent();

            AutoScroll = false;
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
        }

        // Regresa al menú principal.
        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CarretillaForm_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        // Carga el carrito de la mesa seleccionada.
        private void CarretillaForm_Load(object sender, EventArgs e)
        {
            Utilidades.Limpiar(flowLayoutPanel1);

            lblNumTotal.Text = "$0.00";
            btnACarretilla.Enabled = false;

            label1.Text = "Método de pago | Mesa " + CarritoNegocio.Equipo;

            Recargar();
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

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void itemCarretilla1_Load(object sender, EventArgs e)
        {

        }

        private void itemCarretilla2_Load(object sender, EventArgs e)
        {

        }

        private void itemCarretilla3_Load(object sender, EventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void lblNumTotal_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // Confirma el pedido y lo envía a cocina.
        private void btnACarretilla_Click(object sender, EventArgs e)
        {
            // Comprueba que se seleccionó un método de pago.
            if (pago.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione el método de pago.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Confirmar pedido por " + lblNumTotal.Text + "?",
                "Confirmar",
                MessageBoxButtons.YesNo);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            btnACarretilla.Enabled = false;

            bool pedidoRealizado = Utilidades.Seguro(() =>
            {
                int idPedido = CarritoNegocio.Confirmar(pago.Text);

                MessageBox.Show(
                    "Pedido #" + idPedido +
                    " enviado a cocina. El mesero confirmará el pago después de la entrega.");
            });

            if (pedidoRealizado)
            {
                Recargar();
                Close();
            }
            else
            {
                btnACarretilla.Enabled = true;
            }
        }

        private void CarretillaLogo_Click(object sender, EventArgs e)
        {

        }

        // Actualiza los productos y el total del carrito.
        private void Recargar()
        {
            Utilidades.Seguro(() =>
            {
                DataTable productos = CarritoNegocio.Consultar();

                Utilidades.Limpiar(flowLayoutPanel1);

                decimal total = 0;

                foreach (DataRow fila in productos.Rows)
                {
                    total += Convert.ToDecimal(fila["Subtotal"]);

                    ItemCarretilla producto = new ItemCarretilla();

                    producto.Configurar(fila, Recargar);

                    flowLayoutPanel1.Controls.Add(producto);
                }

                lblNumTotal.Text = Utilidades.Dinero(total);

                // Verifica si hay productos en el carrito.
                if (productos.Rows.Count > 0)
                {
                    btnACarretilla.Enabled = true;
                }
                else
                {
                    btnACarretilla.Enabled = false;

                    Label mensaje = new Label();

                    mensaje.Text = "El carrito está vacío.";
                    mensaje.AutoSize = true;

                    flowLayoutPanel1.Controls.Add(mensaje);
                }
            });
        }

        private void pago_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
