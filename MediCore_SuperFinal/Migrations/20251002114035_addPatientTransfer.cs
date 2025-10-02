using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediCore_SuperFinal.Migrations
{
    /// <inheritdoc />
    public partial class addPatientTransfer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PatientTransfers",
                columns: table => new
                {
                    TransferID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    FromBedID = table.Column<int>(type: "int", nullable: true),
                    ToBedID = table.Column<int>(type: "int", nullable: true),
                    FromWardID = table.Column<int>(type: "int", nullable: true),
                    ToWardID = table.Column<int>(type: "int", nullable: true),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientTransfers", x => x.TransferID);
                    table.ForeignKey(
                        name: "FK_PatientTransfers_Beds_FromBedID",
                        column: x => x.FromBedID,
                        principalTable: "Beds",
                        principalColumn: "BedID");
                    table.ForeignKey(
                        name: "FK_PatientTransfers_Beds_ToBedID",
                        column: x => x.ToBedID,
                        principalTable: "Beds",
                        principalColumn: "BedID");
                    table.ForeignKey(
                        name: "FK_PatientTransfers_Patients_PatientID",
                        column: x => x.PatientID,
                        principalTable: "Patients",
                        principalColumn: "PatientID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientTransfers_Wards_FromWardID",
                        column: x => x.FromWardID,
                        principalTable: "Wards",
                        principalColumn: "WardID");
                    table.ForeignKey(
                        name: "FK_PatientTransfers_Wards_ToWardID",
                        column: x => x.ToWardID,
                        principalTable: "Wards",
                        principalColumn: "WardID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientTransfers_FromBedID",
                table: "PatientTransfers",
                column: "FromBedID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTransfers_FromWardID",
                table: "PatientTransfers",
                column: "FromWardID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTransfers_PatientID",
                table: "PatientTransfers",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTransfers_ToBedID",
                table: "PatientTransfers",
                column: "ToBedID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTransfers_ToWardID",
                table: "PatientTransfers",
                column: "ToWardID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatientTransfers");
        }
    }
}
