using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace PF_Eq02_MenuInteractivo
{
    partial class ExclusionesForm
    {
        private CheckedListBox lista;
        private Button btnAplicar;
        private Button btnCancelar;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lista = new CheckedListBox();
            this.lista.Name = "lista";
            this.lista.Location = new Point(15, 15);
            this.lista.Size = new Size(350, 420);
            this.lista.CheckOnClick = true;
            this.btnAplicar = new Button();
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Location = new Point(195, 450);
            this.btnAplicar.Size = new Size(170, 35);
            this.btnAplicar.Text = "Aplicar";
            this.btnAplicar.DialogResult = DialogResult.OK;
            this.btnCancelar = new Button();
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Location = new Point(15, 450);
            this.btnCancelar.Size = new Size(170, 35);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.DialogResult = DialogResult.Cancel;
            this.ClientSize = new Size(380, 500);
            this.Text = "Excluir ingredientes";
            this.Name = "ExclusionesForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.SeaShell;
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Controls.Add(this.lista);
            this.Controls.Add(this.btnAplicar);
            this.Controls.Add(this.btnCancelar);
            this.ResumeLayout(false);
        }
    }
}
