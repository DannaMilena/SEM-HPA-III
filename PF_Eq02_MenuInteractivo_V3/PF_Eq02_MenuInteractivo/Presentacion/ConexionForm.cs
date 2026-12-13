using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace PF_Eq02_MenuInteractivo
{
    public partial class ConexionForm : Form
    {
        public ConexionForm() { InitializeComponent(); }
        private void Autenticacion(object sender, EventArgs e)
        {
            txtUsuario.Enabled = !chkWindows.Checked;
            txtClave.Enabled = !chkWindows.Checked;
        }
        private void Conectar(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtServidor.Text) || string.IsNullOrWhiteSpace(txtBase.Text) || (!chkWindows.Checked && string.IsNullOrWhiteSpace(txtUsuario.Text)))
                    throw new InvalidOperationException("Complete los parámetros de conexión.");
                Conexion.Configurar(txtServidor.Text.Trim(), txtBase.Text.Trim(), chkWindows.Checked, txtUsuario.Text.Trim(), txtClave.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception error) { lblResultado.Text = error.Message; }
        }
    }
}
