using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediCore_SuperFinal.Migrations
{
    /// <inheritdoc />
    public partial class AddedMedication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MedicationID",
                table: "Visits",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrescribedMedicationMedicationID",
                table: "Visits",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Visits_PrescribedMedicationMedicationID",
                table: "Visits",
                column: "PrescribedMedicationMedicationID");

            migrationBuilder.AddForeignKey(
                name: "FK_Visits_Medication_PrescribedMedicationMedicationID",
                table: "Visits",
                column: "PrescribedMedicationMedicationID",
                principalTable: "Medication",
                principalColumn: "MedicationID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Visits_Medication_PrescribedMedicationMedicationID",
                table: "Visits");

            migrationBuilder.DropIndex(
                name: "IX_Visits_PrescribedMedicationMedicationID",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "MedicationID",
                table: "Visits");

            migrationBuilder.DropColumn(
                name: "PrescribedMedicationMedicationID",
                table: "Visits");
        }
    }
}
