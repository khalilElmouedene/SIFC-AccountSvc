using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sifc.AccountSvc.Domain.DocumentExigibleAggregate;

namespace Sifc.AccountSvc.Infrastructure.Data.Domains.DocumentExigibles;

public class DocumentExigibleConfiguration : IEntityTypeConfiguration<DocumentExigible>
{
    public void Configure(EntityTypeBuilder<DocumentExigible> builder)
    {
        builder.ToTable("DocumentExigibles");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(id => id.Value, value => DocumentExigibleId.FromValue(value));

        builder.Property(x => x.Piece).IsRequired();
        builder.Property(x => x.TypeDemandeur).IsRequired();

    }
}
