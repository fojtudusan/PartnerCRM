using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartnerCRM.Migrations
{
    /// <inheritdoc />
    public partial class AddContactPositions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ContactPositionId",
                table: "ContactEmployments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ContactPositions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactPositions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContactEmployments_ContactPositionId",
                table: "ContactEmployments",
                column: "ContactPositionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactEmployments_ContactPositions_ContactPositionId",
                table: "ContactEmployments",
                column: "ContactPositionId",
                principalTable: "ContactPositions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactEmployments_ContactPositions_ContactPositionId",
                table: "ContactEmployments");

            migrationBuilder.DropTable(
                name: "ContactPositions");

            migrationBuilder.DropIndex(
                name: "IX_ContactEmployments_ContactPositionId",
                table: "ContactEmployments");

            migrationBuilder.DropColumn(
                name: "ContactPositionId",
                table: "ContactEmployments");
        }
    }
}
