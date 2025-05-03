using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVariantDimensionPrimaryKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_VariantDimensions",
                table: "VariantDimensions");

            migrationBuilder.DropIndex(
                name: "IX_VariantDimensions_ProductId",
                table: "VariantDimensions");

            migrationBuilder.DropIndex(
                name: "IX_VariantDimensions_VariantDimensionId",
                table: "VariantDimensions");

            migrationBuilder.DropColumn(
                name: "VariantDimensionId",
                table: "VariantDimensions");

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "VariantDimensions",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddPrimaryKey(
                name: "PK_VariantDimensions",
                table: "VariantDimensions",
                columns: new[] { "ProductId", "VariantTypeId", "Value" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_VariantDimensions",
                table: "VariantDimensions");

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "VariantDimensions",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40);

            migrationBuilder.AddColumn<Guid>(
                name: "VariantDimensionId",
                table: "VariantDimensions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_VariantDimensions",
                table: "VariantDimensions",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_VariantDimensions_ProductId",
                table: "VariantDimensions",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_VariantDimensions_VariantDimensionId",
                table: "VariantDimensions",
                column: "VariantDimensionId",
                unique: true);
        }
    }
}
