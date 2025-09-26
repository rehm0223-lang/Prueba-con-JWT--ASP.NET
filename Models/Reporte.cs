namespace JwtMySqlDemo.Models
{
    public class Reporte
    {
        public long IdReporte { get; set; }
        public long? IdRepositorio { get; set; }
        public string? Nombre { get; set; }
        public string? Categoria { get; set; }
        public string? Detalle { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        public string? UsuarioCreador { get; set; }

        public Repositorio? Repositorio { get; set; }
        public ICollection<ParametroReporte> Parametros { get; set; } = new List<ParametroReporte>();
        public ICollection<LogEjecucion> Logs { get; set; } = new List<LogEjecucion>();
        public ICollection<ReportePlataforma> reportesplataformas { get; set; } = new List<ReportePlataforma>();
    }
}
