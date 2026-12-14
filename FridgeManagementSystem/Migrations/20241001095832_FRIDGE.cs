using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class FRIDGE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FridgeFaults_Customers_CustomerModelCustomerId",
                table: "FridgeFaults");

            migrationBuilder.DropForeignKey(
                name: "FK_FridgeFaults_Fridges_FridgeId",
                table: "FridgeFaults");

            migrationBuilder.RenameColumn(
                name: "FridgeId",
                table: "FridgeFaults",
                newName: "Fridge");

            migrationBuilder.RenameColumn(
                name: "CustomerModelCustomerId",
                table: "FridgeFaults",
                newName: "CustomerModel");

            migrationBuilder.RenameIndex(
                name: "IX_FridgeFaults_FridgeId",
                table: "FridgeFaults",
                newName: "IX_FridgeFaults_Fridge");

            migrationBuilder.RenameIndex(
                name: "IX_FridgeFaults_CustomerModelCustomerId",
                table: "FridgeFaults",
                newName: "IX_FridgeFaults_CustomerModel");

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeFaults_Customers_CustomerModel",
                table: "FridgeFaults",
                column: "CustomerModel",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeFaults_Fridges_Fridge",
                table: "FridgeFaults",
                column: "Fridge",
                principalTable: "Fridges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FridgeFaults_Customers_CustomerModel",
                table: "FridgeFaults");

            migrationBuilder.DropForeignKey(
                name: "FK_FridgeFaults_Fridges_Fridge",
                table: "FridgeFaults");

            migrationBuilder.RenameColumn(
                name: "Fridge",
                table: "FridgeFaults",
                newName: "FridgeId");

            migrationBuilder.RenameColumn(
                name: "CustomerModel",
                table: "FridgeFaults",
                newName: "CustomerModelCustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_FridgeFaults_Fridge",
                table: "FridgeFaults",
                newName: "IX_FridgeFaults_FridgeId");

            migrationBuilder.RenameIndex(
                name: "IX_FridgeFaults_CustomerModel",
                table: "FridgeFaults",
                newName: "IX_FridgeFaults_CustomerModelCustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeFaults_Customers_CustomerModelCustomerId",
                table: "FridgeFaults",
                column: "CustomerModelCustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeFaults_Fridges_FridgeId",
                table: "FridgeFaults",
                column: "FridgeId",
                principalTable: "Fridges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
