using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AccountSvc.Domain.DocumentExigibleAggregate;
using Sifc.AccountSvc.Domain.PaysAggregate;

namespace Sifc.AccountSvc.Infrastructure.Data.Domains.DemandeCreationAccounts;
public class DemandeCreationAccountConfiguration : IEntityTypeConfiguration<DemandeCreationAccount>
{
    public void Configure(EntityTypeBuilder<DemandeCreationAccount> builder)
    {
        builder.ToTable("DemandeCreationAccounts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(id => id.Value, value => DemandeCreationAccountId.FromValue(value));

        builder.Property(x => x.NumDemandeCreation).IsRequired();
        builder.HasIndex(x => x.NumDemandeCreation).IsUnique();
        builder.Property(x => x.KeycloakAccountId);
        builder.HasIndex(x => x.KeycloakAccountId).IsUnique();

        builder.Property(x => x.Email).IsRequired();
        builder.HasIndex(x => x.Email).IsUnique();

        builder.Property(x => x.NodeId).IsRequired();
        builder.OwnsOne(x => x.Status)
                   .Property(p => p.Value)
                   .HasColumnName("Status")
                   .IsRequired();

        builder.OwnsOne(x => x.Typepieces)
                   .Property(p => p.Value)
                   .HasColumnName("Typepieces")
                   .IsRequired();

        builder.Property(x => x.NumeroIdentification).IsRequired();
        builder.HasIndex(x => x.NumeroIdentification).IsUnique();
        builder.Property(x => x.Email).IsRequired();


        builder.OwnsMany(x => x.Fichiers, fichier =>
        {
            fichier.WithOwner().HasForeignKey("DemandeCreationAccountId");
            fichier.ToTable("DemandeCreationAccountFichiers");
            fichier.HasKey(f => f.Id);
            fichier.Property(f => f.Id)
                .HasConversion(id => id.Value, value => FichierId.FromValue(value));
            fichier.Property(f => f.NodeId).IsRequired();
            fichier.Property(f => f.FileName).IsRequired();
            fichier.OwnsOne(f=> f.Typepieces)
                  .Property(p => p.Value)
                  .HasColumnName("Typepieces")
                  .IsRequired();

            fichier.OwnsOne(f => f.Status)
                .Property(p => p.Value)
                .HasColumnName("Status");
           
        });



        builder.OwnsMany(x => x.DemandeCreationAccountHistoriques, fichier =>
        {
            fichier.WithOwner().HasForeignKey("DemandeCreationAccountId");
            fichier.ToTable("DemandeCreationAccountHistoriques");
            fichier.HasKey(f => f.Id);
            fichier.Property(f => f.Id)
                .HasConversion(id => id.Value, value => DemandeCreationAccountHistoriqueId.FromValue(value));
            fichier.Property(f => f.Motif);
            fichier.Property(f => f.ValidatorId).IsRequired();
            fichier.OwnsOne(f => f.AncienStatut)
                .Property(p => p.Value)
                .HasColumnName("AncienStatut");
            fichier.OwnsOne(f => f.NouveauStatut)
               .Property(p => p.Value)
               .HasColumnName("NouveauStatut");

        });

        builder.HasDiscriminator(x => x.Type)
               .HasValue<PersonnePhysique>(TypeAccount.PersonnePhysique)
               .HasValue<PersonneMorale>(TypeAccount.PersonneMorale);

    }


    public class PersonnePhysiqueConfiguration : IEntityTypeConfiguration<PersonnePhysique>
    {
        public void Configure(EntityTypeBuilder<PersonnePhysique> builder)
        {
            builder.Property(x => x.Nom)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Prenom)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(x => x.Etranger)  
            .IsRequired();

            builder.Property(x => x.PaysId)
            .HasConversion(id => id.Value, value => PaysId.FromValue(value));
         

            builder.Property(x => x.LieuNaissance)
              .HasMaxLength(100)
              .IsRequired();


            builder.OwnsOne(x => x.Sexe)
             .Property(p => p.Value)
             .HasColumnName("Sexe")
             .IsRequired();

            builder.Property(x => x.DateNaissance)
       .IsRequired();

        }
    }

    public class PersonneMoraleConfiguration : IEntityTypeConfiguration<PersonneMorale>
    {
        public void Configure(EntityTypeBuilder<PersonneMorale> builder)
        {
            builder.Property(x => x.Denomination)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.Adresse)
                .HasMaxLength(500);
              
        }
    }
}
