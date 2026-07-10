using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lamasat.Infrastructure.Migrations
{
         public partial class AddSellerProfileFields : Migration
    {
                 protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "Sellers",
                type: "nvarchar(max)",
                nullable: true);
        }

                 protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "Sellers");
        }
    }
}
