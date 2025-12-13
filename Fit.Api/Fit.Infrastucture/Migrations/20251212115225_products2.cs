using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fit.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class products2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductMicronutrient_MicronutrientDefinitions_MicronutrientDefinitionId",
                table: "ProductMicronutrient");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductMicronutrient_Products_ProductId",
                table: "ProductMicronutrient");

            migrationBuilder.DropForeignKey(
                name: "FK_productServings_Products_ProductId",
                table: "productServings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_productServings",
                table: "productServings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductMicronutrient",
                table: "ProductMicronutrient");

            migrationBuilder.RenameTable(
                name: "productServings",
                newName: "ProductServings");

            migrationBuilder.RenameTable(
                name: "ProductMicronutrient",
                newName: "ProductMicronutrients");

            migrationBuilder.RenameIndex(
                name: "IX_productServings_ProductId",
                table: "ProductServings",
                newName: "IX_ProductServings_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductMicronutrient_ProductId",
                table: "ProductMicronutrients",
                newName: "IX_ProductMicronutrients_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductMicronutrient_MicronutrientDefinitionId",
                table: "ProductMicronutrients",
                newName: "IX_ProductMicronutrients_MicronutrientDefinitionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductServings",
                table: "ProductServings",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductMicronutrients",
                table: "ProductMicronutrients",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductMicronutrients_MicronutrientDefinitions_MicronutrientDefinitionId",
                table: "ProductMicronutrients",
                column: "MicronutrientDefinitionId",
                principalTable: "MicronutrientDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductMicronutrients_Products_ProductId",
                table: "ProductMicronutrients",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductServings_Products_ProductId",
                table: "ProductServings",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductMicronutrients_MicronutrientDefinitions_MicronutrientDefinitionId",
                table: "ProductMicronutrients");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductMicronutrients_Products_ProductId",
                table: "ProductMicronutrients");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductServings_Products_ProductId",
                table: "ProductServings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductServings",
                table: "ProductServings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductMicronutrients",
                table: "ProductMicronutrients");

            migrationBuilder.RenameTable(
                name: "ProductServings",
                newName: "productServings");

            migrationBuilder.RenameTable(
                name: "ProductMicronutrients",
                newName: "ProductMicronutrient");

            migrationBuilder.RenameIndex(
                name: "IX_ProductServings_ProductId",
                table: "productServings",
                newName: "IX_productServings_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductMicronutrients_ProductId",
                table: "ProductMicronutrient",
                newName: "IX_ProductMicronutrient_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductMicronutrients_MicronutrientDefinitionId",
                table: "ProductMicronutrient",
                newName: "IX_ProductMicronutrient_MicronutrientDefinitionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_productServings",
                table: "productServings",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductMicronutrient",
                table: "ProductMicronutrient",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductMicronutrient_MicronutrientDefinitions_MicronutrientDefinitionId",
                table: "ProductMicronutrient",
                column: "MicronutrientDefinitionId",
                principalTable: "MicronutrientDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductMicronutrient_Products_ProductId",
                table: "ProductMicronutrient",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_productServings_Products_ProductId",
                table: "productServings",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
