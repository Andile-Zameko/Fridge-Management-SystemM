using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Businesses");

            migrationBuilder.DropTable(
                name: "FridgeTypes");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "FridgeRequests");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "FridgeRequests");

            migrationBuilder.DropColumn(
                name: "FridgeStatus",
                table: "FridgeRequests");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "FridgeRequests");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "FridgeFaults");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "FridgeFaults");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "FridgeFaults");

            migrationBuilder.RenameColumn(
                name: "ModifiedOn",
                table: "FridgeRequests",
                newName: "RequestDate");

            migrationBuilder.RenameColumn(
                name: "FridgeReqNo",
                table: "FridgeRequests",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "ModifiedOn",
                table: "FridgeFaults",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "FridgeFaultNo",
                table: "FridgeFaults",
                newName: "FridgeId");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "FridgeRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CustomerModelCustomerId",
                table: "FridgeRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "FaultStatus",
                table: "FridgeFaults",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "FridgeFaults",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CustomerModelCustomerId",
                table: "FridgeFaults",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResolvedDate",
                table: "FridgeFaults",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessName",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppointmentStatus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.AppointmentId);
                });

            migrationBuilder.CreateTable(
                name: "Fridges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FridgeNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FridgeName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fridges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GetUsers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FridgeRequests_CustomerModelCustomerId",
                table: "FridgeRequests",
                column: "CustomerModelCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_FridgeFaults_CustomerModelCustomerId",
                table: "FridgeFaults",
                column: "CustomerModelCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_FridgeFaults_FridgeId",
                table: "FridgeFaults",
                column: "FridgeId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeRequests_Customers_CustomerModelCustomerId",
                table: "FridgeRequests",
                column: "CustomerModelCustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FridgeFaults_Customers_CustomerModelCustomerId",
                table: "FridgeFaults");

            migrationBuilder.DropForeignKey(
                name: "FK_FridgeFaults_Fridges_FridgeId",
                table: "FridgeFaults");

            migrationBuilder.DropForeignKey(
                name: "FK_FridgeRequests_Customers_CustomerModelCustomerId",
                table: "FridgeRequests");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Fridges");

            migrationBuilder.DropTable(
                name: "GetUsers");

            migrationBuilder.DropIndex(
                name: "IX_FridgeRequests_CustomerModelCustomerId",
                table: "FridgeRequests");

            migrationBuilder.DropIndex(
                name: "IX_FridgeFaults_CustomerModelCustomerId",
                table: "FridgeFaults");

            migrationBuilder.DropIndex(
                name: "IX_FridgeFaults_FridgeId",
                table: "FridgeFaults");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "FridgeRequests");

            migrationBuilder.DropColumn(
                name: "CustomerModelCustomerId",
                table: "FridgeRequests");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "FridgeFaults");

            migrationBuilder.DropColumn(
                name: "CustomerModelCustomerId",
                table: "FridgeFaults");

            migrationBuilder.DropColumn(
                name: "ResolvedDate",
                table: "FridgeFaults");

            migrationBuilder.DropColumn(
                name: "BusinessName",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "FridgeRequests",
                newName: "FridgeReqNo");

            migrationBuilder.RenameColumn(
                name: "RequestDate",
                table: "FridgeRequests",
                newName: "ModifiedOn");

            migrationBuilder.RenameColumn(
                name: "FridgeId",
                table: "FridgeFaults",
                newName: "FridgeFaultNo");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "FridgeFaults",
                newName: "ModifiedOn");

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "FridgeRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "FridgeRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "FridgeStatus",
                table: "FridgeRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "FridgeRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FaultStatus",
                table: "FridgeFaults",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "FridgeFaults",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "FridgeFaults",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "FridgeFaults",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Businesses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusinessLogo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusinessName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusinessSlogan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusinessVat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Businesses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FridgeTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FridgeModel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FridgeTypeNo = table.Column<int>(type: "int", nullable: false),
                    ModifiedById = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FridgeTypes", x => x.Id);
                });
        }
    }
}
