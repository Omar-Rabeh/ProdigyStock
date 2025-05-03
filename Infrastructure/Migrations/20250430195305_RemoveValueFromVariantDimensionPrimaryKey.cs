using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveValueFromVariantDimensionPrimaryKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_VariantDimensions",
                table: "VariantDimensions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VariantDimensions",
                table: "VariantDimensions",
                columns: new[] { "ProductId", "VariantTypeId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_VariantDimensions",
                table: "VariantDimensions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VariantDimensions",
                table: "VariantDimensions",
                columns: new[] { "ProductId", "VariantTypeId", "Value" });
        }
    }
}
