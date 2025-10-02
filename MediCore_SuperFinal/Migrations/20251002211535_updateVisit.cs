using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediCore_SuperFinal.Migrations
{
    /// <inheritdoc />
    public partial class updateVisit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Medication",
                table: "Visits",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<int>(
                name: "MedicationID",
                table: "Visits",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MedicationNavigationMedicationID",
                table: "Visits",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Visits_MedicationNavigationMedicationID",
                table: "Visits",
                column: "MedicationNavigationMedicationID");

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_Medication_MedicationNavigationMedicationID",
                table: "Visits",
                column: "MedicationNavigationMedicationID",
                principalTable: "Medication",
                principalColumn: "MedicationID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Visits_Medication_MedicationNavigationMedicationID",
                table: "Visits");

            migrationBuilder.DropIndex(
                name: "IX_Visits_MedicationNavigationMedicationID",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "MedicationID",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "MedicationNavigationMedicationID",
                table: "Visits");

            migrationBuilder.AlterColumn<string>(
                name: "Medication",
                table: "Visits",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
