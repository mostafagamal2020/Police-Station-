using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Police_Station.Migrations
{
    public partial class AddFilesData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Files",
                table: "Cases");

            migrationBuilder.AddColumn<int>(
                name: "FileId",
                table: "Cases",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CasesFiles",
                columns: table => new
                {
                    CasesFilesId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(nullable: true),
                    FileContent = table.Column<byte[]>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasesFiles", x => x.CasesFilesId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cases_FileId",
                table: "Cases",
                column: "FileId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_CasesFiles_FileId",
                table: "Cases",
                column: "FileId",
                principalTable: "CasesFiles",
                principalColumn: "CasesFilesId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cases_CasesFiles_FileId",
                table: "Cases");

            migrationBuilder.DropTable(
                name: "CasesFiles");

            migrationBuilder.DropIndex(
                name: "IX_Cases_FileId",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "FileId",
                table: "Cases");

            migrationBuilder.AddColumn<string>(
                name: "Files",
                table: "Cases",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
