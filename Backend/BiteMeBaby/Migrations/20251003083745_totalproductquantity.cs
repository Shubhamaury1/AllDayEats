using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiteMeBaby.Migrations
{
    /// <inheritdoc />
    public partial class totalproductquantity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TotalProductQuantity",
                table: "FileUploads",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalProductQuantity",
                table: "FileUploads");
        }
    }
}
