using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace PF_Eq02_MenuInteractivo
{
    internal enum EstadoPedido
    {
        EnPreparacion = 1,
        Preparado = 2,
        Entregado = 3,
        Pagado = 4
    }
}
