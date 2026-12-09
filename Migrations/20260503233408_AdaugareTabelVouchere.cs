using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogSupermarket.Migrations
{
    /// <inheritdoc />
    public partial class AdaugareTabelVouchere : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Vouchere",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeUtilizator = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipReducere = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProcentReducere = table.Column<int>(type: "int", nullable: false),
                    EsteFolosit = table.Column<bool>(type: "bit", nullable: false),
                    DataAchizitie = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vouchere", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Vouchere");
        }
    }
}
