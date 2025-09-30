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

            //Relaciones de la tabla proyecto
            modelBuilder.Entity<Proyecto>()
                .HasKey(proyecto => proyecto.IdProyecto);

            modelBuilder.Entity<Proyecto>()
                .HasOne(proyecto => proyecto.Plataforma)
                .WithMany(plataforma => plataforma.Proyectos)
                .HasForeignKey(proyecto => proyecto.IdPlataforma);

            //Relaciones de la tabla logs
            modelBuilder.Entity<LogEjecucion>()
                .HasKey(le => le.IdLog);

            modelBuilder.Entity<LogEjecucion>()
                .HasOne(logEjecucion => logEjecucion.Reporte)
                .WithMany(reporte => reporte.Logs)
                .HasForeignKey(logEjecucion => logEjecucion.IdReporte);



            //Relaciones de la tabla de parametro de reportes
            modelBuilder.Entity<ParametroReporte>()
                .HasKey(pr => pr.IdParametro);

            modelBuilder.Entity<ParametroReporte>()
                .HasOne(parametroReporte => parametroReporte.Reporte)
                .WithMany(reporte => reporte.Parametros)
                .HasForeignKey(parametroReporte => parametroReporte.IdReporte);




            //Relaciones de la tabla de reporte
            modelBuilder.Entity<Reporte>()
                .HasKey(r => r.IdReporte);

            modelBuilder.Entity<Reporte>()
                .HasOne(reporte => reporte.Repositorio)
                .WithMany(repositorio => repositorio.Reportes)
                .HasForeignKey(reporte => reporte.IdRepositorio);



            //Relaciones de la tabla de reporte-plataforma
            modelBuilder.Entity<ReportePlataforma>()
                 .HasKey(rp => rp.IdReportePlataforma);

            modelBuilder.Entity<ReportePlataforma>()
                 .HasOne(reportePlataforma => reportePlataforma.Plataforma)
                 .WithMany(plataforma => plataforma.ReportePlataformas)
                 .HasForeignKey(reportePlataforma => reportePlataforma.IdPlataforma);

            modelBuilder.Entity<ReportePlataforma>()
                 .HasOne(reportePlataforma => reportePlataforma.Reporte)
                 .WithMany(reporte => reporte.ReportePlataformas)
                 .HasForeignKey(reportePlataforma => reportePlataforma.IdReporte);


            //Relaciones de la tabla de RepositorioSQL
            modelBuilder.Entity<RepositorioSql>()
                 .HasKey(repositorioSQl => repositorioSQl.IdRepositorioSql);


            modelBuilder.Entity<RepositorioSql>()
               .HasOne(repositorioSQL => repositorioSQL.Repositorio)
               .WithOne(repositorio => repositorio.RepositorioSql)
               .HasForeignKey<RepositorioSql>(repositorioSQL => repositorioSQL.IdRepositorioSql);



        }
    }
}
