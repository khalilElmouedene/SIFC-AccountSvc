using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sifc.AccountSvc.Domain.CommuneAggregate;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AccountSvc.Domain.MembersAggregate;

namespace Sifc.AccountSvc.Infrastructure.Data.Domains.Members;
internal class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(id => id.Value, value => MemberId.FromValue(value));

        builder.Property(x => x.Nom).IsRequired();
        builder.Property(x => x.KeycloakAccountId);
        builder.Property(x => x.Prenom).IsRequired();


        builder.Property(x => x.DateNaissance);
        builder.Property(x => x.NodeId);
        builder.Property(x => x.PhoneNumber).IsRequired();
        builder.Property(x => x.Username).IsRequired();
        builder.Property(x => x.NumeroIdentification).IsRequired();
        builder.HasIndex(x => x.Username).IsUnique();
        builder.HasIndex(x => x.KeycloakAccountId).IsUnique();

        builder.Property(x => x.Status)
                    .IsRequired();

        builder.OwnsOne(f => f.Sexe)
                  .Property(p => p.Value)
                  .HasColumnName("Sexe")
                  .IsRequired();
        
        builder.OwnsOne(f => f.TypeIdentification)
                  .Property(p => p.Value)
                  .HasColumnName("TypeIdentification")
                  .IsRequired();


        builder.OwnsMany(x => x.MemberFichiers, fichier =>
        {
            fichier.WithOwner().HasForeignKey("MemberId");
            fichier.ToTable("MemberFichiers");
            fichier.HasKey(f => f.Id);
            fichier.Property(f => f.Id)
                .HasConversion(id => id.Value, value => MemberFichierId.FromValue(value));
            fichier.Property(f => f.NodeId).IsRequired();
            fichier.Property(f => f.FileName).IsRequired();
            fichier.OwnsOne(f => f.TypeFichier)
                  .Property(p => p.Value)
                  .HasColumnName("TypeFichier")
                  .IsRequired();
        });


        builder.OwnsMany(x => x.MemberAccounts, account =>
        {
            account.WithOwner().HasForeignKey("MemberId");
            account.ToTable("MemberAccounts");
            account.HasKey(f => f.Id);
            account.Property(f => f.Id)
                .HasConversion(id => id.Value, value => MemberAccountId.FromValue(value));
            account.Property(f => f.PartiePrenantId).IsRequired();
            account.Property(f => f.Email).IsRequired();
            account.Property(f => f.RoleIds)
                  .HasConversion(
                      v => string.Join(',', v.Select(g => g.ToString())),
                      v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(Guid.Parse)
                            .ToHashSet())
                  .HasColumnName("RoleIds");

                        // Configure ObjectIds as JSON column
            account.Property(f => f.ObjectIds)
                            .HasConversion(
                                v => string.Join(',', v.Select(g => g.ToString())),
                                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                      .Select(Guid.Parse)
                                      .ToHashSet())
                            .HasColumnName("ObjectIds");
        });
    }
}
