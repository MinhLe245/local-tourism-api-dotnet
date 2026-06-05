using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocalTourism.Infrastructure.Migrations
{
    public partial class DeleteFollows : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Follows");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Follows",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    BusinessId = table.Column<int>(type: "int", nullable: false),
                    FollowAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Follows", x => new { x.CustomerId, x.BusinessId });
                    table.ForeignKey(
                        name: "FK_Follows_BusinessProfiles_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "BusinessProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Follows_CustomersProfiles_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "CustomersProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Follows_BusinessId",
                table: "Follows",
                column: "BusinessId");
        }
    }
}
