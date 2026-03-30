using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sifc.AccountSvc.Domain.RoleAggregate;

namespace Sifc.AccountSvc.Infrastructure.Data.Domains.Roles;
internal class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(sn => sn.Id);
        builder.Property(sn => sn.Id)
            .HasConversion(snRole => snRole.Value, dbId => RoleId.FromValue(dbId));

        builder.Property(sn => sn.Code).
            IsRequired();

        builder.Property(sn => sn.Groupe)
           .HasConversion(
               v => string.Join(';', v ?? Array.Empty<string>()),
               v => v.Split(';', StringSplitOptions.RemoveEmptyEntries))
           .IsRequired(false);

        builder.Property(sn => sn.Permissions)
           .HasConversion(
               v => string.Join(';', v ?? Array.Empty<string>()),
               v => v.Split(';', StringSplitOptions.RemoveEmptyEntries))
           .IsRequired(false);

        builder.Property(sn => sn.Intitule)
            .IsRequired();

        builder.Property(sn => sn.Workflow)
            .IsRequired();

        builder.Property(sn => sn.CodeTypeActeur)
            .IsRequired();

        builder.OwnsOne(sn => sn.TypedActeur)
            .Property(p => p.Value)
                .HasColumnName("TypedActeur")
                .IsRequired();

        builder.OwnsOne(x => x.Portee)
           .Property(p => p.Value)
                 .HasColumnName("Portee")
                .IsRequired();

        builder.HasIndex(sn => sn.Code)
            .IsUnique();
    }
}
