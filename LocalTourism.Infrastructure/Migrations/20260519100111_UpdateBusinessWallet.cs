using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocalTourism.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBusinessWallet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankAccount",
                table: "BusinessBanks");

            migrationBuilder.AddColumn<string>(
                name: "CardNumber",
                table: "BusinessBanks",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "BusinessBanks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegisteredDate",
                table: "BusinessBanks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "VerificationCode",
                table: "BusinessBanks",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAt",
                table: "BusinessBanks",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CardNumber",
                table: "BusinessBanks");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "BusinessBanks");

            migrationBuilder.DropColumn(
                name: "RegisteredDate",
                table: "BusinessBanks");

            migrationBuilder.DropColumn(
                name: "VerificationCode",
                table: "BusinessBanks");

            migrationBuilder.DropColumn(
                name: "VerifiedAt",
                table: "BusinessBanks");

            migrationBuilder.AddColumn<string>(
                name: "BankAccount",
                table: "BusinessBanks",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }
    }
}
