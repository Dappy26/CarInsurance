using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarInsurance.Migrations
{
    /// <inheritdoc />
    public partial class FinalQuoteFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoverageType",
                table: "Insurees");

            migrationBuilder.AddColumn<bool>(
                name: "HasFullCoverage",
                table: "Insurees",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasFullCoverage",
                table: "Insurees");

            migrationBuilder.AddColumn<string>(
                name: "CoverageType",
                table: "Insurees",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
