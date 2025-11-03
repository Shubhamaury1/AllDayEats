using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiteMeBaby.Migrations
{
    /// <inheritdoc />
    public partial class original : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: -1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Addresses",
                columns: new[] { "Id", "AddressType", "City", "Country", "HouseNumber", "LandMark", "Locality", "Phone", "PinCode", "Region", "UID", "UserName" },
                values: new object[] { -1, "Dummy", "N/A", "N/A", "N/A", "N/A", "N/A", "0000000000", "000000", "N/A", 0, "Dummy User" });
        }
    }
}
