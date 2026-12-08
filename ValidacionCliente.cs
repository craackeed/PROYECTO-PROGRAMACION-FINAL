using System.Net.Mail;

namespace PROYECTO_PROGRAMACION_DSCV__1
{
    public static class ValidacionCliente
    {
        public static string ValidarTelefono(string telefono)
        {
            if (telefono.Length != 8 || !telefono.All(caracter => caracter >= '0' && caracter <= '9'))
                return "El teléfono debe tener exactamente 8 dígitos.";
            return string.Empty;
        }

        public static string ValidarDatos(string cedula, string nombre, string apellidos, string telefono, string correo)
        {
            if (string.IsNullOrWhiteSpace(cedula) || cedula.Length != 9 ||
                !cedula.All(caracter => caracter >= '0' && caracter <= '9'))
                return "La cédula debe tener exactamente 9 dígitos.";
            if (string.IsNullOrWhiteSpace(nombre))
                return "Escribe el nombre del cliente.";
            if (string.IsNullOrWhiteSpace(apellidos))
                return "Escribe los apellidos del cliente.";

            string errorTelefono = ValidarTelefono(telefono);
            if (errorTelefono.Length > 0)
                return errorTelefono;

            if (!string.IsNullOrWhiteSpace(correo))
            {
                try
                {
                    _ = new MailAddress(correo.Trim());
                }
                catch (FormatException)
                {
                    return "Escribe un correo electrónico válido.";
                }
            }

            return string.Empty;
        }
    }
}
