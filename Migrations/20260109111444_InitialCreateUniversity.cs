using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace projetExamenCsharp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateUniversity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AnneesScolaires",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Libelle = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Statut = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnneesScolaires", x => x.Code);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Classes",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Libelle = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classes", x => x.Code);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Etudiants",
                columns: table => new
                {
                    Matricule = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nom = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Prenom = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etudiants", x => x.Matricule);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Inscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Date = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    EtudiantMatricule = table.Column<string>(type: "varchar(100)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AnneeScolaireCode = table.Column<string>(type: "varchar(100)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ClasseCode = table.Column<string>(type: "varchar(100)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inscriptions_AnneesScolaires_AnneeScolaireCode",
                        column: x => x.AnneeScolaireCode,
                        principalTable: "AnneesScolaires",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inscriptions_Classes_ClasseCode",
                        column: x => x.ClasseCode,
                        principalTable: "Classes",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inscriptions_Etudiants_EtudiantMatricule",
                        column: x => x.EtudiantMatricule,
                        principalTable: "Etudiants",
                        principalColumn: "Matricule",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AnneesScolaires",
                columns: new[] { "Code", "Libelle", "Statut" },
                values: new object[,]
                {
                    { "2023-2024", "Année 2023-2024", 1 },
                    { "2024-2025", "Année 2024-2025", 0 }
                });

            migrationBuilder.InsertData(
                table: "Classes",
                columns: new[] { "Code", "Libelle" },
                values: new object[,]
                {
                    { "L1GLRS", "Licence 1 Génie Logiciel et Réseaux" },
                    { "L1MAIE", "Licence 1 Management et Informatique" },
                    { "L2GLRS", "Licence 2 Génie Logiciel et Réseaux" },
                    { "L2MAIE", "Licence 2 Management et Informatique" },
                    { "L3GLRS", "Licence 3 Génie Logiciel et Réseaux" }
                });

            migrationBuilder.InsertData(
                table: "Etudiants",
                columns: new[] { "Matricule", "Nom", "Prenom" },
                values: new object[,]
                {
                    { "ETU001", "Diop", "Moussa" },
                    { "ETU002", "Ndiaye", "Fatou" },
                    { "ETU003", "Sall", "Amadou" },
                    { "ETU004", "Fall", "Aissatou" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_AnneeScolaireCode",
                table: "Inscriptions",
                column: "AnneeScolaireCode");

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_ClasseCode",
                table: "Inscriptions",
                column: "ClasseCode");

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_EtudiantMatricule",
                table: "Inscriptions",
                column: "EtudiantMatricule");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inscriptions");

            migrationBuilder.DropTable(
                name: "AnneesScolaires");

            migrationBuilder.DropTable(
                name: "Classes");

            migrationBuilder.DropTable(
                name: "Etudiants");
        }
    }
}
