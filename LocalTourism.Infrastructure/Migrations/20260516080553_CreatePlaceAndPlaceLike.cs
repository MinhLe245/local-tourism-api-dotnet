using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocalTourism.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreatePlaceAndPlaceLike : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Place_Users_UserId",
                table: "Place");

            migrationBuilder.DropForeignKey(
                name: "FK_PlaceLike_Place_PlaceId",
                table: "PlaceLike");

            migrationBuilder.DropForeignKey(
                name: "FK_PlaceLike_Users_UserId",
                table: "PlaceLike");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PlaceLike",
                table: "PlaceLike");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Place",
                table: "Place");

            migrationBuilder.RenameTable(
                name: "PlaceLike",
                newName: "PlaceLikes");

            migrationBuilder.RenameTable(
                name: "Place",
                newName: "Places");

            migrationBuilder.RenameIndex(
                name: "IX_PlaceLike_UserId",
                table: "PlaceLikes",
                newName: "IX_PlaceLikes_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_PlaceLike_PlaceId_UserId",
                table: "PlaceLikes",
                newName: "IX_PlaceLikes_PlaceId_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Place_UserId",
                table: "Places",
                newName: "IX_Places_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PlaceLikes",
                table: "PlaceLikes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Places",
                table: "Places",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PlaceLikes_Places_PlaceId",
                table: "PlaceLikes",
                column: "PlaceId",
                principalTable: "Places",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlaceLikes_Users_UserId",
                table: "PlaceLikes",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Users_UserId",
                table: "Places",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlaceLikes_Places_PlaceId",
                table: "PlaceLikes");

            migrationBuilder.DropForeignKey(
                name: "FK_PlaceLikes_Users_UserId",
                table: "PlaceLikes");

            migrationBuilder.DropForeignKey(
                name: "FK_Places_Users_UserId",
                table: "Places");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Places",
                table: "Places");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PlaceLikes",
                table: "PlaceLikes");

            migrationBuilder.RenameTable(
                name: "Places",
                newName: "Place");

            migrationBuilder.RenameTable(
                name: "PlaceLikes",
                newName: "PlaceLike");

            migrationBuilder.RenameIndex(
                name: "IX_Places_UserId",
                table: "Place",
                newName: "IX_Place_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_PlaceLikes_UserId",
                table: "PlaceLike",
                newName: "IX_PlaceLike_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_PlaceLikes_PlaceId_UserId",
                table: "PlaceLike",
                newName: "IX_PlaceLike_PlaceId_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Place",
                table: "Place",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PlaceLike",
                table: "PlaceLike",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Place_Users_UserId",
                table: "Place",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PlaceLike_Place_PlaceId",
                table: "PlaceLike",
                column: "PlaceId",
                principalTable: "Place",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlaceLike_Users_UserId",
                table: "PlaceLike",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
