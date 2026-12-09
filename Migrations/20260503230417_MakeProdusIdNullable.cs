using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogSupermarket.Migrations
{
    /// <inheritdoc />
    public partial class MakeProdusIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recenzii_Produse_ProdusId",
                table: "Recenzii");

            migrationBuilder.AlterColumn<int>(
                name: "ProdusId",
                table: "Recenzii",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Recenzii_Produse_ProdusId",
                table: "Recenzii",
                column: "ProdusId",
                principalTable: "Produse",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recenzii_Produse_ProdusId",
                table: "Recenzii");

            migrationBuilder.AlterColumn<int>(
                name: "ProdusId",
                table: "Recenzii",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Recenzii_Produse_ProdusId",
                table: "Recenzii",
                column: "ProdusId",
                principalTable: "Produse",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
