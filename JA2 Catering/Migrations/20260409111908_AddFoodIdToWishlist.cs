using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JA2_Catering.Migrations
{
    /// <inheritdoc />
    public partial class AddFoodIdToWishlist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FoodId",
                table: "WishlistItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FoodId",
                table: "WishlistItems");
        }
    }
}
