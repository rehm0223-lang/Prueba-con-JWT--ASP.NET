namespace JwtMySqlDemo.DTOs
{
    public record ReporteResponse(long IdReporte, string Nombre, List<Dictionary<string, object>> Datos);
}
