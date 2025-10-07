using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediCore_SuperFinal.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAllergyTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Allergies_Patients_PatientID",
                table: "Allergies");

            migrationBuilder.AlterColumn<int>(
                name: "PatientID",
                table: "Allergies",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Allergies_Patients_PatientID",
                table: "Allergies",
                column: "PatientID",
                principalTable: "Patients",
                principalColumn: "PatientID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Allergies_Patients_PatientID",
                table: "Allergies");

            migrationBuilder.AlterColumn<int>(
                name: "PatientID",
                table: "Allergies",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Allergies_Patients_PatientID",
                table: "Allergies",
                column: "PatientID",
                principalTable: "Patients",
                principalColumn: "PatientID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
