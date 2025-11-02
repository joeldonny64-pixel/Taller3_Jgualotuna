namespace Taller3_Jgualotuna.Models
{
    public class Contacto
    {
        public string TipoIdentificacion { get; set; } = string.Empty;
        public string Identificacion { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; } = DateTime.Now;
        public string Correo { get; set; } = string.Empty;
        public double Salario { get; set; }
    }
}
