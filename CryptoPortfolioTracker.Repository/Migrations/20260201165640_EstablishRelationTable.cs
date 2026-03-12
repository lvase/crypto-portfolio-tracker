using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CryptoPortfolioTracker.Repository.Migrations
{
    /// <inheritdoc />
    public partial class EstablishRelationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wallet_Portfolio_PortfolioId",
                table: "Wallet");

            migrationBuilder.DropIndex(
                name: "IX_Wallet_PortfolioId",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "PortfolioId",
                table: "Wallet");

            migrationBuilder.AddColumn<Guid>(
                name: "WalletId",
                table: "Transaction",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PortfolioWallet",
                columns: table => new
                {
                    PortfoliosId = table.Column<Guid>(type: "uuid", nullable: false),
                    WalletAssetsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortfolioWallet", x => new { x.PortfoliosId, x.WalletAssetsId });
                    table.ForeignKey(
                        name: "FK_PortfolioWallet_Portfolio_PortfoliosId",
                        column: x => x.PortfoliosId,
                        principalTable: "Portfolio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PortfolioWallet_Wallet_WalletAssetsId",
                        column: x => x.WalletAssetsId,
                        principalTable: "Wallet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_WalletId",
                table: "Transaction",
                column: "WalletId");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioWallet_WalletAssetsId",
                table: "PortfolioWallet",
                column: "WalletAssetsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transaction_Wallet_WalletId",
                table: "Transaction",
                column: "WalletId",
                principalTable: "Wallet",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transaction_Wallet_WalletId",
                table: "Transaction");

            migrationBuilder.DropTable(
                name: "PortfolioWallet");

            migrationBuilder.DropIndex(
                name: "IX_Transaction_WalletId",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "WalletId",
                table: "Transaction");

            migrationBuilder.AddColumn<Guid>(
                name: "PortfolioId",
                table: "Wallet",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wallet_PortfolioId",
                table: "Wallet",
                column: "PortfolioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Wallet_Portfolio_PortfolioId",
                table: "Wallet",
                column: "PortfolioId",
                principalTable: "Portfolio",
                principalColumn: "Id");
        }
    }
}
