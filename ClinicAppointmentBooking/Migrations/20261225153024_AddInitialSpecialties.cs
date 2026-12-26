using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicAppointmentBooking.Migrations
{
    /// <inheritdoc />
    public partial class AddInitialSpecialties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Specialties_Admins_AdminId",
                table: "Specialties");

            migrationBuilder.AlterColumn<int>(
                name: "AdminId",
                table: "Specialties",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "Specialties",
                columns: new[] { "SpecialtyId", "AdminId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, null, "Heart and blood vessel diseases", "Cardiology" },
                    { 2, null, "Skin, hair and nail diseases", "Dermatology" },
                    { 3, null, "Teeth and oral health", "Dentistry" },
                    { 4, null, "Medical care for children", "Pediatrics" },
                    { 5, null, "Brain and nervous system diseases", "Neurology" },
                    { 6, null, "Bones, joints and muscles", "Orthopedics" },
                    { 7, null, "Eye diseases and vision care", "Ophthalmology" },
                    { 8, null, "Mental health care", "Psychiatry" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Specialties_Admins_AdminId",
                table: "Specialties",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "AdminId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Specialties_Admins_AdminId",
                table: "Specialties");

            migrationBuilder.DeleteData(
                table: "Specialties",
                keyColumn: "SpecialtyId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Specialties",
                keyColumn: "SpecialtyId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Specialties",
                keyColumn: "SpecialtyId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Specialties",
                keyColumn: "SpecialtyId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Specialties",
                keyColumn: "SpecialtyId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Specialties",
                keyColumn: "SpecialtyId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Specialties",
                keyColumn: "SpecialtyId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Specialties",
                keyColumn: "SpecialtyId",
                keyValue: 8);

            migrationBuilder.AlterColumn<int>(
                name: "AdminId",
                table: "Specialties",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Specialties_Admins_AdminId",
                table: "Specialties",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "AdminId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
