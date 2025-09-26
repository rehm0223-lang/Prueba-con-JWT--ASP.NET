namespace JwtMySqlDemo.Models
{
    public class ParametroReporte
    {
        public long IdParametro { get; set; }
        public long? IdReporte { get; set; }
        public string? Nombre { get; set; }
        public string? Etiqueta { get; set; }

        public string? TipoDato { get; set; }


        public Reporte? reporte { get; set; };
    }
}
