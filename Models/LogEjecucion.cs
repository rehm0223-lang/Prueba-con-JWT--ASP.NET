namespace JwtMySqlDemo.Models
{
    public class LogEjecucion
    {
        public long IdLog { get; set; }
        public long? IdReporte { get; set; }
        public DateTime? FechaEjecucion { get; set; }
        public string? Usuario { get; set; }
        public string? ParametrosUsados { get; set; }
        public string? MensajeError { get; set; }

        public Reporte? Reporte { get; set; }


    }
}
