using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddVisitorRewardsRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Reward",
                table: "Reward");

            migrationBuilder.RenameTable(
                name: "Reward",
                newName: "Rewards");

            migrationBuilder.AddColumn<int>(
                name: "TotalPoints",
                table: "VisitorProfile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "RequiredLevel",
                table: "Rewards",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Rewards",
                table: "Rewards",
                column: "Id");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RewardVisitorProfile");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Rewards",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "TotalPoints",
                table: "VisitorProfile");

            migrationBuilder.RenameTable(
                name: "Rewards",
                newName: "Reward");

            migrationBuilder.AlterColumn<string>(
                name: "RequiredLevel",
                table: "Reward",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reward",
                table: "Reward",
                column: "Id");
        }
    }
}
