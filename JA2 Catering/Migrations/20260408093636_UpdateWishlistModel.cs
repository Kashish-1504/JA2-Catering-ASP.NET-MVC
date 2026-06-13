using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JA2_Catering.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWishlistModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "WishlistItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "WishlistItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "WishlistItems");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "WishlistItems");
        }
    }
}
