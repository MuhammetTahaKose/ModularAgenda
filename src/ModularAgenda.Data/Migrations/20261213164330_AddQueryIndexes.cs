using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModularAgenda.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddQueryIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // IF NOT EXISTS: güncel modelden EnsureCreated ile oluşmuş veritabanında index'ler zaten vardır.
            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_TodoItems_DueDate" ON "TodoItems" ("DueDate");""");

            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_Reminders_TargetId" ON "Reminders" ("TargetId");""");

            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_Notes_Date" ON "Notes" ("Date");""");

            migrationBuilder.Sql("""CREATE INDEX IF NOT EXISTS "IX_CalendarEvents_StartDate" ON "CalendarEvents" ("StartDate");""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TodoItems_DueDate",
                table: "TodoItems");

            migrationBuilder.DropIndex(
                name: "IX_Reminders_TargetId",
                table: "Reminders");

            migrationBuilder.DropIndex(
                name: "IX_Notes_Date",
                table: "Notes");

            migrationBuilder.DropIndex(
                name: "IX_CalendarEvents_StartDate",
                table: "CalendarEvents");
        }
    }
}
