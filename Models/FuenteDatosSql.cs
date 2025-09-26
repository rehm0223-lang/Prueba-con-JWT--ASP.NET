namespace JwtMySqlDemo.Models
{
    public class FuenteDatosSql
    {
        public long IdFuenteSql { get; set; }
        public string? Nombre { get; set; }
        public string? Tipo { get; set; }
        public string? Host { get; set; }
        public string? Port { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? DbName { get; set; }

        public ICollection<Proyecto> Proyectos { get; set; } = new List<Proyecto>();
    }
}
