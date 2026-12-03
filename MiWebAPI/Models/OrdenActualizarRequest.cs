namespace MiWebAPI.Models
{
    public class OrdenActualizarRequest
    {
        public int IdOrden { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string ApellidoCliente { get; set; } = string.Empty;
        public string TelefonoCliente { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Imei { get; set; } = string.Empty;
        public string DescripcionDeFalla { get; set; } = string.Empty;
        public string Servicio { get; set; } = string.Empty;
        public decimal Costo { get; set; }
    }
}

