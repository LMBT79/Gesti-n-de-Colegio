using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace GestionColegio.Modelo
{
    public partial class GestionColegioContext : DbContext
    {
        public GestionColegioContext()
        {
        }

        public GestionColegioContext(DbContextOptions<GestionColegioContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Curso> Cursos { get; set; }
        public virtual DbSet<Estudiante> Estudiantes { get; set; }
        public virtual DbSet<Matriculacion> Matriculaciones { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                optionsBuilder.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 25)));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");

            modelBuilder.Entity<Curso>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PRIMARY");
                entity.ToTable("cursos");

                entity.Property(e => e.Id).HasColumnType("int(11)").HasColumnName("ID");
                entity.Property(e => e.Descripcion).HasColumnType("text");
                entity.Property(e => e.NombreCurso).HasMaxLength(150);
            });

            modelBuilder.Entity<Estudiante>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PRIMARY");
                entity.ToTable("estudiantes");

                entity.Property(e => e.Id).HasColumnType("int(11)").HasColumnName("ID");
                entity.Property(e => e.Apellido).HasMaxLength(100);
                entity.Property(e => e.Edad).HasColumnType("int(11)");
                entity.Property(e => e.Nombre).HasMaxLength(100);
            });

            modelBuilder.Entity<Matriculacion>(entity =>
            {
                entity.HasKey(e => new { e.EstudianteId, e.CursoId })
                    .HasName("PRIMARY")
                    .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

                entity.ToTable("matriculacion");

                entity.HasIndex(e => e.CursoId, "CursoID");

                entity.Property(e => e.EstudianteId).HasColumnType("int(11)").HasColumnName("EstudianteID");
                entity.Property(e => e.CursoId).HasColumnType("int(11)").HasColumnName("CursoID");
                entity.Property(e => e.FechaMatriculacion)
                    .HasDefaultValueSql("current_timestamp()")
                    .HasColumnType("datetime");

                entity.HasOne(d => d.Curso).WithMany(p => p.Matriculaciones)
                    .HasForeignKey(d => d.CursoId)
                    .HasConstraintName("matriculacion_ibfk_2");

                entity.HasOne(d => d.Estudiante).WithMany(p => p.Matriculaciones)
                    .HasForeignKey(d => d.EstudianteId)
                    .HasConstraintName("matriculacion_ibfk_1");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
