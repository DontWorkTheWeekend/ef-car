using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCar.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Parts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Discriminator = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    Cylinders = table.Column<int>(type: "integer", nullable: true),
                    DisplacementLiters = table.Column<decimal>(type: "numeric", nullable: true),
                    Horsepower = table.Column<int>(type: "integer", nullable: true),
                    TorqueFtLbs = table.Column<int>(type: "integer", nullable: true),
                    Type = table.Column<string>(type: "text", nullable: true),
                    Gears = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleMakes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleMakes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleModels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    VehicleMakeId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleModels_VehicleMakes_VehicleMakeId",
                        column: x => x.VehicleMakeId,
                        principalTable: "VehicleMakes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleGenerations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GenerationNumber = table.Column<int>(type: "integer", nullable: false),
                    StartYear = table.Column<int>(type: "integer", nullable: false),
                    EndYear = table.Column<int>(type: "integer", nullable: false),
                    VehicleModelId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleGenerations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleGenerations_VehicleModels_VehicleModelId",
                        column: x => x.VehicleModelId,
                        principalTable: "VehicleModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleGenerationParts",
                columns: table => new
                {
                    VehicleGenerationId = table.Column<Guid>(type: "uuid", nullable: false),
                    PartId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleGenerationParts", x => new { x.VehicleGenerationId, x.PartId });
                    table.ForeignKey(
                        name: "FK_VehicleGenerationParts_Parts_PartId",
                        column: x => x.PartId,
                        principalTable: "Parts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleGenerationParts_VehicleGenerations_VehicleGeneration~",
                        column: x => x.VehicleGenerationId,
                        principalTable: "VehicleGenerations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Parts_CreatedAt",
                table: "Parts",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Parts_Cylinders",
                table: "Parts",
                column: "Cylinders");

            migrationBuilder.CreateIndex(
                name: "IX_Parts_DisplacementLiters",
                table: "Parts",
                column: "DisplacementLiters");

            migrationBuilder.CreateIndex(
                name: "IX_Parts_Gears",
                table: "Parts",
                column: "Gears");

            migrationBuilder.CreateIndex(
                name: "IX_Parts_Horsepower",
                table: "Parts",
                column: "Horsepower");

            migrationBuilder.CreateIndex(
                name: "IX_Parts_TorqueFtLbs",
                table: "Parts",
                column: "TorqueFtLbs");

            migrationBuilder.CreateIndex(
                name: "IX_Parts_Type",
                table: "Parts",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleGenerationParts_CreatedAt",
                table: "VehicleGenerationParts",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleGenerationParts_PartId",
                table: "VehicleGenerationParts",
                column: "PartId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleGenerations_CreatedAt",
                table: "VehicleGenerations",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleGenerations_EndYear",
                table: "VehicleGenerations",
                column: "EndYear");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleGenerations_GenerationNumber",
                table: "VehicleGenerations",
                column: "GenerationNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleGenerations_StartYear",
                table: "VehicleGenerations",
                column: "StartYear");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleGenerations_VehicleModelId",
                table: "VehicleGenerations",
                column: "VehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleMakes_Country",
                table: "VehicleMakes",
                column: "Country");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleMakes_CreatedAt",
                table: "VehicleMakes",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleMakes_Name",
                table: "VehicleMakes",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_CreatedAt",
                table: "VehicleModels",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_Name",
                table: "VehicleModels",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_VehicleMakeId",
                table: "VehicleModels",
                column: "VehicleMakeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VehicleGenerationParts");

            migrationBuilder.DropTable(
                name: "Parts");

            migrationBuilder.DropTable(
                name: "VehicleGenerations");

            migrationBuilder.DropTable(
                name: "VehicleModels");

            migrationBuilder.DropTable(
                name: "VehicleMakes");
        }
    }
}
