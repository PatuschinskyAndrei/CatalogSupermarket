using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogSupermarket.Migrations
{
    /// <inheritdoc />
    public partial class AdaugareProducatorLaProdus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProducatorId",
                table: "Produse",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Produse_ProducatorId",
                table: "Produse",
                column: "ProducatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produse_Producatori_ProducatorId",
                table: "Produse",
                column: "ProducatorId",
                principalTable: "Producatori",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produse_Producatori_ProducatorId",
                table: "Produse");

            migrationBuilder.DropIndex(
                name: "IX_Produse_ProducatorId",
                table: "Produse");

            migrationBuilder.DropColumn(
                name: "ProducatorId",
                table: "Produse");
        }
    }
}
