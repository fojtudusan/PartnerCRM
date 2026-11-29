using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartnerCRM.Migrations
{
    /// <inheritdoc />
    public partial class AddMarketingCampaignToCrmTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MarketingCampaignId",
                table: "Tasks",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_MarketingCampaignId",
                table: "Tasks",
                column: "MarketingCampaignId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_MarketingCampaigns_MarketingCampaignId",
                table: "Tasks",
                column: "MarketingCampaignId",
                principalTable: "MarketingCampaigns",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_MarketingCampaigns_MarketingCampaignId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_MarketingCampaignId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "MarketingCampaignId",
                table: "Tasks");
        }
    }
}
