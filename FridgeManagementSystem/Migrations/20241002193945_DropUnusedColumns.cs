using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class DropUnusedColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FridgeFaults_Customers_CustomerModel",
                table: "FridgeFaults");

            migrationBuilder.DropIndex(
                name: "IX_FridgeFaults_CustomerModel",
                table: "FridgeFaults");

            migrationBuilder.DropColumn(
                name: "CustomerModel",
                table: "FridgeFaults");

            migrationBuilder.DropColumn(
                name: "ResolvedDate",
                table: "FridgeFaults");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerModel",
                table: "FridgeFaults",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResolvedDate",
                table: "FridgeFaults",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FridgeFaults_CustomerModel",
                table: "FridgeFaults",
                column: "CustomerModel");

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeFaults_Customers_CustomerModel",
                table: "FridgeFaults",
                column: "CustomerModel",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
