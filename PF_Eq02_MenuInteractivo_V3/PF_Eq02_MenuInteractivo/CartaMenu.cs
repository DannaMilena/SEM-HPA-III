using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PF_Eq02_MenuInteractivo
{
    public partial class CartaMenu : UserControl
    {
        // Inicializa la tarjeta de un producto.
        public CartaMenu()
        {
            InitializeComponent();
        }

        // Quita el foco del control al cambiar el texto.
        private void tbxDesc_TextChanged(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        // Quita el foco del control al cambiar el título.
        private void tbxTitulo_TextChanged(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        // Quita el foco del control al cambiar el precio.
        private void tbxPrecio_TextChanged(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        // Dibuja el borde redondeado de la tarjeta.
        private void CartaMenu_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int radius = 30;
            int borderThickness = 2; // Let's define the thickness

            // Adjust the rectangle slightly to account for the inset pen
            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);

            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();

            // Fill the inside with White
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, 240, 224)))
            {
                e.Graphics.FillPath(brush, path);
            }

            // Draw the black border with INSET alignment
            using (Pen pen = new Pen(Color.FromArgb(60, 50, 30), borderThickness))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset; // <-- THE FIX
                e.Graphics.DrawPath(pen, path);
            }

            // Clip the corners
            this.Region = new Region(path);
        }

        // Ajusta las esquinas superiores de la imagen.
        private void pbxItem_Paint(object sender, PaintEventArgs e)
        {
            int radius = 30;

            // 2. Create a path for the image
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();

            // 3. To prevent the image from overlapping the 2px border, 
            // we shrink the image's clipping rectangle slightly (by 2 pixels on top/left/right)
            Rectangle rect = new Rectangle(2, 2, pbxItem.Width - 4, pbxItem.Height - 2);

            // Round only the TOP corners
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);

            // Straight line at the bottom
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
            path.CloseFigure();

            // 4. Apply the rounded shape to the PictureBox
            pbxItem.Region = new Region(path);
        }
        // Muestra los datos del producto y prepara el botón Agregar.
        internal void Configurar(DataRow r, Action actualizado) {
            int id=Convert.ToInt32(r["ProductoID"]); string nombre=Convert.ToString(r["Nombre"]);
            SuspendLayout();
            // Carga la fotografía correspondiente al identificador del producto.
            var imagenOriginal=pbxItem.Image;pbxItem.Image=Utilidades.FotoProducto(r["Imagen"],id);if(imagenOriginal!=null)imagenOriginal.Dispose();
            lblTitulo.Text = nombre;
            lblPrecio.Text = Utilidades.Dinero(r["Precio"]);
            label2.Text=(Convert.ToString(r["TipoProducto"])=="Bebida"?"Bebida":Convert.ToString(r["Categoria"]))+" | "+r["Calorias"]+" kcal\nIngredientes: "+r["Ingredientes"]+"\nDietas: "+(r.IsNull("Dietas")?"Sin clasificación":Convert.ToString(r["Dietas"]));
            // Amplía únicamente los textos largos sin cambiar el diseño base.
            int extraTitulo = Math.Max(0, TextRenderer.MeasureText(nombre, lblTitulo.Font, new Size(lblTitulo.Width, 1000), TextFormatFlags.WordBreak).Height + 4 - lblTitulo.Height);
            int extraDetalle = Math.Max(0, TextRenderer.MeasureText(label2.Text, label2.Font, new Size(label2.Width, 1000), TextFormatFlags.WordBreak).Height + 8 - label2.Height);
            lblTitulo.Height += extraTitulo;
            label2.Top += extraTitulo;
            label2.Height += extraDetalle;
            lblPrecio.Top += extraTitulo + extraDetalle;
            btnAgregar.Top += extraTitulo + extraDetalle;
            Height += extraTitulo + extraDetalle;
            var tip=new ToolTip();tip.SetToolTip(label2,label2.Text);tip.SetToolTip(lblTitulo,nombre);Disposed+=(s,e)=>{tip.Dispose();if(pbxItem.Image!=null)pbxItem.Image.Dispose();};
            // Agrega una unidad al carrito de la mesa y actualiza la interfaz.
            btnAgregar.Click+=(s,e)=>{btnAgregar.Enabled=false;try{Utilidades.Seguro(()=>{CarritoNegocio.Agregar(id);actualizado();});}finally{if(!IsDisposed)btnAgregar.Enabled=true;}};
            ResumeLayout(false);
        }
    }
}
