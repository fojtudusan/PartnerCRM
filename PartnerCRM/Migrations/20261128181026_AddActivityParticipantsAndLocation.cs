using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartnerCRM.Migrations
{
    /// <inheritdoc />
    public partial class AddActivityParticipantsAndLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MeetingLocation",
                table: "Activities",
                type: "TEXT",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ActivityContactParticipants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ActivityId = table.Column<int>(type: "INTEGER", nullable: false),
                    ContactId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityContactParticipants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityContactParticipants_Activities_ActivityId",
                        column: x => x.ActivityId,
                        principalTable: "Activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActivityContactParticipants_Contacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ActivityInternalPersons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ActivityId = table.Column<int>(type: "INTEGER", nullable: false),
                    InternalPersonId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityInternalPersons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityInternalPersons_Activities_ActivityId",
                        column: x => x.ActivityId,
                        principalTable: "Activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActivityInternalPersons_InternalPersons_InternalPersonId",
                        column: x => x.InternalPersonId,
                        principalTable: "InternalPersons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityContactParticipants_ActivityId_ContactId",
                table: "ActivityContactParticipants",
                columns: new[] { "ActivityId", "ContactId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ActivityContactParticipants_ContactId",
                table: "ActivityContactParticipants",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityInternalPersons_ActivityId_InternalPersonId",
                table: "ActivityInternalPersons",
                columns: new[] { "ActivityId", "InternalPersonId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ActivityInternalPersons_InternalPersonId",
                table: "ActivityInternalPersons",
                column: "InternalPersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityContactParticipants");

            migrationBuilder.DropTable(
                name: "ActivityInternalPersons");

            migrationBuilder.DropColumn(
                name: "MeetingLocation",
                table: "Activities");
        }
    }
}
