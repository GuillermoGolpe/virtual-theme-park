using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AttractionEntryRecordHasMoreInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PointsAdded",
                table: "AttractionEntryRecords",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StrategyUsed",
                table: "AttractionEntryRecords",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PointsAdded",
                table: "AttractionEntryRecords");

            migrationBuilder.DropColumn(
                name: "StrategyUsed",
                table: "AttractionEntryRecords");
        }
    }
}
