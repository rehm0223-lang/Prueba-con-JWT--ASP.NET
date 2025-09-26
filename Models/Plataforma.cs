namespace JwtMySqlDemo.Models
{
    public class Plataforma
    {
        public long IdPlataforma { get; set; }
        public string? Nombre { get; set; }

        public ICollection<Proyecto> Proyectos { get; set; } = new List<Proyecto>();

        public ICollection<ReportePlataforma> ReportePlataformas { get; set; } = new List<ReportePlataforma>();
    }
}
