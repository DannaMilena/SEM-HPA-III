using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace PF_Eq02_MenuInteractivo
{
    internal static class PedidoNegocio
    {
        internal static DataTable Cocina() { return Repositorio.Tabla("dbo.sp_MI_Cocina"); }
        internal static DataTable Mesero() { return Repositorio.Tabla("dbo.sp_MI_Mesero"); }
        internal static DataTable Detalle(int id, bool cocina)
        {
            return Repositorio.Tabla(cocina ? "dbo.sp_MI_Detalle" : "dbo.sp_MI_DetalleMesero", Repositorio.P("@id", id));
        }
        internal static void Avanzar(int id, int actual)
        {
            if (actual < (int)EstadoPedido.EnPreparacion || actual >= (int)EstadoPedido.Pagado)
                throw new InvalidOperationException("Estado inválido.");
            Repositorio.CambiarEstado(id, actual);
        }
        internal static string Estado(int estado)
        {
            switch ((EstadoPedido)estado)
            {
                case EstadoPedido.EnPreparacion: return "En preparación";
                case EstadoPedido.Preparado: return "Preparado";
                case EstadoPedido.Entregado: return "Entregado";
                case EstadoPedido.Pagado: return "Pagado";
                default: return "Desconocido";
            }
        }
    }
}
