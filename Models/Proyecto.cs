namespace JwtMySqlDemo.Models
{
    public class Proyecto
    {
        public string IdProyecto { get; set; } = null!;
        public long? IdPlataforma { get; set; }
        public long? IdFuenteSql { get; set; }
        public string? Razon_social { get; set; }
        public string? Nombre_comercial { get; set; }
        public string? Cabecera { get; set; }


        public Plataforma? Plataforma { get; set; }
        public FuenteDatosSql? FuenteSql { get; set; }
        public ICollection<Reporte> Reportes { get; set; } = new List<Reporte>();

    }
}
