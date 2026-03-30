using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sifc.AccountSvc.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Communes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Libelle = table.Column<string>(type: "text", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Communes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DemandeCreationAccounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    NodeId = table.Column<string>(type: "text", nullable: false),
                    NumDemandeCreation = table.Column<string>(type: "text", nullable: false),
                    NumeroIdentification = table.Column<string>(type: "text", nullable: false),
                    KeycloakAccountId = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: false),
                    Typepieces = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Denomination = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Adresse = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Nom = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Prenom = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PaysId = table.Column<Guid>(type: "uuid", nullable: true),
                    Etranger = table.Column<bool>(type: "boolean", nullable: true),
                    Sexe = table.Column<string>(type: "text", nullable: true),
                    DateNaissance = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LieuNaissance = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandeCreationAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentExigibles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Piece = table.Column<string>(type: "text", nullable: false),
                    TypeDemandeur = table.Column<string>(type: "text", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentExigibles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PhoneNumber = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Nom = table.Column<string>(type: "text", nullable: false),
                    MemberRole = table.Column<string>(type: "text", nullable: false),
                    Prenom = table.Column<string>(type: "text", nullable: false),
                    Username = table.Column<string>(type: "text", nullable: false),
                    CommuneId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<bool>(type: "boolean", nullable: false),
                    KeycloakAccountId = table.Column<string>(type: "text", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pays",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Libelle = table.Column<string>(type: "text", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Nationalite = table.Column<string>(type: "text", nullable: true),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pays", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DemandeCreationAccountFichiers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    NodeId = table.Column<string>(type: "text", nullable: false),
                    DemandeCreationAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Typepieces = table.Column<string>(type: "text", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandeCreationAccountFichiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DemandeCreationAccountFichiers_DemandeCreationAccounts_Dema~",
                        column: x => x.DemandeCreationAccountId,
                        principalTable: "DemandeCreationAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DemandeCreationAccountHistoriques",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DemandeCreationAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    Motif = table.Column<string>(type: "text", nullable: true),
                    ValidatorId = table.Column<Guid>(type: "uuid", nullable: false),
                    AncienStatut = table.Column<string>(type: "text", nullable: false),
                    NouveauStatut = table.Column<string>(type: "text", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandeCreationAccountHistoriques", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DemandeCreationAccountHistoriques_DemandeCreationAccounts_D~",
                        column: x => x.DemandeCreationAccountId,
                        principalTable: "DemandeCreationAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DemandeCreationAccountFichiers_DemandeCreationAccountId",
                table: "DemandeCreationAccountFichiers",
                column: "DemandeCreationAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_DemandeCreationAccountHistoriques_DemandeCreationAccountId",
                table: "DemandeCreationAccountHistoriques",
                column: "DemandeCreationAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_DemandeCreationAccounts_Email",
                table: "DemandeCreationAccounts",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DemandeCreationAccounts_KeycloakAccountId",
                table: "DemandeCreationAccounts",
                column: "KeycloakAccountId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DemandeCreationAccounts_NumDemandeCreation",
                table: "DemandeCreationAccounts",
                column: "NumDemandeCreation",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DemandeCreationAccounts_NumeroIdentification",
                table: "DemandeCreationAccounts",
                column: "NumeroIdentification",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_KeycloakAccountId",
                table: "Members",
                column: "KeycloakAccountId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_Username",
                table: "Members",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Communes");

            migrationBuilder.DropTable(
                name: "DemandeCreationAccountFichiers");

            migrationBuilder.DropTable(
                name: "DemandeCreationAccountHistoriques");

            migrationBuilder.DropTable(
                name: "DocumentExigibles");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "Pays");

            migrationBuilder.DropTable(
                name: "DemandeCreationAccounts");
        }
    }
}
