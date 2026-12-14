using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class addColumnCustomer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FridgeRequests_Customers_CustomerModel",
                table: "FridgeRequests");

            migrationBuilder.RenameColumn(
                name: "CustomerModel",
                table: "FridgeRequests",
                newName: "CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_FridgeRequests_CustomerModel",
                table: "FridgeRequests",
                newName: "IX_FridgeRequests_CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeRequests_Customers_CustomerId",
                table: "FridgeRequests",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FridgeRequests_Customers_CustomerId",
                table: "FridgeRequests");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "FridgeRequests",
                newName: "CustomerModel");

            migrationBuilder.RenameIndex(
                name: "IX_FridgeRequests_CustomerId",
                table: "FridgeRequests",
                newName: "IX_FridgeRequests_CustomerModel");

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeRequests_Customers_CustomerModel",
                table: "FridgeRequests",
                column: "CustomerModel",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
