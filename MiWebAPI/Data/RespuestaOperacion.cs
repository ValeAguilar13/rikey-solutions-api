namespace MiWebAPI.Data
{
    public class RespuestaOperacion
    {
        public bool Exito { get; internal set; }
        public string Mensaje { get; internal set; }
        public int Objeto { get; internal set; }
    }
}