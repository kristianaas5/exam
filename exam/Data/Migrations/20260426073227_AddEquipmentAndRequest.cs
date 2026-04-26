using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEquipmentAndRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RentalRequestItems_Equipments_EquipmentId",
                table: "RentalRequestItems");

            migrationBuilder.DropIndex(
                name: "IX_RentalRequestItems_RentalRequestId",
                table: "RentalRequestItems");

            migrationBuilder.AlterColumn<string>(
                name: "Condition",
                table: "Equipments",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalRequests_EndDate_After_StartDate",
                table: "RentalRequests",
                sql: "[EndDate] >= [StartDate]");

            migrationBuilder.CreateIndex(
                name: "IX_RentalRequestItems_RentalRequestId_EquipmentId",
                table: "RentalRequestItems",
                columns: new[] { "RentalRequestId", "EquipmentId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RentalRequestItems_Equipments_EquipmentId",
                table: "RentalRequestItems",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RentalRequestItems_Equipments_EquipmentId",
                table: "RentalRequestItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalRequests_EndDate_After_StartDate",
                table: "RentalRequests");

            migrationBuilder.DropIndex(
                name: "IX_RentalRequestItems_RentalRequestId_EquipmentId",
                table: "RentalRequestItems");

            migrationBuilder.AlterColumn<string>(
                name: "Condition",
                table: "Equipments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32);

            migrationBuilder.CreateIndex(
                name: "IX_RentalRequestItems_RentalRequestId",
                table: "RentalRequestItems",
                column: "RentalRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_RentalRequestItems_Equipments_EquipmentId",
                table: "RentalRequestItems",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
