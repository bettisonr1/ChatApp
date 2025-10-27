using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace chat_app_c_.Migrations
{
    /// <inheritdoc />
    public partial class UserGroupremoveunneededId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Id",
                table: "UserGroups");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "UserGroups",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
