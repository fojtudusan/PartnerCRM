using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartnerCRM.Migrations
{
    /// <inheritdoc />
    public partial class AddCrmTaskStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CrmTaskStatusId",
                table: "Tasks",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CrmTaskStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CrmTaskStatuses", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_CrmTaskStatusId",
                table: "Tasks",
                column: "CrmTaskStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_CrmTaskStatuses_CrmTaskStatusId",
                table: "Tasks",
                column: "CrmTaskStatusId",
                principalTable: "CrmTaskStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_CrmTaskStatuses_CrmTaskStatusId",
                table: "Tasks");

            migrationBuilder.DropTable(
                name: "CrmTaskStatuses");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_CrmTaskStatusId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "CrmTaskStatusId",
                table: "Tasks");
        }
    }
}
