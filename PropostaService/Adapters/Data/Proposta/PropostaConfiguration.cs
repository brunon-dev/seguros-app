using E = Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Proposta
{
    public class PropostaConfiguration : IEntityTypeConfiguration<E.Proposta>
    {
        public void Configure(EntityTypeBuilder<E.Proposta> builder)
        {
            builder.HasKey(x => x.Id);
        }
    }
}
