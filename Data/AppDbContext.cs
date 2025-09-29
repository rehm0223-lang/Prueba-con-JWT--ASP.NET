using JwtMySqlDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace JwtMySqlDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users => Set<User>();
        public DbSet<Proyecto> Proyectos => Set<Proyecto>();
        public DbSet<Plataforma> Plataformas => Set<Plataforma>();
        public DbSet<FuenteDatosSql> FuentesDatosSql => Set<FuenteDatosSql>();
        public DbSet<Repositorio> Repósitorios => Set<Repositorio>();
        public DbSet<RepositorioSql> RepositoriosSql => Set<RepositorioSql>();
        public DbSet<Reporte> Reportes => Set<Reporte>();
        public DbSet<ParametroReporte> ParametroReportes => Set<ParametroReporte>();
        public DbSet<LogEjecucion> LogsEjecucion => Set<LogEjecucion>();
        public DbSet<ReportePlataforma> ReportesPlataforma => Set<ReportePlataforma>();
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        
            
        
        
        
        
        
        }
    }
}
