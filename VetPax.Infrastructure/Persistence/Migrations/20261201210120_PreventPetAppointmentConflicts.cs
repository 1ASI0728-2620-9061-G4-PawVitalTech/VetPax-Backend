using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetPax.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PreventPetAppointmentConflicts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeOnly>(
                name: "pending_pet_slot_time",
                table: "appointments",
                type: "time(6)",
                nullable: true,
                computedColumnSql: "CASE WHEN `status` = 'Pending' THEN `start_time` ELSE NULL END",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "ux_appointments_pet_pending_slot",
                table: "appointments",
                columns: new[] { "pet_id", "appointment_date", "pending_pet_slot_time" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_appointments_pet_pending_slot",
                table: "appointments");

            migrationBuilder.DropColumn(
                name: "pending_pet_slot_time",
                table: "appointments");
        }
    }
}
