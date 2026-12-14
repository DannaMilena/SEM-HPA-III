using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace PF_Eq02_MenuInteractivo
{
    internal static class Repositorio
    {
        internal static SqlParameter P(string nombre, object valor)
        {
            if (valor == null)
            {
                valor = DBNull.Value;
            }

            return new SqlParameter(nombre, valor);
        }

        internal static DataTable Tabla(string sql, params SqlParameter[] parametros)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection conexion = Conexion.Abrir())
            {
                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddRange(parametros);

                    using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
                    {
                        adaptador.Fill(tabla);
                    }
                }
            }

            return tabla;
        }

        internal static void Proc(string nombre, params SqlParameter[] parametros)
        {
            using (SqlConnection conexion = Conexion.Abrir())
            {
                using (SqlCommand comando = new SqlCommand(nombre, conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddRange(parametros);
                    comando.ExecuteNonQuery();
                }
            }
        }

        internal static int Pedido(int equipo, string pago)
        {
            using (SqlConnection conexion = Conexion.Abrir())
            {
                using (SqlCommand comando = new SqlCommand("dbo.sp_GenerarPedido", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.AddWithValue("@NumeroEquipo", equipo);
                    comando.Parameters.AddWithValue("@MetodoPago", pago);

                    SqlParameter idPedido = comando.Parameters.Add(
                        "@PedidoID", SqlDbType.Int);

                    idPedido.Direction = ParameterDirection.Output;

                    comando.ExecuteNonQuery();

                    return Convert.ToInt32(idPedido.Value);
                }
            }
        }

        internal static DataTable Carrito(int equipo)
        {
            string consulta = "dbo.sp_MI_Carrito";

            return Tabla(consulta, P("@e", equipo));
        }
        internal static void CambiarEstado(int id, int actual)
        {
            Proc("dbo.sp_MI_Avanzar", P("@id", id), P("@actual", actual));
        }
    }
}
