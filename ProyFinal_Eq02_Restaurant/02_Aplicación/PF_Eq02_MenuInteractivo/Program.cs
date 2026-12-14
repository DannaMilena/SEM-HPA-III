using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PF_Eq02_MenuInteractivo
{
    internal static class Program
    {
        [STAThread]
        // Inicia la aplicación desde la ventana de usuarios.
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (ConexionForm ventana = new ConexionForm())
            {
                if (ventana.ShowDialog() != DialogResult.OK) return;
            }
            Application.Run(new Usuarios());
        }
    }
}
