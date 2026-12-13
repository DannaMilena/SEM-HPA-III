using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PF_Eq02_MenuInteractivo
{
    public partial class ItemCarretilla : UserControl
    {
        // Inicializa el control de un producto del carrito.
        public ItemCarretilla()
        {
            InitializeComponent();
        }

        // Dibuja el borde del producto.
        private void ItemCarretilla_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Adjust this! If the cart item is short/wide, a radius of 20 might look like a pill.
            // Try 10 or 15 for a subtle rounded rectangle.
            int radius = 30;
            int borderThickness = 2;

            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);

            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();

            // Fill the inside with the color you selected in the designer properties
            using (SolidBrush brush = new SolidBrush(this.BackColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            // Draw the border
            using (Pen pen = new Pen(Color.Black, borderThickness))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;
                e.Graphics.DrawPath(pen, path);
            }

            // Clip the corners
            this.Region = new Region(path);
        }

        // Redondea las esquinas izquierdas de la imagen.
        private void pbxImg_Paint(object sender, PaintEventArgs e)
        {
            int radius = 30;

            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();

            Rectangle rect = new Rectangle(2, 2, pbxImg.Width - 2, pbxImg.Height - 4);

            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90); // Top-Left
            path.AddLine(rect.Right, rect.Y, rect.Right, rect.Bottom); // Straight Right line
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom); // Straight Bottom line
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90); // Bottom-Left
            path.CloseFigure();

            pbxImg.Region = new Region(path);
        }
        // Muestra el precio, la cantidad y el subtotal; permite cambiar las unidades.
        internal void Configurar(DataRow r, Action actualizar){
            int id=Convert.ToInt32(r["ItemCarritoID"]), cantidad=Convert.ToInt32(r["Unidades"]);
            SuspendLayout();
            var original = pbxImg.Image;
            pbxImg.Image = Utilidades.FotoProducto(r["Imagen"], Convert.ToInt32(r["ProductoID"]));
            if (original != null) original.Dispose();
            lblTitulo.Text = Convert.ToString(r["NombreProducto"]) + " | " + Utilidades.Dinero(r["PrecioUnitario"]) + " c/u";
            lblCant.Text = cantidad.ToString();
            lblSubtotal.Text = Utilidades.Dinero(r["Subtotal"]);
            Disposed+=(s,e)=>{if(pbxImg.Image!=null)pbxImg.Image.Dispose();};
            // Envía la nueva cantidad a SQL Server; cero elimina el producto.
            Action<int> cambio=n=>Utilidades.Seguro(()=>{CarritoNegocio.CambiarCantidad(id,n);actualizar();});btnMas.Click+=(s,e)=>cambio(cantidad+1);btnMenos.Click+=(s,e)=>cambio(cantidad-1);button1.Click+=(s,e)=>cambio(0);ResumeLayout(false);
        }
    }
}
