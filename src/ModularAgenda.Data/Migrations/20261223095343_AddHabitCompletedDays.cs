using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModularAgenda.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddHabitCompletedDays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompletedDays",
                table: "Habits",
                type: "TEXT",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedDays",
                table: "Habits");
        }
    }
}
