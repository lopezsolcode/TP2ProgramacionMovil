namespace DemoComponentes.Models
{
    public class Persona
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty; // string.empty para inicializarlo vacio y no se queje de que es nulo.
        public string Domicilio { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string RutaImagen { get; set; } = string.Empty;
    }
}

