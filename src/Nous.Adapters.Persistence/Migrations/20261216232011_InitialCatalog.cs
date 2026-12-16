using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nous.Adapters.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "core");

            migrationBuilder.CreateTable(
                name: "Careers",
                schema: "core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Slug = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    KnowledgeArea = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    RiasecCodes = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    GraduateProfile = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    JobField = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Careers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Programs",
                schema: "core",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UniversityId = table.Column<Guid>(type: "uuid", nullable: false),
                    CareerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Level = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Modality = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Schedule = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DurationSemesters = table.Column<int>(type: "integer", nullable: false),
                    CostPerSemester = table.Column<decimal>(type: "numeric(12,0)", precision: 12, scale: 0, nullable: true),
                    SniesCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    AdmissionRequirements = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CurriculumUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsPublished = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Programs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Programs_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "core",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Careers_KnowledgeArea",
                schema: "core",
                table: "Careers",
                column: "KnowledgeArea");

            migrationBuilder.CreateIndex(
                name: "IX_Careers_Slug",
                schema: "core",
                table: "Careers",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Programs_CareerId",
                schema: "core",
                table: "Programs",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_Programs_IsPublished_City",
                schema: "core",
                table: "Programs",
                columns: new[] { "IsPublished", "City" });

            migrationBuilder.CreateIndex(
                name: "IX_Programs_UniversityId",
                schema: "core",
                table: "Programs",
                column: "UniversityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Programs",
                schema: "core");

            migrationBuilder.DropTable(
                name: "Careers",
                schema: "core");
        }
    }
}
