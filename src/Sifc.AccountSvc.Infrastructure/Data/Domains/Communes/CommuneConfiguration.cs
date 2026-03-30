using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sifc.AccountSvc.Domain.CommuneAggregate;

namespace Sifc.AccountSvc.Infrastructure.Data.Domains.Communes;
public class CommuneConfiguration : IEntityTypeConfiguration<Commune>
{
    public void Configure(EntityTypeBuilder<Commune> builder)
    {

        builder.ToTable("Communes");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(id => id.Value, value => CommuneId.FromValue(value));

        builder.Property(x => x.Libelle).IsRequired();

    }
}
