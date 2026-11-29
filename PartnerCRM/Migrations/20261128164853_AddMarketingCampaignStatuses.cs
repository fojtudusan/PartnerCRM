using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartnerCRM.Migrations
{
    /// <inheritdoc />
    public partial class AddMarketingCampaignStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MarketingCampaignStatusId",
                table: "MarketingCampaigns",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MarketingCampaignStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketingCampaignStatuses", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MarketingCampaigns_MarketingCampaignStatusId",
                table: "MarketingCampaigns",
                column: "MarketingCampaignStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_MarketingCampaigns_MarketingCampaignStatuses_MarketingCampaignStatusId",
                table: "MarketingCampaigns",
                column: "MarketingCampaignStatusId",
                principalTable: "MarketingCampaignStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MarketingCampaigns_MarketingCampaignStatuses_MarketingCampaignStatusId",
                table: "MarketingCampaigns");

            migrationBuilder.DropTable(
                name: "MarketingCampaignStatuses");

            migrationBuilder.DropIndex(
                name: "IX_MarketingCampaigns_MarketingCampaignStatusId",
                table: "MarketingCampaigns");

            migrationBuilder.DropColumn(
                name: "MarketingCampaignStatusId",
                table: "MarketingCampaigns");
        }
    }
}
