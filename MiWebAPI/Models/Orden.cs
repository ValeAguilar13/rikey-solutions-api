namespace MiWebAPI.Models
{
    public class OrdenIngreso
    {
        public string Folio { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Imei { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Firma { get; set; } = string.Empty;
        public string Falla { get; set; } = string.Empty;
        public string Servicio { get; set; } = string.Empty;
        public string Refaccion { get; set; } = string.Empty;
        public decimal Costo { get; set; }
        public int IdUsuario { get; set; }
    }

    public class Orden
    {
        public int IdOrden { get; set; }
        public string Folio { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Imei { get; set; } = string.Empty;
        public string Falla { get; set; } = string.Empty;
        public string Servicio { get; set; } = string.Empty;
        public string Refaccion { get; set; } = string.Empty;
        public decimal Costo { get; set; }
        public int IdStatus { get; set; }
        public string Estatus { get; set; } = string.Empty;
    }

    public class StatusItem
    {
        public int IdStatus { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class HistorialStatusItem
    {
        public int IdOrden { get; set; }
        public int IdStatus { get; set; }
        public string StatusNombre { get; set; } = string.Empty;
        public DateTime FechaCambio { get; set; }
    }

    public class CambioStatusRequest
    {
        public int IdOrden { get; set; }
        public int IdStatus { get; set; }
    }
}