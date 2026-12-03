namespace MiWebAPI.Models
{
    public class USUARIO
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Contraseña { get; set; } = string.Empty;
        public bool Verificado { get; set; } = true;
        public DateTime? FechaUltimaModificacion { get; set; }
    }

    public class LoginRequest
    {
        public string Correo { get; set; } = string.Empty;
        public string Contraseña { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegistroUsuarioRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Contraseña { get; set; } = string.Empty;
    }

    public class VerificacionCodigoRequest
    {
        public int IdUsuario { get; set; }
        public string Codigo { get; set; } = string.Empty;
    }
}