using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Job_Board_API.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyToJobListing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_JobListings_CompanyId",
                table: "JobListings",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobListings_Companies_CompanyId",
                table: "JobListings",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobListings_Companies_CompanyId",
                table: "JobListings");

            migrationBuilder.DropIndex(
                name: "IX_JobListings_CompanyId",
                table: "JobListings");
        }
    }
}
