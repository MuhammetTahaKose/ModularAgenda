using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModularAgenda.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeEventToSingleDayWithTimes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CalendarEvents_StartDate",
                table: "CalendarEvents");

            // Etkinlikler artık tek günlük. Eski tarihler kaybolmasın diye StartDate
            // silinmez, Date olarak yeniden adlandırılır.
            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "CalendarEvents",
                newName: "Date");

            // SQLite'ın kendi DROP COLUMN komutu: EF Core'un tabloyu baştan kurmasına
            // gerek kalmaz, aşağıdaki varsayılan değerler eski kayıtlara sorunsuz yazılır.
            migrationBuilder.Sql("ALTER TABLE \"CalendarEvents\" DROP COLUMN \"EndDate\";");

            // Eski kayıtların saati yoktu; 09:00–10:00 olarak açılırlar.
            migrationBuilder.AddColumn<TimeOnly>(
                name: "StartTime",
                table: "CalendarEvents",
                type: "TEXT",
                nullable: false,
                defaultValue: new TimeOnly(9, 0, 0));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "EndTime",
                table: "CalendarEvents",
                type: "TEXT",
                nullable: false,
                defaultValue: new TimeOnly(10, 0, 0));

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "CalendarEvents",
                type: "TEXT",
                maxLength: 30,
                nullable: true);

            // Varsayılan renk Blue (EventColor içindeki sırası 7).
            migrationBuilder.AddColumn<int>(
                name: "Color",
                table: "CalendarEvents",
                type: "INTEGER",
                nullable: false,
                defaultValue: 7);

            migrationBuilder.CreateIndex(
                name: "IX_CalendarEvents_Date",
                table: "CalendarEvents",
                column: "Date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CalendarEvents_Date",
                table: "CalendarEvents");

            migrationBuilder.Sql("ALTER TABLE \"CalendarEvents\" DROP COLUMN \"Category\";");
            migrationBuilder.Sql("ALTER TABLE \"CalendarEvents\" DROP COLUMN \"Color\";");
            migrationBuilder.Sql("ALTER TABLE \"CalendarEvents\" DROP COLUMN \"EndTime\";");
            migrationBuilder.Sql("ALTER TABLE \"CalendarEvents\" DROP COLUMN \"StartTime\";");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "CalendarEvents",
                newName: "StartDate");

            migrationBuilder.AddColumn<DateOnly>(
                name: "EndDate",
                table: "CalendarEvents",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            // Eski sürümde tek günlük etkinliğin bitiş günü başlangıç günüdür.
            migrationBuilder.Sql("UPDATE \"CalendarEvents\" SET \"EndDate\" = \"StartDate\";");

            migrationBuilder.CreateIndex(
                name: "IX_CalendarEvents_StartDate",
                table: "CalendarEvents",
                column: "StartDate");
        }
    }
}
