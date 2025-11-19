using Microsoft.EntityFrameworkCore.Migrations;

namespace Police_Station.Migrations
{
    public partial class fiexed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppellantNum",
                table: "Cases");

            migrationBuilder.AddColumn<string>(
                name: "Actions",
                table: "Cases",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DateDescision",
                table: "Cases",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherName",
                table: "Cases",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NormalizedAddress",
                table: "Cases",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentDate",
                table: "Cases",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SessionDate",
                table: "Cases",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TotalNumber",
                table: "Cases",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TotalNumberYear",
                table: "Cases",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "X13",
                table: "Cases",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Actions",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "DateDescision",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "MotherName",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "NormalizedAddress",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "PaymentDate",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "SessionDate",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "TotalNumber",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "TotalNumberYear",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "X13",
                table: "Cases");

            migrationBuilder.AddColumn<string>(
                name: "AppellantNum",
                table: "Cases",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
