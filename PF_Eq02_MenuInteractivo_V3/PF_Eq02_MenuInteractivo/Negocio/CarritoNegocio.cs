using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace PF_Eq02_MenuInteractivo
{
    internal static class CarritoNegocio
    {
        internal static int Equipo = 1;
        internal static DataTable Consultar() { return Repositorio.Carrito(Equipo); }
        internal static DataTable Contador() { return Repositorio.Tabla("dbo.sp_MI_Contador", Repositorio.P("@e", Equipo)); }
        internal static void Agregar(int id)
        {
            Repositorio.Proc("dbo.sp_AgregarAlCarrito", Repositorio.P("@NumeroEquipo", Equipo),
                Repositorio.P("@ProductoID", id), Repositorio.P("@Unidades", 1));
        }
        internal static void CambiarCantidad(int id, int cantidad)
        {
            if (cantidad < 0) throw new InvalidOperationException("Cantidad inválida.");
            Repositorio.Proc("dbo.sp_ActualizarUnidadesCarrito", Repositorio.P("@NumeroEquipo", Equipo),
                Repositorio.P("@ItemCarritoID", id), Repositorio.P("@Unidades", cantidad));
        }
        internal static int Confirmar(string pago)
        {
            if (pago != "Efectivo" &&
                pago != "Tarjeta" &&
                pago != "Transferencia")
            {
                throw new InvalidOperationException(
                    "Seleccione un método de pago válido.");
            }

            return Repositorio.Pedido(Equipo, pago);
        }
    }
}
