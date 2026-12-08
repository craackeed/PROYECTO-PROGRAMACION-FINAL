using Microsoft.Data.SqlClient;

namespace PROYECTO_PROGRAMACION_DSCV__1.Datos
{
    public static class ConexionBD
    {
        // Si tu servidor es otro: "localhost\\SQLEXPRESS", "localhost,1433", etc.
        private const string Servidor = "MSI\\SQLEXPRESS";
        private const string BaseDatos = "SurDigitalDB";

        private static string CadenaConexion =>
            $"Server={Servidor};Database={BaseDatos};Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5;";

        public static SqlConnection CrearConexion()
        {
            return new SqlConnection(CadenaConexion);
        }

        public static bool ProbarConexion(out string mensajeError)
        {
            try
            {
                using SqlConnection conexion = CrearConexion();
                conexion.Open();
                mensajeError = string.Empty;
                return true;
            }
            catch (SqlException ex)
            {
                mensajeError = "No se pudo conectar con la base de datos " + BaseDatos + ".\n\n" + ex.Message;
                return false;
            }
        }
    }
}

