using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EquipmentRental.Migrations
{
    /// <inheritdoc />
    public partial class Changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EquipmentItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://cdncloudcart.com/402/products/images/160364/hladilnik-side-by-side-samsung-rh68dg853ds9ef-682d9916cd514_800x800.jpeg?1747818800");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EquipmentItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1581578731548-c64695cc6952");
        }
    }
}
