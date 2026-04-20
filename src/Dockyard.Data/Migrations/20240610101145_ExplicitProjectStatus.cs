using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dockyard.Data.Migrations
{
    /// <inheritdoc />
    public partial class ExplicitProjectStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CancellationReason",
                table: "Projects",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "CancelledOn",
                table: "Projects",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "CompletedOn",
                table: "Projects",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Projects",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            // Datenübernahme (ADR-0004): Bis 1.1 wurde der Status aus dem geplanten Zeitraum abgeleitet.
            // Diese Ableitung wird hier einmalig festgeschrieben; danach gilt nur noch der gespeicherte Status.
            migrationBuilder.Sql("""
                UPDATE Projects SET Status = CASE
                    WHEN IsCancelled = 1 THEN 'Cancelled'
                    WHEN PlannedEnd < CAST(GETDATE() AS date) THEN 'Completed'
                    WHEN PlannedStart <= CAST(GETDATE() AS date) THEN 'Active'
                    ELSE 'Planned' END;
                UPDATE Projects SET CompletedOn = PlannedEnd WHERE Status = 'Completed';
                UPDATE Projects SET CancelledOn = CAST(GETDATE() AS date),
                    CancellationReason = N'Storniert vor Version 1.2.0, Grund nicht erfasst'
                    WHERE Status = 'Cancelled';
                """);

            migrationBuilder.DropColumn(
                name: "IsCancelled",
                table: "Projects");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rückweg: Stornierungen bleiben erhalten, Abschlussdatum und Grund gehen verloren.
            migrationBuilder.AddColumn<bool>(
                name: "IsCancelled",
                table: "Projects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("UPDATE Projects SET IsCancelled = CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END;");

            migrationBuilder.DropColumn(
                name: "CancellationReason",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CancelledOn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CompletedOn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Projects");
        }
    }
}
