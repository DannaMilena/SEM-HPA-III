using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace PF_Eq02_MenuInteractivo
{
    internal static class Conexion
    {
        private static string cadena;

        // Construye la conexión con los datos indicados por el usuario.
        internal static void Configurar(string servidor, string baseDatos, bool windows, string usuario, string clave)
        {
            SqlConnectionStringBuilder datos = new SqlConnectionStringBuilder();
            datos.DataSource = servidor;
            datos.InitialCatalog = baseDatos;
            datos.IntegratedSecurity = windows;
            datos.TrustServerCertificate = true;
            datos.ConnectTimeout = 5;
            if (!windows)
            {
                datos.UserID = usuario;
                datos.Password = clave;
            }
            using (SqlConnection prueba = new SqlConnection(datos.ConnectionString))
            {
                prueba.Open();
                using (SqlCommand comando = new SqlCommand("dbo.sp_MI_Ingredientes", prueba))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.ExecuteScalar();
                }
            }
            cadena = datos.ConnectionString;
        }

        internal static SqlConnection Abrir()
        {
            if (string.IsNullOrEmpty(cadena))
                throw new InvalidOperationException("Configure la conexión primero.");
            SqlConnection conexion = new SqlConnection(cadena);
            try { conexion.Open(); return conexion; }
            catch { conexion.Dispose(); throw; }
        }
    }
}
