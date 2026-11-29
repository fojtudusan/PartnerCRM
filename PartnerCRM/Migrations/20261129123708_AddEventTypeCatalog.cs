
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartnerCRM.Migrations
{
    public partial class AddEventTypeCatalog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EventTypeId",
                table: "Events",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EventTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventTypes", x => x.Id);
                });

            // Základní typy akcí
            migrationBuilder.Sql(@"
                INSERT INTO EventTypes (Name, IsActive) VALUES
                ('Veletrh', 1),
                ('Konference', 1),
                ('Prezentace', 1),
                ('Předvádění robota', 1),
                ('Návštěva firmy', 1),
                ('Partnerská akce', 1),
                ('Jiné', 1);
            ");

            // Zachování případných dalších typů již použitých v akcích
            migrationBuilder.Sql(@"
                INSERT INTO EventTypes (Name, IsActive)
                SELECT DISTINCT e.EventType, 1
                FROM Events e
                WHERE e.EventType IS NOT NULL
                  AND TRIM(e.EventType) <> ''
                  AND NOT EXISTS (
                      SELECT 1
                      FROM EventTypes t
                      WHERE t.Name = e.EventType
                  );
            ");

            // Převod původních textových typů na cizí klíče
            migrationBuilder.Sql(@"
                UPDATE Events
                SET EventTypeId = (
                    SELECT Id
                    FROM EventTypes
                    WHERE EventTypes.Name = Events.EventType
                );
            ");

            migrationBuilder.CreateIndex(
                name: "IX_Events_EventTypeId",
                table: "Events",
                column: "EventTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_EventTypes_EventTypeId",
                table: "Events",
                column: "EventTypeId",
                principalTable: "EventTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Events_EventTypes_EventTypeId",
                table: "Events");

            migrationBuilder.DropTable(
                name: "EventTypes");

            migrationBuilder.DropIndex(
                name: "IX_Events_EventTypeId",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "EventTypeId",
                table: "Events");
        }
    }
}
