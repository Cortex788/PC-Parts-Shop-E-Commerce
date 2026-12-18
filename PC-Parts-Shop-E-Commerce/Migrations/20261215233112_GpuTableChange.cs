using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PC_Parts_Shop_E_Commerce.Migrations
{
    /// <inheritdoc />
    public partial class GpuTableChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "GPUs",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "Length",
                value: 360);

            migrationBuilder.UpdateData(
                table: "GPUs",
                keyColumn: "ProductId",
                keyValue: 5,
                column: "Length",
                value: 320);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "GPUs",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "Length",
                value: 364);

            migrationBuilder.UpdateData(
                table: "GPUs",
                keyColumn: "ProductId",
                keyValue: 5,
                column: "Length",
                value: 352);
        }
    }
}
