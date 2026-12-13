using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ProformaItemConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProformaItems_Products_ProductId",
                table: "ProformaItems");

            migrationBuilder.AddForeignKey(
                name: "FK_ProformaItems_Products_ProductId",
                table: "ProformaItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProformaItems_Products_ProductId",
                table: "ProformaItems");

            migrationBuilder.AddForeignKey(
                name: "FK_ProformaItems_Products_ProductId",
                table: "ProformaItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
