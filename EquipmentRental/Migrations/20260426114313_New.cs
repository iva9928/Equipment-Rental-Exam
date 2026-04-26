using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EquipmentRental.Migrations
{
    /// <inheritdoc />
    public partial class New : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EquipmentItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://cdncloudcart.com/402/products/images/132687/peralna-crown-lw-86t--6-00-kg-800-ob-min--d--bal-63b3dd803a3f2_800x800.jpeg?1672732063");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EquipmentItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://cdncloudcart.com/402/products/images/160364/hladilnik-side-by-side-samsung-rh68dg853ds9ef-682d9916cd514_800x800.jpeg?1747818800");
        }
    }
}
