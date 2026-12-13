using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace PF_Eq02_MenuInteractivo
{
    public partial class ExclusionesForm : Form
    {
        public ExclusionesForm() { InitializeComponent(); }
        internal void Cargar(ComboBox.ObjectCollection ingredientes, List<string> seleccion)
        {
            for (int i = 1; i < ingredientes.Count; i++)
            {
                string nombre = ingredientes[i].ToString();
                lista.Items.Add(nombre, seleccion.Contains(nombre));
            }
        }
        internal List<string> Seleccionados()
        {
            List<string> resultado = new List<string>();
            foreach (object ingrediente in lista.CheckedItems) resultado.Add(ingrediente.ToString());
            return resultado;
        }
    }
}
