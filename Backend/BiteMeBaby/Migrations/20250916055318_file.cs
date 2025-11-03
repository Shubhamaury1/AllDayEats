using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiteMeBaby.Migrations
{
    /// <inheritdoc />
    public partial class file1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FileName",
                table: "FileUploads",
                newName: "Name");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "FileUploads",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "FileUploads",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "FileUploads",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Price",
                table: "FileUploads",
                type: "int",
                maxLength: 4,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<float>(
                name: "Rating",
                table: "FileUploads",
                type: "float",
                nullable: false,
                defaultValue: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "FileUploads");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "FileUploads");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "FileUploads");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "FileUploads");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "FileUploads");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "FileUploads",
                newName: "FileName");
        }
    }
}
