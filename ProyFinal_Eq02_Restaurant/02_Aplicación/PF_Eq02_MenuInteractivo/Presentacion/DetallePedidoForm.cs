using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace PF_Eq02_MenuInteractivo
{
    public partial class DetallePedidoForm : Form
    {
        public DetallePedidoForm() { InitializeComponent(); }
        internal void Cargar(int id, bool cocina)
        {
            lblTitulo.Text = "Detalle del pedido #" + id;
            tabla.DataSource = PedidoNegocio.Detalle(id, cocina);
        }

        private void tabla_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
