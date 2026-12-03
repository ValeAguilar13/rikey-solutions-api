public class AsignarRefaccionRequest
{
    public int IdOrden { get; set; }
    public string IdRefaccion { get; set; } = string.Empty;
    public decimal? Costo { get; set; }
}