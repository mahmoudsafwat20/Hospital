using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Migrations;
using System.Reflection.Emit;

#nullable disable

namespace Hospital.Migrations
{
    /// <inheritdoc />
    public partial class SeedDoctorData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            INSERT INTO Doctors (Name, Specialization, Img) VALUES
            ('Dr. John Smith', 'Cardiology', 'doctor1.jpg'),
            ('Dr. Sarah Johnson', 'Pediatrics', 'doctor2.jpg'),
            ('Dr. Emily Davis', 'Dermatology', 'doctor4.jpg'),
            ('Dr. Mi chael Lee', 'Orthopedics', 'doctor3.jpg'),
            ('Dr. John Smith', 'Cardiology', 'doctor1.jpg'),
            ('Dr. John Smith', 'Cardiology', 'doctor1.jpg'),
            ('Dr. Sarah Johnson', 'Pediatrics', 'doctor2.jpg'),
            ('Dr. Emily Davis', 'Dermatology', 'doctor4.jpg'),
            ('Dr. Mi chael Lee', 'Orthopedics', 'doctor3.jpg'),
            ('Dr. John Smith', 'Cardiology', 'doctor1.jpg'),
            ('Dr. Sarah Johnson', 'Pediatrics', 'doctor2.jpg'),
            ('Dr. John Smith', 'Cardiology', 'doctor1.jpg'),
            ('Dr. Sarah Johnson', 'Pediatrics', 'doctor2.jpg'),
            ('Dr. Emily Davis', 'Dermatology', 'doctor4.jpg'),
            ('Dr. Mi chael Lee', 'Orthopedics', 'doctor3.jpg'),
            ('Dr. Emily Davis', 'Dermatology', 'doctor4.jpg'),
            ('Dr. Mi chael Lee', 'Orthopedics', 'doctor3.jpg'),
            ('Dr. William Clark', 'Neurology', 'doctor5.jpg');
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Truncate Table Doctors");
        }
    }
}
