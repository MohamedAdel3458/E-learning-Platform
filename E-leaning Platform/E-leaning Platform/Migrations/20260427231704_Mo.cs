using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_leaning_Platform.Migrations
{
    /// <inheritdoc />
    public partial class Mo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedInstractor",
                table: "instractors");

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<bool>(
                name: "ApprovedInstractor",
                table: "instractors",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
