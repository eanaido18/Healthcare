using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Healthcare.Migrations
{
    /// <inheritdoc />
    public partial class InitHealthcare : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Name", "Specialty" },
                values: new object[] { 1, "Dr. Andi", "General Practitioner" });

            migrationBuilder.InsertData(
                table: "DoctorSchedules",
                columns: new[] { "Id", "DayOfWeek", "DoctorId", "EndTime", "SlotMinutes", "StartTime", "TimeZone" },
                values: new object[] { 1, 1, 1, new TimeSpan(0, 12, 0, 0, 0), 30, new TimeSpan(0, 9, 0, 0, 0), "Asia/Jakarta" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DoctorSchedules",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
