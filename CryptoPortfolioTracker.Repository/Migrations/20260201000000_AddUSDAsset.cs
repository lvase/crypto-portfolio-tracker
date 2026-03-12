using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CryptoPortfolioTracker.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddUSDAsset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Insert USD as a crypto asset
            migrationBuilder.InsertData(
                table: "CryptoAsset",
                columns: new[] { "Id", "Symbol", "Name", "IconURL" },
                values: new object[] { new Guid("550e8400-e29b-41d4-a716-446655440000"), "USD", "US Dollar", "💵" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove USD if migration is rolled back
            migrationBuilder.DeleteData(
                table: "CryptoAsset",
                keyColumn: "Id",
                keyValue: new Guid("550e8400-e29b-41d4-a716-446655440000"));
        }
    }
}
