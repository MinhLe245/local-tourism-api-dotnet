using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocalTourism.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateServiceUpdateRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "PaymentMethod",
                table: "ServiceUpdateRequests",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "ServiceUpdateRequests");
        }
    }
}
