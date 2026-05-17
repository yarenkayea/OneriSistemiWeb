using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OneriSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddIsApprovedToContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Contents",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Contents");
        }
    }
}
