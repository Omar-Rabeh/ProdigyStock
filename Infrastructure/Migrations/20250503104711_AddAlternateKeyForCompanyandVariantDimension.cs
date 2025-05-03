using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAlternateKeyForCompanyandVariantDimension : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Companies_Id",
                table: "Companies");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VariantDimensions_Id",
                table: "VariantDimensions",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Companies_Id",
                table: "Companies",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_VariantDimensions_Id",
                table: "VariantDimensions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Companies_Id",
                table: "Companies");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_Id",
                table: "Companies",
                column: "Id",
                unique: true);
        }
    }
}
