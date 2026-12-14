using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class dropColumnCustomerModelCustomerId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FridgeRequests_Customers_CustomerModelCustomerId",
                table: "FridgeRequests");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "FridgeRequests");

            migrationBuilder.RenameColumn(
                name: "CustomerModelCustomerId",
                table: "FridgeRequests",
                newName: "CustomerModel");

            migrationBuilder.RenameIndex(
                name: "IX_FridgeRequests_CustomerModelCustomerId",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FridgeRequests_Customers_CustomerModel",
                table: "FridgeRequests");

            migrationBuilder.RenameColumn(
                name: "CustomerModel",
                table: "FridgeRequests",
                newName: "CustomerModelCustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_FridgeRequests_CustomerModel",
                table: "FridgeRequests",
                newName: "IX_FridgeRequests_CustomerModelCustomerId");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "FridgeRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeRequests_Customers_CustomerModelCustomerId",
                table: "FridgeRequests",
                column: "CustomerModelCustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
