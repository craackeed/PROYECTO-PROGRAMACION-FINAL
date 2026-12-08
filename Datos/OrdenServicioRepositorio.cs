using Microsoft.Data.SqlClient;
using System.Data;

namespace PROYECTO_PROGRAMACION_DSCV__1.Datos
{
    public sealed class OrdenServicioRepositorio
    {
        public DataTable ListarEquipos()
        {
            const string consulta = @"
                SELECT e.IdEquipo,
                       c.Nombre + ' ' + c.Apellidos + ' - ' + e.TipoEquipo + ' ' + e.Marca + ' ' + e.Modelo AS Descripcion
                FROM dbo.Equipo e
                INNER JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente
                ORDER BY c.Apellidos, c.Nombre, e.TipoEquipo;";

            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlDataAdapter adaptador = new(consulta, conexion);
            DataTable tabla = new();
            adaptador.Fill(tabla);
            return tabla;
        }

        public DataTable ListarTecnicos()
        {
            const string consulta = @"
                SELECT IdTecnico, Nombre + ' ' + Apellidos + ' - ' + Especialidad AS Descripcion
                FROM dbo.Tecnico
                ORDER BY Apellidos, Nombre;";

            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlDataAdapter adaptador = new(consulta, conexion);
            DataTable tabla = new();
            adaptador.Fill(tabla);
            return tabla;
        }

        public DataTable Listar(int? idEquipo = null, string? estado = null)
        {
            const string consulta = @"
                SELECT o.IdOrden, o.IdEquipo, o.IdTecnico,
                       c.Nombre + ' ' + c.Apellidos AS Cliente,
                       e.TipoEquipo + ' ' + e.Marca + ' ' + e.Modelo AS Equipo,
                       t.Nombre + ' ' + t.Apellidos AS Tecnico,
                       o.FechaIngreso, o.FechaEntrega, o.ProblemaReportado,
                       o.Estado, o.CostoManoObra,
                       DATEDIFF(DAY, CONVERT(date, o.FechaIngreso),
                           CONVERT(date, ISNULL(o.FechaEntrega, GETDATE()))) AS DiasEnTaller
                FROM dbo.OrdenServicio o
                INNER JOIN dbo.Equipo e ON e.IdEquipo=o.IdEquipo
                INNER JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente
                INNER JOIN dbo.Tecnico t ON t.IdTecnico=o.IdTecnico
                WHERE (@IdEquipo IS NULL OR o.IdEquipo=@IdEquipo)
                  AND (@Estado IS NULL OR o.Estado=@Estado)
                ORDER BY o.FechaIngreso DESC, o.IdOrden DESC;";

            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlCommand comando = new(consulta, conexion);
            comando.Parameters.Add("@IdEquipo", SqlDbType.Int).Value =
                idEquipo.HasValue ? (object)idEquipo.Value : DBNull.Value;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value =
                string.IsNullOrWhiteSpace(estado) ? DBNull.Value : estado;
            using SqlDataAdapter adaptador = new(comando);
            DataTable tabla = new();
            adaptador.Fill(tabla);
            return tabla;
        }
    }
}
