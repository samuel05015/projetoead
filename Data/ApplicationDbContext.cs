using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using eadprojeto.Models;

namespace eadprojeto.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração de chave primária composta para Matricula
            modelBuilder.Entity<Matricula>()
                .HasKey(m => new { m.AlunoId, m.CursoId });

            // Configuração de relacionamentos
            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Aluno)
                .WithMany(a => a.Matriculas)
                .HasForeignKey(m => m.AlunoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Curso)
                .WithMany(c => c.Matriculas)
                .HasForeignKey(m => m.CursoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuração de precisão para campos decimais
            modelBuilder.Entity<Curso>()
                .Property(c => c.PrecoBase)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Matricula>()
                .Property(m => m.PrecoPago)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Matricula>()
                .Property(m => m.NotaFinal)
                .HasPrecision(18, 2);

            // Configuração para o tipo data/hora (usando UTC para armazenamento)
            modelBuilder.Entity<Matricula>()
                .Property(m => m.Data)
                .HasColumnType("timestamp with time zone");
        }
    }
}