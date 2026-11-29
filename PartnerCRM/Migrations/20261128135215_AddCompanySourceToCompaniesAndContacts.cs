using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartnerCRM.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanySourceToCompaniesAndContacts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompanySourceId",
                table: "Contacts",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanySourceId",
                table: "Companies",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_CompanySourceId",
                table: "Contacts",
                column: "CompanySourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CompanySourceId",
                table: "Companies",
                column: "CompanySourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanySources_CompanySourceId",
                table: "Companies",
                column: "CompanySourceId",
                principalTable: "CompanySources",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_CompanySources_CompanySourceId",
                table: "Contacts",
                column: "CompanySourceId",
                principalTable: "CompanySources",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanySources_CompanySourceId",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_CompanySources_CompanySourceId",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_CompanySourceId",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Companies_CompanySourceId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CompanySourceId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "CompanySourceId",
                table: "Companies");
        }
    }
}
