using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lamasat.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHandmadeCreditToProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HandmadeCreditName",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HandmadeCreditName",
                table: "Products");
        }
    }
}
