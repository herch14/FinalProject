using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediCore_SuperFinal.Migrations
{
    /// <inheritdoc />
    public partial class @new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConsumableRequest_Consumables_ConsumableId",
                table: "ConsumableRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumableRequest_Wards_WardID",
                table: "ConsumableRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_Consumables_Wards_WardID",
                table: "Consumables");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConsumableRequest",
                table: "ConsumableRequest");

            migrationBuilder.RenameTable(
                name: "ConsumableRequest",
                newName: "ConsumableRequests");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumableRequest_WardID",
                table: "ConsumableRequests",
                newName: "IX_ConsumableRequests_WardID");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumableRequest_ConsumableId",
                table: "ConsumableRequests",
                newName: "IX_ConsumableRequests_ConsumableId");

            migrationBuilder.AlterColumn<int>(
                name: "WardID",
                table: "Consumables",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "WardID",
                table: "ConsumableRequests",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConsumableRequests",
                table: "ConsumableRequests",
                column: "ConsumableRequestId");

            migrationBuilder.CreateTable(
                name: "ConsumableStockHistories",
                columns: table => new
                {
                    ConsumableStockHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsumableId = table.Column<int>(type: "int", nullable: false),
                    ChangeDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PreviousQuantityOnHand = table.Column<int>(type: "int", nullable: false),
                    NewQuantityOnHand = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumableStockHistories", x => x.ConsumableStockHistoryId);
                    table.ForeignKey(
                        name: "FK_ConsumableStockHistories_Consumables_ConsumableId",
                        column: x => x.ConsumableId,
                        principalTable: "Consumables",
                        principalColumn: "ConsumableID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableStockHistories_ConsumableId",
                table: "ConsumableStockHistories",
                column: "ConsumableId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumableRequests_Consumables_ConsumableId",
                table: "ConsumableRequests",
                column: "ConsumableId",
                principalTable: "Consumables",
                principalColumn: "ConsumableID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumableRequests_Wards_WardID",
                table: "ConsumableRequests",
                column: "WardID",
                principalTable: "Wards",
                principalColumn: "WardID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Consumables_Wards_WardID",
                table: "Consumables",
                column: "WardID",
                principalTable: "Wards",
                principalColumn: "WardID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConsumableRequests_Consumables_ConsumableId",
                table: "ConsumableRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumableRequests_Wards_WardID",
                table: "ConsumableRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_Consumables_Wards_WardID",
                table: "Consumables");

            migrationBuilder.DropTable(
                name: "ConsumableStockHistories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConsumableRequests",
                table: "ConsumableRequests");

            migrationBuilder.RenameTable(
                name: "ConsumableRequests",
                newName: "ConsumableRequest");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumableRequests_WardID",
                table: "ConsumableRequest",
                newName: "IX_ConsumableRequest_WardID");

            migrationBuilder.RenameIndex(
                name: "IX_ConsumableRequests_ConsumableId",
                table: "ConsumableRequest",
                newName: "IX_ConsumableRequest_ConsumableId");

            migrationBuilder.AlterColumn<int>(
                name: "WardID",
                table: "Consumables",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "WardID",
                table: "ConsumableRequest",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConsumableRequest",
                table: "ConsumableRequest",
                column: "ConsumableRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumableRequest_Consumables_ConsumableId",
                table: "ConsumableRequest",
                column: "ConsumableId",
                principalTable: "Consumables",
                principalColumn: "ConsumableID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumableRequest_Wards_WardID",
                table: "ConsumableRequest",
                column: "WardID",
                principalTable: "Wards",
                principalColumn: "WardID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Consumables_Wards_WardID",
                table: "Consumables",
                column: "WardID",
                principalTable: "Wards",
                principalColumn: "WardID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
