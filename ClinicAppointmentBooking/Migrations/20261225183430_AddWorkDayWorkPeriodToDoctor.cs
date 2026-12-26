using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicAppointmentBooking.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkDayWorkPeriodToDoctor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "Doctors");

            migrationBuilder.RenameColumn(
                name: "PaymentStatus",
                table: "Appointments",
                newName: "WorkDay");

            migrationBuilder.AddColumn<int>(
                name: "Shift",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "WorkDays",
                table: "Doctors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<int>(
                name: "Shift",
                table: "Appointments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Shift",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "WorkDays",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Shift",
                table: "Appointments");

            migrationBuilder.RenameColumn(
                name: "WorkDay",
                table: "Appointments",
                newName: "PaymentStatus");

            migrationBuilder.AddColumn<TimeOnly>(
                name: "EndTime",
                table: "Doctors",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "StartTime",
                table: "Doctors",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));
        }
    }
}
