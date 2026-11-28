using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Encurtador_Url.Server.Migrations
{
    /// <inheritdoc />
    public partial class UrlUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Urls",
                type: "longtext",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Urls");
        }
    }
}
