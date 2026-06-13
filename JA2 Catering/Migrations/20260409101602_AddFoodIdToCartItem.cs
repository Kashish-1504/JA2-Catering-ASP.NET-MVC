using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JA2_Catering.Migrations
{
    /// <inheritdoc />
    public partial class AddFoodIdToCartItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FoodId",
                table: "CartItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FoodId",
                table: "CartItems");
        }
    }
}
