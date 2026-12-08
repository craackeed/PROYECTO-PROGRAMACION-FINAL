namespace PROYECTO_PROGRAMACION_DSCV__1.Entidades
{
    public sealed class Equipo
    {
        public int IdEquipo { get; set; }
        public int IdCliente { get; set; }
        public string TipoEquipo { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
    }
}
