using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SuburbNo",
                table: "Suburbs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FridgeTypeNo",
                table: "FridgeTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FridgeStockNo",
                table: "FridgeStocks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FridgeServNo",
                table: "FridgeServices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FridgeReqNo",
                table: "FridgeRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FridgeFaultNo",
                table: "FridgeFaults",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FridgeAllNo",
                table: "FridgeAllocations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CustServNo",
                table: "CustomersServices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CustomerNo",
                table: "Customers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityNo",
                table: "Cities",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SuburbNo",
                table: "Suburbs");

            migrationBuilder.DropColumn(
                name: "FridgeTypeNo",
                table: "FridgeTypes");

            migrationBuilder.DropColumn(
                name: "FridgeStockNo",
                table: "FridgeStocks");

            migrationBuilder.DropColumn(
                name: "FridgeServNo",
                table: "FridgeServices");

            migrationBuilder.DropColumn(
                name: "FridgeReqNo",
                table: "FridgeRequests");

            migrationBuilder.DropColumn(
                name: "FridgeFaultNo",
                table: "FridgeFaults");

            migrationBuilder.DropColumn(
                name: "FridgeAllNo",
                table: "FridgeAllocations");

            migrationBuilder.DropColumn(
                name: "CustServNo",
                table: "CustomersServices");

            migrationBuilder.DropColumn(
                name: "CustomerNo",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CityNo",
                table: "Cities");
        }
    }
}
