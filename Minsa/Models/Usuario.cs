namespace Minsa.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string Usuarios { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Secreto_2fa { get; set; }

        public bool Activo { get; set; }

        public DateTime Fecha_Creacion { get; set; }
    }
}