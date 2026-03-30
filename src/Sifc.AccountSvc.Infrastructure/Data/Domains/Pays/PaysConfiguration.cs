using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sifc.AccountSvc.Domain.MembersAggregate;
using Sifc.AccountSvc.Domain.PaysAggregate;
namespace Sifc.AccountSvc.Infrastructure.Data.Domains.Pays;
internal class PaysConfiguration : IEntityTypeConfiguration<Domain.PaysAggregate.Pays>
{
    public void Configure(EntityTypeBuilder<Domain.PaysAggregate.Pays> builder)
    {
        builder.ToTable("Pays");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(id => id.Value, value => PaysId.FromValue(value));

        builder.Property(sn => sn.Libelle)
            .IsRequired();

        builder.Property(sn => sn.Code)
            .IsRequired();

        builder.Property(sn => sn.Nationalite)
        .IsRequired(false);
    }
}
