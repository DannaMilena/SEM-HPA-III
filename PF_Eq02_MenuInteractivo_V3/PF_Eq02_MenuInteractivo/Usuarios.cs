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
    public partial class Usuarios : Form
    {
        private bool anotherForm = false;
        // Prepara la ventana de selección de usuario.
        public Usuarios()
        {
            InitializeComponent();
            AutoScroll = true;
            StartPosition = FormStartPosition.CenterScreen;
            MaximumSize = new Size(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
        }

        // Cierra la aplicación.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Abre el menú del cliente y regresa al cerrar.
        private void btnMenu_Click(object sender, EventArgs e)
        {
            using (var f = new Menu()) { Hide(); try { f.ShowDialog(this); } finally { Show(); } }
        }

        // Abre la ventana de administración.
        private void btnAdmin_Click(object sender, EventArgs e)
        {
            using (var f = new AdminForm()) { Hide(); try { f.ShowDialog(this); } finally { Show(); } }
        }

        // Abre la ventana de cocina.
        private void btnCocina_Click(object sender, EventArgs e)
        {
            using (var f = new CocinaForm()) { Hide(); try { f.ShowDialog(this); } finally { Show(); } }
        }

        // Abre la ventana del mesero.
        private void btnMesero_Click(object sender, EventArgs e)
        {
            using (var f = new MeseroForm()) { Hide(); try { f.ShowDialog(this); } finally { Show(); } }
        }

        private void Usuarios_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblNomRest_Click(object sender, EventArgs e)
        {

        }

        private void lblDescEncabezado_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        // Muestra la opción del mesero.
        private void Usuarios_Load(object sender, EventArgs e)
        {
            btnMesero.Visible = true; pictureBox4.Visible = true;
        }

        private void gbxEncabezado_Enter(object sender, EventArgs e)
        {

        }
        private void btnCurso_Click(object sender, EventArgs e)
        {
            using (CursoForm ventana = new CursoForm()) ventana.ShowDialog(this);
        }
        private void btnAcerca_Click(object sender, EventArgs e)
        {
            using (AcercaDeForm ventana = new AcercaDeForm()) ventana.ShowDialog(this);
        }
        private void btnAyuda_Click(object sender, EventArgs e)
        {
            using (AyudaForm ventana = new AyudaForm()) ventana.ShowDialog(this);
        }
    }
}