using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataExtractor.Migrations
{
    /// <inheritdoc />
    public partial class AddStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "UploadFiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "Statuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statuses", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Statuses",
                columns: new[] { "Id", "Code", "Description" },
                values: new object[,]
                {
                    { 1, "PENDING", "Waiting for processing" },
                    { 2, "PROCESSING", "Being processed" },
                    { 3, "PROCESSED", "Processed successfully" },
                    { 4, "ERROR", "Error during processing" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_UploadFiles_StatusId",
                table: "UploadFiles",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_UploadFiles_Statuses_StatusId",
                table: "UploadFiles",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UploadFiles_Statuses_StatusId",
                table: "UploadFiles");

            migrationBuilder.DropTable(
                name: "Statuses");

            migrationBuilder.DropIndex(
                name: "IX_UploadFiles_StatusId",
                table: "UploadFiles");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "UploadFiles");
        }
    }
}
