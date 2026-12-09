using Microsoft.EntityFrameworkCore;
using SistemaTesis.Models;

namespace SistemaTesis.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options) 
        { 
        }

        public DbSet<Docente> Docentes { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Resolucion> Resoluciones { get; set; }
        public DbSet<Tesis> Tesis { get; set; }
        public DbSet<TesisEstudiante> TesisEstudiantes { get; set; }
        public DbSet<Sede> Sedes { get; set; }
        public DbSet<Modalidad> Modalidades { get; set; }
        public DbSet<ResolucionDocenteCargo> ResolucionDocenteCargos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        [DbFunction("unaccent", IsBuiltIn = true)]
        public static string Unaccent(string text) => throw new NotSupportedException();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Registrar la función unaccent de PostgreSQL en el modelo de EF Core
            modelBuilder.HasDbFunction(typeof(ApplicationDbContext)
                .GetMethod(nameof(Unaccent), new[] { typeof(string) })!)
                .HasName("unaccent")
                .IsBuiltIn(true);

            // Mapeo explícito de tablas y columnas según el esquema de PostgreSQL

            modelBuilder.Entity<Resolucion>(entity =>
            {
                entity.ToTable("resolucion");
                entity.HasKey(e => e.IdDocumento); 
                entity.Property(e => e.IdDocumento).HasColumnName("id_resolucion");
                entity.Property(e => e.NumeroResolucion).HasColumnName("numero_resolucion");
                entity.Property(e => e.FechaEmision).HasColumnName("fecha_emision");
                entity.Property(e => e.IdTesis).HasColumnName("id_tesis");
                entity.Property(e => e.IdTipoResolucion).HasColumnName("id_tipo_resolucion");
                entity.Property(e => e.IdTipoTramite).HasColumnName("id_tipo_tramite");
            });

            modelBuilder.Entity<Tesis>(entity =>
            {
                entity.ToTable("tesis");
                entity.HasKey(e => e.IdTesis);
                entity.Property(e => e.IdTesis).HasColumnName("id_tesis");
                entity.Property(e => e.Titulo).HasColumnName("titulo");
                entity.Property(e => e.AnioSustentacion).HasColumnName("anio_sustentacion");
                entity.Property(e => e.EstadoSustentacion).HasColumnName("estado_sustentacion");
                entity.Property(e => e.FechaSustentacion).HasColumnName("fecha_sustentacion");
                entity.Property(e => e.IdModalidad).HasColumnName("id_modalidad");
                entity.Property(e => e.IdSede).HasColumnName("id_sede");
            });

            modelBuilder.Entity<Sede>(entity =>
            {
                entity.ToTable("sede");
                entity.HasKey(e => e.IdSede);
                entity.Property(e => e.IdSede).HasColumnName("id_sede");
                entity.Property(e => e.NombreSede).HasColumnName("nombre_sede");
            });

            modelBuilder.Entity<Modalidad>(entity =>
            {
                entity.ToTable("modalidad");
                entity.HasKey(e => e.IdModalidad);
                entity.Property(e => e.IdModalidad).HasColumnName("id_modalidad");
                entity.Property(e => e.Nombre).HasColumnName("nombre_modalidad");
            });

            modelBuilder.Entity<Estudiante>(entity =>
            {
                entity.ToTable("estudiante");
                entity.HasKey(e => e.IdEstudiante);
                entity.Property(e => e.IdEstudiante).HasColumnName("id_estudiante");
                entity.Property(e => e.Nombres).HasColumnName("nombres");
                entity.Property(e => e.Apellidos).HasColumnName("apellidos");
            });

            modelBuilder.Entity<Docente>(entity =>
            {
                entity.ToTable("docente");
                entity.HasKey(e => e.IdDocente);
                entity.Property(e => e.IdDocente).HasColumnName("id_docente");
                entity.Property(e => e.NumeroOrden).HasColumnName("numero_orden");
                entity.Property(e => e.Nombres).HasColumnName("nombres");
                entity.Property(e => e.Apellidos).HasColumnName("apellidos");
            });

            // Llave compuesta para la tabla intermedia N:M de tesis_estudiante
            modelBuilder.Entity<TesisEstudiante>(entity =>
            {
                entity.ToTable("tesis_estudiante");
                entity.HasKey(te => new { te.IdTesis, te.IdEstudiante });
                entity.Property(te => te.IdTesis).HasColumnName("id_tesis");
                entity.Property(te => te.IdEstudiante).HasColumnName("id_estudiante");
            });

            // Llave compuesta para la tabla intermedia resolucion_docente_cargo
            modelBuilder.Entity<ResolucionDocenteCargo>(entity =>
            {
                entity.ToTable("resolucion_docente_cargo");
                entity.HasKey(rd => new { rd.IdResolucion, rd.IdDocente, rd.IdCargo });
                entity.Property(rd => rd.IdResolucion).HasColumnName("id_resolucion");
                entity.Property(rd => rd.IdDocente).HasColumnName("id_docente");
                entity.Property(rd => rd.IdCargo).HasColumnName("id_cargo");
            });

            // Mapeo de la tabla de usuarios para autenticación y autorización
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuario");
                entity.HasKey(e => e.IdUsuario);
                entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
                entity.Property(e => e.NombreCompleto).HasColumnName("nombre_completo").HasMaxLength(150).IsRequired();
                entity.Property(e => e.Correo).HasColumnName("correo").HasMaxLength(150).IsRequired();
                entity.Property(e => e.PasswordHash).HasColumnName("password_hash").IsRequired();
                entity.Property(e => e.Rol).HasColumnName("rol").HasMaxLength(30).IsRequired();
                entity.Property(e => e.Activo).HasColumnName("activo").HasDefaultValue(true);
                entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion").HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(e => e.Correo).IsUnique();
            });
        }
    }
}