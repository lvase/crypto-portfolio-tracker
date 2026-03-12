using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CryptoPortfolioTracker.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddPriceToCryptoAsset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wallet_CryptoAsset_CryptoAssetId",
                table: "Wallet");

            migrationBuilder.DropIndex(
                name: "IX_Wallet_CryptoAssetId",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "CryptoAssetId",
                table: "Wallet");

            migrationBuilder.AddColumn<double>(
                name: "CurrentPrice",
                table: "CryptoAsset",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentPrice",
                table: "CryptoAsset");

            migrationBuilder.AddColumn<Guid>(
                name: "CryptoAssetId",
                table: "Wallet",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wallet_CryptoAssetId",
                table: "Wallet",
                column: "CryptoAssetId");

            migrationBuilder.AddForeignKey(
                name: "FK_Wallet_CryptoAsset_CryptoAssetId",
                table: "Wallet",
                column: "CryptoAssetId",
                principalTable: "CryptoAsset",
                principalColumn: "Id");
        }
    }
}
