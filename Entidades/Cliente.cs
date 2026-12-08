namespace PROYECTO_PROGRAMACION_DSCV__1.Entidades
{
    public sealed class Cliente : Persona
    {
        public int IdCliente
        {
            get => Id;
            set => Id = value;
        }

        public string? Correo { get; set; }
    }
}
