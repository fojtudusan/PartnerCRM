using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartnerCRM.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyClassification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompanyCategoryId",
                table: "Companies",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyDetailedFocusId",
                table: "Companies",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyIndustryId",
                table: "Companies",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyOperationTypeId",
                table: "Companies",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyStatusId",
                table: "Companies",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CompanyCategoryId",
                table: "Companies",
                column: "CompanyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CompanyDetailedFocusId",
                table: "Companies",
                column: "CompanyDetailedFocusId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CompanyIndustryId",
                table: "Companies",
                column: "CompanyIndustryId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CompanyOperationTypeId",
                table: "Companies",
                column: "CompanyOperationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_CompanyStatusId",
                table: "Companies",
                column: "CompanyStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanyCategories_CompanyCategoryId",
                table: "Companies",
                column: "CompanyCategoryId",
                principalTable: "CompanyCategories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanyDetailedFocuses_CompanyDetailedFocusId",
                table: "Companies",
                column: "CompanyDetailedFocusId",
                principalTable: "CompanyDetailedFocuses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanyIndustries_CompanyIndustryId",
                table: "Companies",
                column: "CompanyIndustryId",
                principalTable: "CompanyIndustries",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanyOperationTypes_CompanyOperationTypeId",
                table: "Companies",
                column: "CompanyOperationTypeId",
                principalTable: "CompanyOperationTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_CompanyStatuses_CompanyStatusId",
                table: "Companies",
                column: "CompanyStatusId",
                principalTable: "CompanyStatuses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyCategories_CompanyCategoryId",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyDetailedFocuses_CompanyDetailedFocusId",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyIndustries_CompanyIndustryId",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyOperationTypes_CompanyOperationTypeId",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyStatuses_CompanyStatusId",
                table: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_Companies_CompanyCategoryId",
                table: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_Companies_CompanyDetailedFocusId",
                table: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_Companies_CompanyIndustryId",
                table: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_Companies_CompanyOperationTypeId",
                table: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_Companies_CompanyStatusId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CompanyCategoryId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CompanyDetailedFocusId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CompanyIndustryId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CompanyOperationTypeId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CompanyStatusId",
                table: "Companies");
        }
    }
}
