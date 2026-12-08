using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_MonteroCamilo.Models;

namespace ProyectoFinal_MonteroCamilo.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Carrera> Carreras => Set<Carrera>();
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<Docente> Docentes => Set<Docente>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<CarreraCurso> CarreraCursos => Set<CarreraCurso>();
    public DbSet<PeriodoMatricula> Periodos => Set<PeriodoMatricula>();
    public DbSet<OfertaCurso> OfertasCurso => Set<OfertaCurso>();
    public DbSet<Matricula> Matriculas => Set<Matricula>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Carrera>().HasIndex(c => c.Codigo).IsUnique();
        b.Entity<Curso>().HasIndex(c => c.Codigo).IsUnique();
        b.Entity<Docente>().HasIndex(d => d.Correo).IsUnique();
        b.Entity<Estudiante>().HasIndex(e => e.Cedula).IsUnique();
        b.Entity<PeriodoMatricula>().HasIndex(p => p.Nombre).IsUnique();

        b.Entity<CarreraCurso>().HasKey(x => new { x.CarreraId, x.CursoId });

        b.Entity<Curso>()
            .HasMany(c => c.Prerrequisitos)
            .WithMany(c => c.EsPrerrequisitoDe)
            .UsingEntity<Dictionary<string, object>>(
                "CursoPrerrequisito",
                j => j.HasOne<Curso>().WithMany().HasForeignKey("PrerrequisitoId").OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne<Curso>().WithMany().HasForeignKey("CursoId").OnDelete(DeleteBehavior.Restrict));

        b.Entity<Estudiante>()
            .HasOne<IdentityUser>().WithOne()
            .HasForeignKey<Estudiante>(e => e.UserId);

        b.Entity<Estudiante>()
            .HasOne(e => e.Carrera).WithMany(c => c.Estudiantes)
            .HasForeignKey(e => e.CarreraId).OnDelete(DeleteBehavior.Restrict);

        // Ofertas: un curso se oferta una sola vez por periodo
        b.Entity<OfertaCurso>().HasIndex(o => new { o.CursoId, o.PeriodoMatriculaId }).IsUnique();

        b.Entity<OfertaCurso>()
            .HasOne(o => o.Curso).WithMany(c => c.Ofertas)
            .HasForeignKey(o => o.CursoId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<OfertaCurso>()
            .HasOne(o => o.PeriodoMatricula).WithMany(p => p.Ofertas)
            .HasForeignKey(o => o.PeriodoMatriculaId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<OfertaCurso>()
            .HasOne(o => o.Docente).WithMany(d => d.Ofertas)
            .HasForeignKey(o => o.DocenteId).OnDelete(DeleteBehavior.Restrict);

        // Matrículas: un estudiante no repite la misma oferta
        b.Entity<Matricula>().HasIndex(m => new { m.EstudianteId, m.OfertaCursoId }).IsUnique();

        b.Entity<Matricula>()
            .HasOne(m => m.Estudiante).WithMany(e => e.Matriculas)
            .HasForeignKey(m => m.EstudianteId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Matricula>()
            .HasOne(m => m.OfertaCurso).WithMany(o => o.Matriculas)
            .HasForeignKey(m => m.OfertaCursoId).OnDelete(DeleteBehavior.Restrict);
    }
}