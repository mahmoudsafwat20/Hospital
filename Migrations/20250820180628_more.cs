using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hospital.Migrations
{
    /// <inheritdoc />
    public partial class more : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Img", "Name", "Specialization" },
                values: new object[,]
                {
                    { 7, "doctor1.jpg", "Dr. John Smith", "Cardiology" },
                    { 8, "doctor2.jpg", "Dr. Sarah Johnson", "Pediatrics" },
                    { 9, "doctor4.jpg", "Dr. Emily Davis", "Dermatology" },
                    { 10, "doctor3.jpg", "Dr. Michael Lee", "Orthopedics" },
                    { 11, "doctor5.jpg", "Dr. William Clark", "Neurology" },
                    { 12, "doctor5.jpg", "Dr. Anna Brown", "Oncology" },
                    { 13, "doctor3.jpg", "Dr. David Wilson", "Radiology" },
                    { 14, "doctor2.jpg", "Dr. Olivia Martinez", "Endocrinology" },
                    { 15, "doctor2.jpg", "Dr. James Anderson", "Gastroenterology" },
                    { 16, "doctor4.jpg", "Dr. Sophia Taylor", "Psychiatry" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 16);
        }
    }
}
