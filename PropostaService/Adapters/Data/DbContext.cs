using E = Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Data.Proposta;

namespace Data
{
    public class DbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbContext(DbContextOptions<DbContext> options) : base(options) { }

        public virtual DbSet<E.Proposta> Propostas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PropostaConfiguration());
        }
    }
}
