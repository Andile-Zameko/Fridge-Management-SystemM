using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class addfkInAppointment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AppointmentStatus",
                table: "Appointments",
                newName: "Fridge");

            migrationBuilder.AddColumn<int>(
                name: "CustomerModel",
                table: "Appointments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_CustomerModel",
                table: "Appointments",
                column: "CustomerModel");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Fridge",
                table: "Appointments",
                column: "Fridge");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Customers_CustomerModel",
                table: "Appointments",
                column: "CustomerModel",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Fridges_Fridge",
                table: "Appointments",
                column: "Fridge",
                principalTable: "Fridges",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Customers_CustomerModel",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Fridges_Fridge",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_CustomerModel",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_Fridge",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "CustomerModel",
                table: "Appointments");

            migrationBuilder.RenameColumn(
                name: "Fridge",
                table: "Appointments",
                newName: "AppointmentStatus");
        }
    }
}
