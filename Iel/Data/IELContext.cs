using IEL.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace IEL.Web.Data
{
    public class IELContext : DbContext
    {
        public IELContext(DbContextOptions<IELContext> options) : base(options) { }

        public DbSet<Estudante> Estudantes => Set<Estudante>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Estudante>(e =>
            {
                e.Property(p => p.Nome).HasMaxLength(100).IsRequired();
                e.Property(p => p.CPF).HasMaxLength(14).IsRequired();
                e.Property(p => p.Endereco).HasMaxLength(200);
                e.HasIndex(p => p.CPF).IsUnique();
            });
        }
    }
}