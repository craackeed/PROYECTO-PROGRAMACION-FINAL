using Microsoft.Data.SqlClient;
using System.Data;
using PROYECTO_PROGRAMACION_DSCV__1.Entidades;

namespace PROYECTO_PROGRAMACION_DSCV__1.Datos
{
    public sealed class TecnicoRepositorio
    {
        public DataTable Listar(string busqueda = "")
        {
            const string consulta = @"
                SELECT IdTecnico, Cedula, Nombre, Apellidos, Telefono, Especialidad
                FROM dbo.Tecnico
                WHERE @Busqueda = ''
                   OR Cedula LIKE @Filtro
                   OR Nombre LIKE @Filtro
                   OR Apellidos LIKE @Filtro
                   OR Especialidad LIKE @Filtro
                ORDER BY Apellidos, Nombre;";

            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlCommand comando = new(consulta, conexion);
            string texto = busqueda.Trim();
            comando.Parameters.Add("@Busqueda", SqlDbType.VarChar, 100).Value = texto;
            comando.Parameters.Add("@Filtro", SqlDbType.VarChar, 102).Value = $"%{texto}%";
            using SqlDataAdapter adaptador = new(comando);
            DataTable tabla = new();
            adaptador.Fill(tabla);
            return tabla;
        }

        public void Guardar(Tecnico tecnico)
        {
            const string consulta = @"
                INSERT INTO dbo.Tecnico (Cedula, Nombre, Apellidos, Telefono, Especialidad)
                VALUES (@Cedula, @Nombre, @Apellidos, @Telefono, @Especialidad);";
            Ejecutar(consulta, tecnico, incluirId: false);
        }

        public void Modificar(Tecnico tecnico)
        {
            const string consulta = @"
                UPDATE dbo.Tecnico
                SET Cedula=@Cedula, Nombre=@Nombre, Apellidos=@Apellidos,
                    Telefono=@Telefono, Especialidad=@Especialidad
                WHERE IdTecnico=@IdTecnico;";
            Ejecutar(consulta, tecnico, incluirId: true);
        }

        public void Eliminar(int idTecnico)
        {
            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlCommand comando = new("DELETE FROM dbo.Tecnico WHERE IdTecnico=@IdTecnico;", conexion);
            comando.Parameters.Add("@IdTecnico", SqlDbType.Int).Value = idTecnico;
            conexion.Open();
            if (comando.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("No se encontró el técnico que deseas eliminar.");
        }

        private static void Ejecutar(string consulta, Tecnico tecnico, bool incluirId)
        {
            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlCommand comando = new(consulta, conexion);
            comando.Parameters.Add("@Cedula", SqlDbType.VarChar, 9).Value = tecnico.Cedula;
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = tecnico.Nombre;
            comando.Parameters.Add("@Apellidos", SqlDbType.VarChar, 80).Value = tecnico.Apellidos;
            comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 8).Value = tecnico.Telefono;
            comando.Parameters.Add("@Especialidad", SqlDbType.VarChar, 60).Value = tecnico.Especialidad;
            if (incluirId)
                comando.Parameters.Add("@IdTecnico", SqlDbType.Int).Value = tecnico.IdTecnico;
            conexion.Open();
            if (comando.ExecuteNonQuery() == 0 && incluirId)
                throw new InvalidOperationException("No se encontró el técnico que deseas modificar.");
        }
    }
}
