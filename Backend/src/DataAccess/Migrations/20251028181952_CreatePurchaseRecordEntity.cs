using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CreatePurchaseRecordEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RewardVisitorProfile");

            migrationBuilder.CreateTable(
                name: "PurchaseRecord",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurchaseTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PurchasedRewardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseRecord_Rewards_PurchasedRewardId",
                        column: x => x.PurchasedRewardId,
                        principalTable: "Rewards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                name: "IX_PurchaseRecord_PurchasedRewardId",
                table: "PurchaseRecord",
                column: "PurchasedRewardId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRecordVisitorProfile_VisitorProfileId",
                table: "PurchaseRecordVisitorProfile",
                column: "VisitorProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PurchaseRecordVisitorProfile");

            migrationBuilder.DropTable(
                name: "PurchaseRecord");

            migrationBuilder.CreateTable(
                name: "RewardVisitorProfile",
                columns: table => new
                {
                    PurchasedRewardsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VisitorProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RewardVisitorProfile", x => new { x.PurchasedRewardsId, x.VisitorProfileId });
                    table.ForeignKey(
                        name: "FK_RewardVisitorProfile_Rewards_PurchasedRewardsId",
                        column: x => x.PurchasedRewardsId,
                        principalTable: "Rewards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RewardVisitorProfile_VisitorProfile_VisitorProfileId",
                        column: x => x.VisitorProfileId,
                        principalTable: "VisitorProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RewardVisitorProfile_VisitorProfileId",
                table: "RewardVisitorProfile",
                column: "VisitorProfileId");
        }
    }
}
