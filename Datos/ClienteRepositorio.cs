using Microsoft.Data.SqlClient;
using System.Data;
using PROYECTO_PROGRAMACION_DSCV__1.Entidades;

namespace PROYECTO_PROGRAMACION_DSCV__1.Datos
{
    public sealed class ClienteRepositorio
    {
        public DataTable Listar(string busqueda = "")
        {
            const string consulta = @"
                SELECT IdCliente, Cedula, Nombre, Apellidos, Telefono, Correo
                FROM dbo.Cliente
                WHERE @Busqueda = ''
                   OR Cedula LIKE @Filtro
                   OR Nombre LIKE @Filtro
                   OR Apellidos LIKE @Filtro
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

        public void Guardar(Cliente cliente)
        {
            const string consulta = @"
                INSERT INTO dbo.Cliente (Cedula, Nombre, Apellidos, Telefono, Correo)
                VALUES (@Cedula, @Nombre, @Apellidos, @Telefono, @Correo);";
            EjecutarConCliente(consulta, cliente);
        }

        public void Modificar(Cliente cliente)
        {
            const string consulta = @"
                UPDATE dbo.Cliente
                SET Cedula = @Cedula,
                    Nombre = @Nombre,
                    Apellidos = @Apellidos,
                    Telefono = @Telefono,
                    Correo = @Correo
                WHERE IdCliente = @IdCliente;";

            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlCommand comando = new(consulta, conexion);
            AgregarParametrosCliente(comando, cliente);
            comando.Parameters.Add("@IdCliente", SqlDbType.Int).Value = cliente.IdCliente;
            conexion.Open();
            if (comando.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("No se encontró el cliente que deseas modificar.");
        }

        public void Eliminar(int idCliente)
        {
            const string consulta = "DELETE FROM dbo.Cliente WHERE IdCliente = @IdCliente;";
            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlCommand comando = new(consulta, conexion);
            comando.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;
            conexion.Open();
            if (comando.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("No se encontró el cliente que deseas eliminar.");
        }

        private static void EjecutarConCliente(string consulta, Cliente cliente)
        {
            using SqlConnection conexion = ConexionBD.CrearConexion();
            using SqlCommand comando = new(consulta, conexion);
            AgregarParametrosCliente(comando, cliente);
            conexion.Open();
            comando.ExecuteNonQuery();
        }

        private static void AgregarParametrosCliente(SqlCommand comando, Cliente cliente)
        {
            comando.Parameters.Add("@Cedula", SqlDbType.VarChar, 9).Value = cliente.Cedula;
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = cliente.Nombre;
            comando.Parameters.Add("@Apellidos", SqlDbType.VarChar, 80).Value = cliente.Apellidos;
            comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 8).Value = cliente.Telefono;
            comando.Parameters.Add("@Correo", SqlDbType.VarChar, 100).Value =
                string.IsNullOrWhiteSpace(cliente.Correo) ? DBNull.Value : cliente.Correo.Trim();
        }
    }
}
