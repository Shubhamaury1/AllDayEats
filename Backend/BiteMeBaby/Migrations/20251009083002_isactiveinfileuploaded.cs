using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiteMeBaby.Migrations
{
    /// <inheritdoc />
    public partial class isactiveinfileuploaded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Isactive",
                table: "FileUploads",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Isactive",
                table: "FileUploads");
        }
    }
}
