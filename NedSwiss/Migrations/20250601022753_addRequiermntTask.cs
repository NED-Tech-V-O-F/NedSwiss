using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NedSwiss.Migrations
{
    /// <inheritdoc />
    public partial class addRequiermntTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RequiermentFileUrl",
                table: "Task",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequiermentFileUrl",
                table: "Task");
        }
    }
}
