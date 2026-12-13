using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace PF_Eq02_MenuInteractivo
{
    internal static class MenuNegocio
    {
        internal static DataTable Ingredientes() { return Repositorio.Tabla("dbo.sp_MI_Ingredientes"); }
        internal static DataTable Dietas() { return Repositorio.Tabla("dbo.sp_MI_Dietas"); }

        internal static DataTable Buscar(string horario, string categoria, string dieta, List<string> excluidos)
        {
            System.Xml.Linq.XElement xml = new System.Xml.Linq.XElement("ingredientes");
            foreach (string ingrediente in excluidos)
                xml.Add(new System.Xml.Linq.XElement("i", ingrediente));
            SqlParameter parametro = new SqlParameter("@ex", SqlDbType.Xml);
            parametro.Value = xml.ToString();
            return Repositorio.Tabla("dbo.sp_MI_Menu", Repositorio.P("@h", horario),
                Repositorio.P("@c", categoria), Repositorio.P("@d", dieta), parametro);
        }
    }
}
