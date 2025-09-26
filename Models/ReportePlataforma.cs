namespace JwtMySqlDemo.Models
{
    public class ReportePlataforma
    {
        public long IdReportePlataforma { get; set; }
        public long? IdPlataforma { get; set; }
        public long? IdReporte { get; set; }

        public Plataforma? Plataforma { get; set; }
        public Reporte? Reporte { get; set; }

    }
}
