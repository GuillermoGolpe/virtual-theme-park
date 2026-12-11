using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class VisitorPurchaseRecordManyToOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PurchaseRecordVisitorProfile");

            migrationBuilder.AddColumn<Guid>(
                name: "VisitorProfileId",
                table: "PurchaseRecord",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRecord_VisitorProfileId",
                table: "PurchaseRecord",
                column: "VisitorProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseRecord_VisitorProfile_VisitorProfileId",
                table: "PurchaseRecord",
                column: "VisitorProfileId",
                principalTable: "VisitorProfile",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseRecord_VisitorProfile_VisitorProfileId",
                table: "PurchaseRecord");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseRecord_VisitorProfileId",
                table: "PurchaseRecord");

            migrationBuilder.DropColumn(
                name: "VisitorProfileId",
                table: "PurchaseRecord");

            migrationBuilder.CreateTable(
                name: "PurchaseRecordVisitorProfile",
                columns: table => new
                {
                    PurchaseRecordsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VisitorProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseRecordVisitorProfile", x => new { x.PurchaseRecordsId, x.VisitorProfileId });
                    table.ForeignKey(
                        name: "FK_PurchaseRecordVisitorProfile_PurchaseRecord_PurchaseRecordsId",
                        column: x => x.PurchaseRecordsId,
                        principalTable: "PurchaseRecord",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseRecordVisitorProfile_VisitorProfile_VisitorProfileId",
                        column: x => x.VisitorProfileId,
                        principalTable: "VisitorProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRecordVisitorProfile_VisitorProfileId",
                table: "PurchaseRecordVisitorProfile",
                column: "VisitorProfileId");
        }
    }
}
