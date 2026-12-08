using Microsoft.Data.SqlClient;
using System.Data;
using PROYECTO_PROGRAMACION_DSCV__1.Entidades;

namespace PROYECTO_PROGRAMACION_DSCV__1.Datos
{
    public sealed class EquipoRepositorio
    {
        public DataTable ListarClientes()
        {
            const string consulta = @"
                SELECT IdCliente,
                       Cedula + ' - ' + Nombre + ' ' + Apellidos AS NombreCompleto
                FROM dbo.Cliente
                ORDER BY Apellidos, Nombre;";
            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlDataAdapter adaptador = new(consulta, conexion);
            DataTable tabla = new();
            adaptador.Fill(tabla);
            return tabla;
        }

        public DataTable Listar(string busqueda = "")
        {
            const string consulta = @"
                SELECT e.IdEquipo, e.IdCliente,
                       c.Cedula + ' - ' + c.Nombre + ' ' + c.Apellidos AS Cliente,
                       e.TipoEquipo, e.Marca, e.Modelo
                FROM dbo.Equipo e
                INNER JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente
                WHERE @Busqueda = ''
                   OR c.Cedula LIKE @Filtro
                   OR c.Nombre LIKE @Filtro
                   OR c.Apellidos LIKE @Filtro
                   OR e.TipoEquipo LIKE @Filtro
                   OR e.Marca LIKE @Filtro
                   OR e.Modelo LIKE @Filtro
                ORDER BY c.Apellidos, c.Nombre, e.TipoEquipo;";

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

        public void Guardar(Equipo equipo)
        {
            const string consulta = @"
                INSERT INTO dbo.Equipo (IdCliente, TipoEquipo, Marca, Modelo)
                VALUES (@IdCliente, @TipoEquipo, @Marca, @Modelo);";
            Ejecutar(consulta, equipo, incluirId: false);
        }

        public void Modificar(Equipo equipo)
        {
            const string consulta = @"
                UPDATE dbo.Equipo
                SET IdCliente=@IdCliente, TipoEquipo=@TipoEquipo, Marca=@Marca, Modelo=@Modelo
                WHERE IdEquipo=@IdEquipo;";
            Ejecutar(consulta, equipo, incluirId: true);
        }

        public void Eliminar(int idEquipo)
        {
            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlCommand comando = new("DELETE FROM dbo.Equipo WHERE IdEquipo=@IdEquipo;", conexion);
            comando.Parameters.Add("@IdEquipo", SqlDbType.Int).Value = idEquipo;
            conexion.Open();
            if (comando.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("No se encontró el equipo que deseas eliminar.");
        }

        private static void Ejecutar(string consulta, Equipo equipo, bool incluirId)
        {
            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlCommand comando = new(consulta, conexion);
            comando.Parameters.Add("@IdCliente", SqlDbType.Int).Value = equipo.IdCliente;
            comando.Parameters.Add("@TipoEquipo", SqlDbType.VarChar, 30).Value = equipo.TipoEquipo;
            comando.Parameters.Add("@Marca", SqlDbType.VarChar, 40).Value = equipo.Marca;
            comando.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = equipo.Modelo;
            if (incluirId)
                comando.Parameters.Add("@IdEquipo", SqlDbType.Int).Value = equipo.IdEquipo;
            conexion.Open();
            if (comando.ExecuteNonQuery() == 0 && incluirId)
                throw new InvalidOperationException("No se encontró el equipo que deseas modificar.");
        }
    }
}
