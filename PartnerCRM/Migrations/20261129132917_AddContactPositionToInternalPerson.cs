using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartnerCRM.Migrations
{
    /// <inheritdoc />
    public partial class AddContactPositionToInternalPerson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Position",
                table: "InternalPersons");

            migrationBuilder.AddColumn<int>(
                name: "ContactPositionId",
                table: "InternalPersons",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InternalPersons_ContactPositionId",
                table: "InternalPersons",
                column: "ContactPositionId");

            migrationBuilder.AddForeignKey(
                name: "FK_InternalPersons_ContactPositions_ContactPositionId",
                table: "InternalPersons",
                column: "ContactPositionId",
                principalTable: "ContactPositions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InternalPersons_ContactPositions_ContactPositionId",
                table: "InternalPersons");

            migrationBuilder.DropIndex(
                name: "IX_InternalPersons_ContactPositionId",
                table: "InternalPersons");

            migrationBuilder.DropColumn(
                name: "ContactPositionId",
                table: "InternalPersons");

            migrationBuilder.AddColumn<string>(
                name: "Position",
                table: "InternalPersons",
                type: "TEXT",
                maxLength: 150,
                nullable: true);
        }
    }
}
