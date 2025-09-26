namespace JwtMySqlDemo.Models
{
    public class Repositorio
    {
        public long Idrepositorio { get; set; }
        public string? Nombre { get; set; }
        public string? Tipo { get; set; }
        public RepositorioSql? RepositorioSql { get; set; }

        public ICollection<Reporte> Reportes { get; set; } = new List<Reporte>();
    }
}
