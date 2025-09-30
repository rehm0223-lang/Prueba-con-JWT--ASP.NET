using JwtMySqlDemo.Data;
using JwtMySqlDemo.DTOs;
using JwtMySqlDemo.Models;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace JwtMySqlDemo.Services
{
    public class ReportService : IReportService
    {
        private readonly AppDbContext _db;

        public ReportService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ReporteResponse> EjecutarReporteAsync(string codigoProyecto, long idReporte, long idPlataforma, Dictionary<string, object>? parametros = null)
        {
            var proyecto = await _db.Proyectos
                .Include(p => p.FuenteSql)
                .FirstOrDefaultAsync(p => p.IdProyecto == codigoProyecto && p.IdPlataforma == idPlataforma);

            if (proyecto == null || proyecto.FuenteSql == null)
                throw new Exception("Proyecto o fuente SQL no encontrados");

            var reporte = await _db.Reportes
                .Include(r => r.Repositorio)
                .ThenInclude(rp => rp!.RepositorioSql)
                .Include(r => r.Parametros)
                .FirstOrDefaultAsync(r => r.IdReporte == idReporte);

            if (reporte == null)
                throw new Exception("Reporte no encontrado");

            if (reporte.Repositorio == null || reporte.Repositorio.RepositorioSql == null)
                throw new Exception("El reporte no tiene una sentencia SQL configurada");

            var sql = reporte.Repositorio.RepositorioSql.SentenciaSql ?? throw new Exception("Sentencia SQL vacía");

            var connectionString = $"Server={proyecto.FuenteSql.Host};Port={proyecto.FuenteSql.Port};Database={proyecto.FuenteSql.DbName};Uid={proyecto.FuenteSql.Username};Pwd={proyecto.FuenteSql.Password};";

            var resultado = new List<Dictionary<string, object>>();

            using (var conn = new MySqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using var cmd = new MySqlCommand(sql, conn);

                if (parametros != null)
                {
                    foreach (var p in parametros)
                        cmd.Parameters.AddWithValue($"@{p.Key}", p.Value);
                }

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var fila = new Dictionary<string, object>();
                    for (int i = 0; i < reader.FieldCount; i++)
                        fila[reader.GetName(i)] = reader.IsDBNull(i) ? null! : reader.GetValue(i);
                    resultado.Add(fila);
                }
            }

            var log = new LogEjecucion
            {
                IdReporte = reporte.IdReporte,
                FechaEjecucion = DateTime.UtcNow,
                Usuario = "sistema", 
                ParametrosUsados = parametros != null ? System.Text.Json.JsonSerializer.Serialize(parametros) : null
            };
            _db.LogsEjecucion.Add(log);
            await _db.SaveChangesAsync();

            return new ReporteResponse(reporte.IdReporte, reporte.Nombre!, resultado);
        }
    }
}
