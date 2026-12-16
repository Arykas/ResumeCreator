using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace aspnetWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddAboutToStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "About",
                table: "Students",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "About",
                table: "Students");
        }
    }
}
