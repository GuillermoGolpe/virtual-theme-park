using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class CascadeDeleteSpecialEventTickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_SpecialEvents_SpecialEventId",
                table: "Ticket");

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_SpecialEvents_SpecialEventId",
                table: "Ticket",
                column: "SpecialEventId",
                principalTable: "SpecialEvents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ticket_SpecialEvents_SpecialEventId",
                table: "Ticket");

            migrationBuilder.AddForeignKey(
                name: "FK_Ticket_SpecialEvents_SpecialEventId",
                table: "Ticket",
                column: "SpecialEventId",
                principalTable: "SpecialEvents",
                principalColumn: "Id");
        }
    }
}
