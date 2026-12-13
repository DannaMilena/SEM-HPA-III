using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PF_Eq02_MenuInteractivo
{
    internal static class Utilidades
    {

        // Convierte los datos binarios de una imagen en una fotografía.
        internal static Image Foto(object valor)
        {
            byte[] imagen = valor as byte[];

            if (imagen == null || imagen.Length == 0)
            {
                return null;
            }

            try
            {
                using (MemoryStream memoria = new MemoryStream(imagen))
                {
                    using (Image foto = Image.FromStream(memoria))
                    {
                        return new Bitmap(foto);
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        // Busca la foto en SQL Server o en la carpeta local de platos.
        internal static Image FotoProducto(object valor, int id)
        {
            Image foto = Foto(valor);

            if (foto != null)
            {
                return foto;
            }

            string carpeta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Resources",
                "Platos");

            string[] extensiones = { ".jpg", ".jpeg", ".png", ".bmp" };

            foreach (string extension in extensiones)
            {
                string ruta = Path.Combine(carpeta, id.ToString() + extension);

                if (File.Exists(ruta))
                {
                    try
                    {
                        using (Image imagen = Image.FromFile(ruta))
                        {
                            return new Bitmap(imagen);
                        }
                    }
                    catch (ArgumentException)
                    {
                        continue;
                    }
                    catch (IOException)
                    {
                        continue;
                    }
                    catch (System.Runtime.InteropServices.ExternalException)
                    {
                        continue;
                    }
                }
            }

            Bitmap imagenVacia = new Bitmap(300, 150);

            using (Graphics dibujo = Graphics.FromImage(imagenVacia))
            {
                dibujo.Clear(Color.FromArgb(247, 222, 200));

                using (Font fuente = new Font("Segoe UI", 13))
                {
                    using (SolidBrush color = new SolidBrush(Color.FromArgb(110, 79, 59)))
                    {
                        using (StringFormat formato = new StringFormat())
                        {
                            formato.Alignment = StringAlignment.Center;
                            formato.LineAlignment = StringAlignment.Center;

                            dibujo.DrawString(
                                "Foto no disponible",
                                fuente,
                                color,
                                new RectangleF(0, 0, 300, 150),
                                formato);
                        }
                    }
                }
            }

            return imagenVacia;
        }

        // Da formato al precio con dos decimales.
        internal static string Dinero(object valor)
        {
            decimal precio = Convert.ToDecimal(valor);

            return "$" + precio.ToString("0.00");
        }

        // Captura errores y muestra un mensaje al usuario.
        internal static bool Seguro(Action accion)
        {
            try
            {
                accion();
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show(
                    error.Message,
                    "Sabor y Gusto - Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // Retira los controles del panel antes de volver a cargarlo.
        internal static void Limpiar(FlowLayoutPanel panel)
        {
            while (panel.Controls.Count > 0)
            {
                Control control = panel.Controls[0];

                panel.Controls.Remove(control);
                control.Dispose();
            }
        }
    }

    // Genera archivos PDF sin una biblioteca externa.
    internal static class PdfSimple
    {
        // Crea un archivo PDF con las líneas del reporte, hasta 40 por página.
        internal static void Guardar(string ruta, List<string> lineas)
        {
            Encoding codificacion = Encoding.GetEncoding(1252);

            List<string> objetos = new List<string>();

            int paginas = Math.Max(1, (lineas.Count + 39) / 40);

            objetos.Add("<< /Type /Catalog /Pages 2 0 R >>");

            StringBuilder referencias = new StringBuilder();

            for (int i = 0; i < paginas; i++)
            {
                referencias.Append((4 + i * 2) + " 0 R ");
            }

            objetos.Add("<< /Type /Pages /Count " + paginas +
                        " /Kids [" + referencias + "] >>");

            objetos.Add("<< /Type /Font /Subtype /Type1 " +
                        "/BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");

            for (int i = 0; i < paginas; i++)
            {
                int contenidoID = 5 + i * 2;

                objetos.Add("<< /Type /Page /Parent 2 0 R " +
                            "/MediaBox [0 0 612 792] " +
                            "/Resources << /Font << /F1 3 0 R >> >> " +
                            "/Contents " + contenidoID + " 0 R >>");

                StringBuilder contenido = new StringBuilder();

                contenido.Append("BT /F1 10 Tf 40 750 Td 17 TL\n");

                int inicio = i * 40;
                int fin = Math.Min(lineas.Count, (i + 1) * 40);

                for (int j = inicio; j < fin; j++)
                {
                    string texto = lineas[j];

                    texto = texto.Replace("\\", "\\\\");
                    texto = texto.Replace("(", "\\(");
                    texto = texto.Replace(")", "\\)");
                    texto = texto.Replace("\r", " ");
                    texto = texto.Replace("\n", " ");

                    contenido.Append("(" + texto + ") Tj T*\n");
                }

                contenido.Append("ET\n");

                string datos = contenido.ToString();

                objetos.Add("<< /Length " +
                            codificacion.GetByteCount(datos) +
                            " >>\nstream\n" + datos + "endstream");
            }

            using (FileStream archivo = File.Create(ruta))
            {
                List<long> posiciones = new List<long>();

                Escribir(archivo, "%PDF-1.4\n", codificacion);

                for (int i = 0; i < objetos.Count; i++)
                {
                    posiciones.Add(archivo.Position);

                    Escribir(archivo,
                        (i + 1) + " 0 obj\n" +
                        objetos[i] + "\nendobj\n",
                        codificacion);
                }

                // Guarda la posición de la tabla de referencias del PDF.
                long referencia = archivo.Position;

                Escribir(archivo,
                    "xref\n0 " + (objetos.Count + 1) +
                    "\n0000000000 65535 f \n",
                    codificacion);

                foreach (long posicion in posiciones)
                {
                    Escribir(archivo,
                        posicion.ToString("D10") + " 00000 n \n",
                        codificacion);
                }

                Escribir(archivo,
                    "trailer\n<< /Size " + (objetos.Count + 1) +
                    " /Root 1 0 R >>\nstartxref\n" +
                    referencia + "\n%%EOF\n",
                    codificacion);
            }
        }

        // Convierte el texto en bytes y lo escribe en el archivo PDF.
        private static void Escribir(FileStream archivo, string texto, Encoding codificacion)
        {
            byte[] datos = codificacion.GetBytes(texto);

            archivo.Write(datos, 0, datos.Length);
        }
    }
}
