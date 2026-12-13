using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace PF_Eq02_MenuInteractivo
{
    partial class ConexionForm
    {
        private Label lblServidor;
        private TextBox txtServidor;
        private Label lblBase;
        private TextBox txtBase;
        private CheckBox chkWindows;
        private Label lblUsuario;
        private Label lblClave;
        private TextBox txtUsuario;
        private TextBox txtClave;
        private Label lblResultado;
        private Button btnConectar;
        private Button btnCancelar;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.lblServidor = new Label();
            this.lblServidor.Name = "lblServidor";
            this.lblServidor.Location = new Point(20, 20);
            this.lblServidor.Size = new Size(470, 25);
            this.lblServidor.Text = "Servidor o instancia";

            this.txtServidor = new TextBox();
            this.txtServidor.Name = "txtServidor";
            this.txtServidor.Location = new Point(20, 47);
            this.txtServidor.Size = new Size(470, 28);
            this.txtServidor.Text = ".\\SQLEXPRESS";

            this.lblBase = new Label();
            this.lblBase.Name = "lblBase";
            this.lblBase.Location = new Point(20, 85);
            this.lblBase.Size = new Size(470, 25);
            this.lblBase.Text = "Base de datos";

            this.txtBase = new TextBox();
            this.txtBase.Name = "txtBase";
            this.txtBase.Location = new Point(20, 112);
            this.txtBase.Size = new Size(470, 28);
            this.txtBase.Text = "MenuInteractivo";

            this.chkWindows = new CheckBox();
            this.chkWindows.Name = "chkWindows";
            this.chkWindows.Location = new Point(20, 150);
            this.chkWindows.Size = new Size(470, 28);
            this.chkWindows.Text = "Autenticación de Windows";
            this.chkWindows.Checked = true;
            this.chkWindows.CheckedChanged += new EventHandler(this.Autenticacion);
            this.lblUsuario = new Label();
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Location = new Point(20, 185);
            this.lblUsuario.Size = new Size(225, 25);
            this.lblUsuario.Text = "Usuario SQL";

            this.lblClave = new Label();
            this.lblClave.Name = "lblClave";
            this.lblClave.Location = new Point(265, 185);
            this.lblClave.Size = new Size(225, 25);
            this.lblClave.Text = "Contraseña";

            this.txtUsuario = new TextBox();
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Location = new Point(20, 212);
            this.txtUsuario.Size = new Size(225, 28);
            this.txtUsuario.Text = "";
            this.txtUsuario.Enabled = false;
            this.txtClave = new TextBox();
            this.txtClave.Name = "txtClave";
            this.txtClave.Location = new Point(265, 212);
            this.txtClave.Size = new Size(225, 28);
            this.txtClave.Text = "";
            this.txtClave.Enabled = false;
            this.txtClave.UseSystemPasswordChar = true;
            this.lblResultado = new Label();
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Location = new Point(20, 250);
            this.lblResultado.Size = new Size(470, 48);
            this.lblResultado.Text = "Indique los datos del servidor.";

            this.btnConectar = new Button();
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Location = new Point(265, 305);
            this.btnConectar.Size = new Size(225, 35);
            this.btnConectar.Text = "Conectar";
            this.btnConectar.BackColor = Color.PeachPuff;
            this.btnConectar.Click += new EventHandler(this.Conectar);
            this.btnCancelar = new Button();
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Location = new Point(20, 305);
            this.btnCancelar.Size = new Size(225, 35);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.DialogResult = DialogResult.Cancel;
            this.ClientSize = new Size(520, 355);
            this.Text = "Conexión a SQL Server";
            this.Name = "ConexionForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.SeaShell;
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Controls.Add(this.lblServidor);
            this.Controls.Add(this.txtServidor);
            this.Controls.Add(this.lblBase);
            this.Controls.Add(this.txtBase);
            this.Controls.Add(this.chkWindows);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblClave);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.txtClave);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnConectar);
            this.Controls.Add(this.btnCancelar);
            this.ResumeLayout(false);
        }
    }
}
