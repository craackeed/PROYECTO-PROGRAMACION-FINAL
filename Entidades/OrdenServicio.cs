namespace PROYECTO_PROGRAMACION_DSCV__1.Entidades
{
    public sealed class OrdenServicio
    {
        public int IdOrden { get; set; }
        public int IdEquipo { get; set; }
        public int IdTecnico { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public string ProblemaReportado { get; set; } = string.Empty;
        public string Estado { get; set; } = "Recibido";
        public decimal CostoManoObra { get; set; }

        public int DiasEnTaller
        {
            get
            {
                DateTime fechaFinal = (FechaEntrega ?? DateTime.Now).Date;
                return Math.Max(0, (fechaFinal - FechaIngreso.Date).Days);
            }
        }
    }
}
