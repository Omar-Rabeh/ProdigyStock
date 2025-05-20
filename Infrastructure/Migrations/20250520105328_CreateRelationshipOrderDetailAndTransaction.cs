using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateRelationshipOrderDetailAndTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderDetailId",
                table: "Transactions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_OrderDetailId",
                table: "Transactions",
                column: "OrderDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_OrderDetails_OrderDetailId",
                table: "Transactions",
                column: "OrderDetailId",
                principalTable: "OrderDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_OrderDetails_OrderDetailId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_OrderDetailId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "OrderDetailId",
                table: "Transactions");
        }
    }
}
