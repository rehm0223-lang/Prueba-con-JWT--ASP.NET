using JwtMySqlDemo.DTOs;

namespace JwtMySqlDemo.Services
{
    public interface IReportService
    {
        Task<ReporteResponse> EjecutarReporteAsync(string codigoProyecto, long idReporte, long idPlataforma, Dictionary<string, object>? parametros = null);
    }
}
