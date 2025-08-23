
using Microsoft.EntityFrameworkCore;
using Hospital.Models;

namespace Hospital.DataAccess
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options):base(options)
        {
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        public virtual DbSet<Doctor> Doctors { get; set; }
        public virtual DbSet<BookDoctor>BookDoctors { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 7, Name = "Dr. John Smith", Specialization = "Cardiology", Img = "doctor1.jpg" },
                new Doctor { Id = 8, Name = "Dr. Sarah Johnson", Specialization = "Pediatrics", Img = "doctor2.jpg" },
                new Doctor { Id = 9, Name = "Dr. Emily Davis", Specialization = "Dermatology", Img = "doctor4.jpg" },
                new Doctor { Id = 10, Name = "Dr. Michael Lee", Specialization = "Orthopedics", Img = "doctor3.jpg" },
                new Doctor { Id = 11, Name = "Dr. William Clark", Specialization = "Neurology", Img = "doctor5.jpg" },
                new Doctor { Id = 12, Name = "Dr. Anna Brown", Specialization = "Oncology", Img = "doctor5.jpg" },
                new Doctor { Id = 13, Name = "Dr. David Wilson", Specialization = "Radiology", Img = "doctor3.jpg" },
                new Doctor { Id = 14, Name = "Dr. Olivia Martinez", Specialization = "Endocrinology", Img = "doctor2.jpg" },
                new Doctor { Id = 15, Name = "Dr. James Anderson", Specialization = "Gastroenterology", Img = "doctor2.jpg" },
                new Doctor { Id = 16, Name = "Dr. Sophia Taylor", Specialization = "Psychiatry", Img = "doctor4.jpg" }
            );
            modelBuilder.Entity<BookDoctor>()
                .HasOne(b => b.Doctor)
                .WithMany(d => d.BookDoctors)
                .HasForeignKey(b => b.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);
        }

    }

}
