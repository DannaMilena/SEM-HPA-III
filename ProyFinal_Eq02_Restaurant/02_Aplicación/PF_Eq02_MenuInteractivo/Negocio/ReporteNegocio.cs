using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace PF_Eq02_MenuInteractivo
{
    internal static class ReporteNegocio
    {
        internal static DataTable Ingresos() { return Repositorio.Tabla("dbo.sp_MI_Ingresos"); }
        internal static DataTable Platos() { return Repositorio.Tabla("dbo.sp_MI_Platos"); }
        internal static DataTable Dias() { return Repositorio.Tabla("dbo.sp_MI_Dias"); }
        internal static DataTable Historial() { return Repositorio.Tabla("dbo.sp_MI_Historial"); }
        private static string Dinero(object valor)
        {
            return "$" + Convert.ToDecimal(valor).ToString("0.00");
        }

        internal static List<string> GenerarLineas()
        {
                DataTable pedidos = Historial();

                decimal totalIngresos = 0;

                Dictionary<string, decimal> ingresosPorPago =
                    new Dictionary<string, decimal>();

                // Suma únicamente los pedidos pagados.
                foreach (DataRow fila in pedidos.Rows)
                {
                    int estado = Convert.ToInt32(fila["Estado"]);

                    if (estado == 4)
                    {
                        decimal precio =
                            Convert.ToDecimal(fila["PrecioTotal"]);

                        string metodo =
                            Convert.ToString(fila["MetodoPago"]);

                        totalIngresos += precio;

                        if (ingresosPorPago.ContainsKey(metodo))
                        {
                            ingresosPorPago[metodo] += precio;
                        }
                        else
                        {
                            ingresosPorPago.Add(metodo, precio);
                        }
                    }
                }

                // Prepara el contenido del reporte.
                List<string> lineas = new List<string>();

                lineas.Add("SABOR Y GUSTO - REPORTE DE PEDIDOS E INGRESOS");

                lineas.Add("Generado: " +
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm"));

                lineas.Add("Pedidos: " + pedidos.Rows.Count);

                lineas.Add("Ingresos cobrados: " +
                    Dinero(totalIngresos));

                lineas.Add("Ingresos por método de pago:");

                foreach (KeyValuePair<string, decimal> pago in ingresosPorPago)
                {
                    lineas.Add(pago.Key + ": " + Dinero(pago.Value));
                }

                lineas.Add("");

                // Agrega la información de cada pedido.
                foreach (DataRow fila in pedidos.Rows)
                {
                    string numero = Convert.ToString(fila["PedidoID"]);

                    string mesa = Convert.ToString(fila["NumeroEquipo"]);

                    string fecha = Convert.ToDateTime(
                        fila["FechaPedido"]).ToString("dd/MM/yyyy HH:mm");

                    string metodo = Convert.ToString(fila["MetodoPago"]);

                    string estado = PedidoNegocio.Estado(
                        Convert.ToInt32(fila["Estado"]));

                    string precio = Dinero(fila["PrecioTotal"]);

                    lineas.Add(
                        "#" + numero +
                        " | Mesa " + mesa +
                        " | " + fecha +
                        " | " + metodo +
                        " | " + estado +
                        " | " + precio);
                }

            return lineas;
        }
    }
}
