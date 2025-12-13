using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Fit.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class microseed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MicronutrientDefinitions",
                columns: new[] { "Id", "ExternalKey", "Key", "Name", "Unit" },
                values: new object[,]
                {
                    { 1, "vitamin-c_100g", "vitamin_c", "Vitamin C", "mg" },
                    { 2, "vitamin-a_100g", "vitamin_a", "Vitamin A", "µg" },
                    { 3, "vitamin-d_100g", "vitamin_d", "Vitamin D", "µg" },
                    { 4, "vitamin-e_100g", "vitamin_e", "Vitamin E", "mg" },
                    { 5, "vitamin-k_100g", "vitamin_k", "Vitamin K", "µg" },
                    { 6, "vitamin-b1_100g", "vitamin_b1", "Vitamin B1 (Thiamin)", "mg" },
                    { 7, "vitamin-b2_100g", "vitamin_b2", "Vitamin B2 (Riboflavin)", "mg" },
                    { 8, "vitamin-pp_100g", "vitamin_pp", "Vitamin B3 (Niacin, PP)", "mg" },
                    { 9, "vitamin-b5_100g", "vitamin_b5", "Vitamin B5 (Pantothenic)", "mg" },
                    { 10, "vitamin-b6_100g", "vitamin_b6", "Vitamin B6", "mg" },
                    { 11, "vitamin-b9_100g", "vitamin_b9", "Vitamin B9 (Folate)", "µg" },
                    { 12, "vitamin-b12_100g", "vitamin_b12", "Vitamin B12", "µg" },
                    { 13, "calcium_100g", "calcium", "Calcium", "mg" },
                    { 14, "iron_100g", "iron", "Iron", "mg" },
                    { 15, "magnesium_100g", "magnesium", "Magnesium", "mg" },
                    { 16, "phosphorus_100g", "phosphorus", "Phosphorus", "mg" },
                    { 17, "potassium_100g", "potassium", "Potassium", "mg" },
                    { 18, "sodium_100g", "sodium", "Sodium", "mg" },
                    { 19, "zinc_100g", "zinc", "Zinc", "mg" },
                    { 20, "copper_100g", "copper", "Copper", "mg" },
                    { 21, "manganese_100g", "manganese", "Manganese", "mg" },
                    { 22, "selenium_100g", "selenium", "Selenium", "µg" },
                    { 23, "iodine_100g", "iodine", "Iodine", "µg" },
                    { 24, "fluoride_100g", "fluoride", "Fluoride", "mg" },
                    { 25, "chromium_100g", "chromium", "Chromium", "µg" },
                    { 26, "molybdenum_100g", "molybdenum", "Molybdenum", "µg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "MicronutrientDefinitions",
                keyColumn: "Id",
                keyValue: 26);
        }
    }
}
