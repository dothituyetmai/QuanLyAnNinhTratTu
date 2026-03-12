using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyAnNinhTratTu.Migrations
{
    /// <inheritdoc />
    public partial class AddGhiChuQuocTich : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "dmQuocTich",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "dmQuocTich");
        }
    }
}
