using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StargateAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddProcessLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProcessLog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TimestampUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    TraceId = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    RequestName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Outcome = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ResponseCode = table.Column<int>(type: "INTEGER", nullable: true),
                    Success = table.Column<bool>(type: "INTEGER", nullable: true),
                    Message = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    ExceptionType = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    ExceptionMessage = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                    ExceptionStackTrace = table.Column<string>(type: "TEXT", nullable: true),
                    DurationMs = table.Column<int>(type: "INTEGER", nullable: false),
                    RequestJson = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessLog", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AstronautDetail",
                keyColumn: "Id",
                keyValue: 1,
                column: "CareerStartDate",
                value: new DateTime(2025, 12, 15, 16, 41, 9, 401, DateTimeKind.Local).AddTicks(8360));

            migrationBuilder.UpdateData(
                table: "AstronautDuty",
                keyColumn: "Id",
                keyValue: 1,
                column: "DutyStartDate",
                value: new DateTime(2025, 12, 15, 16, 41, 9, 401, DateTimeKind.Local).AddTicks(8430));

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_RequestName_TimestampUtc",
                table: "ProcessLog",
                columns: new[] { "RequestName", "TimestampUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_TimestampUtc",
                table: "ProcessLog",
                column: "TimestampUtc");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessLog_TraceId",
                table: "ProcessLog",
                column: "TraceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcessLog");

            migrationBuilder.UpdateData(
                table: "AstronautDetail",
                keyColumn: "Id",
                keyValue: 1,
                column: "CareerStartDate",
                value: new DateTime(2025, 12, 15, 15, 25, 5, 108, DateTimeKind.Local).AddTicks(8090));

            migrationBuilder.UpdateData(
                table: "AstronautDuty",
                keyColumn: "Id",
                keyValue: 1,
                column: "DutyStartDate",
                value: new DateTime(2025, 12, 15, 15, 25, 5, 108, DateTimeKind.Local).AddTicks(8140));
        }
    }
}
