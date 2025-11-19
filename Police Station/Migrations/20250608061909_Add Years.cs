using Microsoft.EntityFrameworkCore.Migrations;

namespace Police_Station.Migrations
{
    public partial class AddYears : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CaseYear",
                table: "Cases",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InventoryYear",
                table: "Cases",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CaseYear",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "InventoryYear",
                table: "Cases");
        }
    }
}
