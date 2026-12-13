using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModularAgenda.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNoteTargetAndReminderTimes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeOnly>(
                name: "Time",
                table: "Reminders",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TimeUtc",
                table: "Reminders",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Date",
                table: "Notes",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "TEXT");

            migrationBuilder.AddColumn<Guid>(
                name: "TargetId",
                table: "Notes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notes_TargetId",
                table: "Notes",
                column: "TargetId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Notes_TargetId",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "Time",
                table: "Reminders");

            migrationBuilder.DropColumn(
                name: "TimeUtc",
                table: "Reminders");

            migrationBuilder.DropColumn(
                name: "TargetId",
                table: "Notes");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Date",
                table: "Notes",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "TEXT",
                oldNullable: true);
        }
    }
}
