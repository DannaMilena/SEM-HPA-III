using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PF_Eq02_MenuInteractivo
{
    public partial class Menu : Form
    {
        private bool cargado = false;
        private string horario = "";

        private readonly List<string> exclusiones = new List<string>();

        public Menu()
        {
            InitializeComponent();

            AutoScroll = false;
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
        }

        // Abre el carrito de compras.
        private void btnACarretilla_Click(object sender, EventArgs e)
        {
            using (CarretillaForm carrito = new CarretillaForm())
            {
                carrito.ShowDialog(this);
            }

            ActualizarContador();
        }

        // Regresa a la ventana de usuarios.
        private void btnRetornar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Menu_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void cbxHallarIngs_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cartaMenu2_Load(object sender, EventArgs e)
        {

        }

        private void cartaMenu1_Load(object sender, EventArgs e)
        {

        }

        private void cartaMenu3_Load(object sender, EventArgs e)
        {

        }

        // Filtra los productos del desayuno.
        private void btnDesayuno_Click(object sender, EventArgs e)
        {
            if (horario == "Desayuno")
            {
                horario = "";
            }
            else
            {
                horario = "Desayuno";
            }

            RenderMenu();
        }

        // Filtra los productos del almuerzo.
        private void btnAlmuerzo_Click(object sender, EventArgs e)
        {
            if (horario == "Almuerzo")
            {
                horario = "";
            }
            else
            {
                horario = "Almuerzo";
            }

            RenderMenu();
        }

        // Filtra los productos de la cena.
        private void button3_Click(object sender, EventArgs e)
        {
            if (horario == "Cena")
            {
                horario = "";
            }
            else
            {
                horario = "Cena";
            }

            RenderMenu();
        }

        // Carga los datos al abrir el menú.
        private void Menu_Load(object sender, EventArgs e)
        {
            Utilidades.Limpiar(flowLayoutPanel1);

            equipo.SelectedIndex = CarritoNegocio.Equipo - 1;
            categoria.SelectedIndex = 0;

            Utilidades.Seguro(() =>
            {
                cbxQuitarIngs.Items.Clear();
                cbxQuitarIngs.Items.Add("Ninguno");

                DataTable ingredientes = MenuNegocio.Ingredientes();

                foreach (DataRow fila in ingredientes.Rows)
                {
                    cbxQuitarIngs.Items.Add(Convert.ToString(fila[0]));
                }

                cbxQuitarIngs.SelectedIndex = 0;

                cbxDietas.Items.Clear();
                cbxDietas.Items.Add("Todas");

                DataTable dietas = MenuNegocio.Dietas();

                foreach (DataRow fila in dietas.Rows)
                {
                    cbxDietas.Items.Add(Convert.ToString(fila[0]));
                }

                cbxDietas.SelectedIndex = 0;

                cargado = true;

                RenderMenu();
                ActualizarContador();
            });
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        // Actualiza el filtro de ingredientes.
        private void cbxQuitarIngs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargado)
            {
                RenderMenu();
            }
        }

        // Actualiza el filtro de dietas.
        private void cbxDietas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargado)
            {
                RenderMenu();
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

        private void MenuLogo_Click(object sender, EventArgs e)
        {

        }

        // Cambia la mesa del cliente.
        private void equipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (equipo.SelectedIndex < 0 || !cargado)
            {
                return;
            }

            CarritoNegocio.Equipo = equipo.SelectedIndex + 1;

            estadoCarrito.Text = "";

            ActualizarContador();
        }

        // Filtra los productos por categoría.
        private void categoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            RenderMenu();
        }

        private void excluir_Click(object sender, EventArgs e)
        {
            ElegirExclusiones();
        }

        // Muestra los productos de todos los horarios.
        private void todos_Click(object sender, EventArgs e)
        {
            horario = "";

            RenderMenu();
        }

        // Confirma que el producto fue agregado.
        private void ProductoAgregado(string nombre)
        {
            ActualizarContador();

            estadoCarrito.Text = "Producto agregado";

            MessageBox.Show(
                this,
                nombre + " agregado al carrito de la mesa " + CarritoNegocio.Equipo + ".",
                "Carrito de compras",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Permite seleccionar varios ingredientes para excluir.
        private void ElegirExclusiones()
        {
            using (ExclusionesForm ventana = new ExclusionesForm())
            {
                ventana.Cargar(cbxQuitarIngs.Items, exclusiones);
                if (ventana.ShowDialog(this) == DialogResult.OK)
                {
                    exclusiones.Clear();
                    exclusiones.AddRange(ventana.Seleccionados());
                    RenderMenu();
                }
            }
        }

        // Muestra la cantidad de productos del carrito.
        private void ActualizarContador()
        {
            Utilidades.Seguro(() =>
            {
                DataTable resultado = CarritoNegocio.Contador();

                btnACarretilla.Text = "Carrito (" + resultado.Rows[0][0] + ")";
            });
        }

        // Carga los productos según los filtros seleccionados.
        private void RenderMenu()
        {
            if (!cargado)
            {
                return;
            }

            Utilidades.Seguro(() =>
            {
                string categoriaElegida = categoria.SelectedIndex > 0 ? categoria.Text : "";
                string dietaElegida = cbxDietas.SelectedIndex > 0 ? cbxDietas.Text : "";
                List<string> ingredientesExcluidos = new List<string>(exclusiones);
                if (cbxQuitarIngs.SelectedIndex > 0)
                    ingredientesExcluidos.Add(cbxQuitarIngs.Text);
                DataTable productos = MenuNegocio.Buscar(horario, categoriaElegida, dietaElegida, ingredientesExcluidos);

                // Crea las tarjetas de los productos encontrados.
                flowLayoutPanel1.SuspendLayout();

                try
                {
                    Utilidades.Limpiar(flowLayoutPanel1);

                    foreach (DataRow fila in productos.Rows)
                    {
                        CartaMenu tarjeta = new CartaMenu();

                        string nombre = Convert.ToString(fila["Nombre"]);

                        tarjeta.Configurar(
                            fila,
                            () => ProductoAgregado(nombre));

                        flowLayoutPanel1.Controls.Add(tarjeta);
                    }

                    if (productos.Rows.Count == 0)
                    {
                        Label mensaje = new Label();

                        mensaje.Text = "No hay platos con estos filtros.";
                        mensaje.AutoSize = true;

                        flowLayoutPanel1.Controls.Add(mensaje);
                    }
                }
                finally
                {
                    flowLayoutPanel1.ResumeLayout();
                }

                // Actualiza el texto del encabezado.
                if (horario == "")
                {
                    lblDescEncabezado.Text = "Menú digital - Todos los horarios";
                }
                else
                {
                    lblDescEncabezado.Text = "Menú digital - " + horario;
                }

                // Cambia el color del horario seleccionado.
                btnDesayuno.BackColor = Color.SeaShell;
                btnAlmuerzo.BackColor = Color.SeaShell;
                button3.BackColor = Color.SeaShell;

                if (horario == "Desayuno")
                {
                    btnDesayuno.BackColor = Color.PeachPuff;
                }
                else if (horario == "Almuerzo")
                {
                    btnAlmuerzo.BackColor = Color.PeachPuff;
                }
                else if (horario == "Cena")
                {
                    button3.BackColor = Color.PeachPuff;
                }
            });
        }
    }
}
