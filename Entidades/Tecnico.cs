namespace PROYECTO_PROGRAMACION_DSCV__1.Entidades
{
    public sealed class Tecnico : Persona
    {
        public int IdTecnico
        {
            get => Id;
            set => Id = value;
        }

        public string Especialidad { get; set; } = string.Empty;
    }
}
