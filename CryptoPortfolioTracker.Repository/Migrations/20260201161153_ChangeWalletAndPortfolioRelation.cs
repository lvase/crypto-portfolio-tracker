using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CryptoPortfolioTracker.Repository.Migrations
{
    /// <inheritdoc />
    public partial class ChangeWalletAndPortfolioRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wallet_Portfolio_PortfolioId",
                table: "Wallet");

            migrationBuilder.AlterColumn<Guid>(
                name: "PortfolioId",
                table: "Wallet",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Wallet",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Wallet_Portfolio_PortfolioId",
                table: "Wallet",
                column: "PortfolioId",
                principalTable: "Portfolio",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wallet_Portfolio_PortfolioId",
                table: "Wallet");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Wallet");

            migrationBuilder.AlterColumn<Guid>(
                name: "PortfolioId",
                table: "Wallet",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Wallet_Portfolio_PortfolioId",
                table: "Wallet",
                column: "PortfolioId",
                principalTable: "Portfolio",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
